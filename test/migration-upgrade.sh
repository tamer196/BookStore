#!/usr/bin/env bash
# PORT-35: runtime test of the migrations on a real SQL Server (CI job "Database (SQL Server)").
#  1. migrate an empty database to the ABP 8.3 schema (last migration before the ABP 10 upgrade),
#  2. insert live and soft-deleted OpenIddict rows (test/migration-upgrade/seed-old-schema.sql),
#  3. run the DbMigrator (applies Upgrade_To_Abp_10_7_1, seeds the demo data),
#  4. assert: revoked rows purged, live rows kept, demo data and users present, IsDeleted column gone,
#  5. run the DbMigrator again: still the same result (idempotent).
# Needs: the .NET SDK from global.json, `dotnet tool restore`, docker, a running SQL Server container and DB_PASSWORD.
set -euo pipefail
cd "$(dirname "$0")/.."

: "${DB_PASSWORD:?DB_PASSWORD (the SQL Server sa password) is required}"
DB_IMAGE="${DB_IMAGE:-mcr.microsoft.com/mssql/server:2022-CU20-ubuntu-22.04}"
DB_NAME="${DB_NAME:-BookStoreUpgrade}"
OLD_MIGRATION="20240922010045_add author id to book"
EXPECTED="tokens=2 live_tokens_kept=2 authorizations=1 live_auth_kept=1 authors=12 books=35 admin=1 reader=1 has_IsDeleted_column=0"

CONTAINER="${DB_CONTAINER:-$(docker ps --filter "ancestor=$DB_IMAGE" --format '{{.ID}}' | head -n1)}"
[ -n "$CONTAINER" ] || { echo "no running SQL Server container for $DB_IMAGE"; exit 2; }

sql() { docker exec -i "$CONTAINER" /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$DB_PASSWORD" -b -h -1 -W "$@"; }

export ConnectionStrings__Default="Server=localhost,1433;Database=$DB_NAME;User Id=sa;Password=$DB_PASSWORD;TrustServerCertificate=true"
export Seed__AdminPassword="Ci-Admin-${DB_PASSWORD}"
export Seed__DemoData=true
export Seed__ReaderPassword="Ci-Reader-${DB_PASSWORD}"

echo "== 1. migrate to the ABP 8.3 schema"
dotnet tool run dotnet-ef database update "$OLD_MIGRATION" --project src/Acme.BookStore.EntityFrameworkCore

echo "== 2. insert live and soft-deleted OpenIddict rows"
docker cp test/migration-upgrade/seed-old-schema.sql "$CONTAINER":/tmp/seed-old-schema.sql
docker cp test/migration-upgrade/assert-upgraded.sql "$CONTAINER":/tmp/assert-upgraded.sql
sql -d "$DB_NAME" -i /tmp/seed-old-schema.sql

for run in 1 2; do
  echo "== 3.$run run the DbMigrator"
  dotnet run --no-build -c Release --project src/Acme.BookStore.DbMigrator
  ACTUAL=$(sql -d "$DB_NAME" -i /tmp/assert-upgraded.sql | tr -d '\r' | tail -n1)
  echo "result: $ACTUAL"
  if [ "$ACTUAL" != "$EXPECTED" ]; then
    echo "FAIL: expected: $EXPECTED"
    exit 1
  fi
done
echo "PASS: upgrade migration and idempotent re-run"
