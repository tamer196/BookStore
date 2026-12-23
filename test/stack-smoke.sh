#!/usr/bin/env bash
# PORT-35: smoke test of the running compose stack (health, Swagger, sign-in of both seeded users, seeded data).
# Reads the generated .env; API_PORT defaults to the compose default.
set -euo pipefail
cd "$(dirname "$0")/.."

env_value() { grep -E "^$1=" .env | head -n1 | cut -d= -f2-; }
PORT="${API_PORT:-$(env_value API_PORT)}"
BASE="http://localhost:${PORT:-3051}"

status() { curl -s -o /dev/null -w '%{http_code}' "$@" || true; }

# the compose healthcheck already gates this; the loop only absorbs a slow port mapping
for _ in $(seq 1 30); do [ "$(status "$BASE/health/ready")" = 200 ] && break; sleep 2; done
expect_status() { # expected, label, curl args...
  local want="$1" label="$2"; shift 2
  local got; got=$(status "$@")
  if [ "$got" != "$want" ]; then echo "FAIL $label: HTTP $got (expected $want)"; exit 1; fi
  echo "PASS $label"
}
token() { # username password -> access token
  curl -s -X POST "$BASE/connect/token" -d grant_type=password -d client_id=BookStore_App \
    -d "username=$1" --data-urlencode "password=$2" -d scope=BookStore |
    sed -n 's/.*"access_token"[[:space:]]*:[[:space:]]*"\([^"]*\)".*/\1/p'
}

expect_status 200 "GET /health/live"  "$BASE/health/live"
expect_status 200 "GET /health/ready" "$BASE/health/ready"
expect_status 200 "GET /swagger/v1/swagger.json" "$BASE/swagger/v1/swagger.json"

ADMIN_TOKEN=$(token admin "$(env_value Seed__AdminPassword)")
READER_TOKEN=$(token reader "$(env_value Seed__ReaderPassword)")
[ -n "$ADMIN_TOKEN" ] || { echo "FAIL admin sign-in"; exit 1; }
[ -n "$READER_TOKEN" ] || { echo "FAIL reader sign-in"; exit 1; }
echo "PASS admin and reader sign in"

[ -z "$(token admin 'Wrong-Password-1!')" ] || { echo "FAIL a wrong password was accepted"; exit 1; }
echo "PASS a wrong password is rejected"

BOOKS=$(curl -s -H "Authorization: Bearer $READER_TOKEN" "$BASE/api/app/book?MaxResultCount=1" | sed -n 's/.*"totalCount"[[:space:]]*:[[:space:]]*\([0-9]*\).*/\1/p')
[ "${BOOKS:-0}" -ge 30 ] || { echo "FAIL expected >= 30 books, got '${BOOKS:-none}'"; exit 1; }
echo "PASS $BOOKS books are served"
