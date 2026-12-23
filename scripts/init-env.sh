#!/usr/bin/env bash
# Creates .env from .env.example and replaces every change-me-... value with a random secret.
# Safe to re-run: it never overwrites an existing .env.
set -euo pipefail
cd "$(dirname "$0")/.."

if [ -e .env ]; then
  echo ".env already exists; leaving it untouched."
  exit 0
fi

rand() { # 24 random alphanumerics + a suffix that satisfies the SQL Server and ABP password policies
  local s
  s=$(head -c 256 /dev/urandom | LC_ALL=C tr -dc 'A-Za-z0-9' | head -c 24)
  printf '%s-aA1' "$s"
}

: > .env
while IFS= read -r line || [ -n "$line" ]; do
  if [[ "$line" =~ ^([A-Za-z_][A-Za-z0-9_]*)=change-me ]]; then
    printf '%s=%s\n' "${BASH_REMATCH[1]}" "$(rand)" >> .env
  else
    printf '%s\n' "$line" >> .env
  fi
done < .env.example
chmod 600 .env 2>/dev/null || true
echo "Created .env with random secrets (it is git-ignored). Next: docker compose up --build"
