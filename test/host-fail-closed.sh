#!/usr/bin/env bash
# PORT-54: the host must exit with a clear configuration error in Production when a secret is
# missing or still the .env.example placeholder, and must never print the configured value.
set -u
cd "$(dirname "$0")/../src/Acme.BookStore.HttpApi.Host"
dotnet build --nologo -v q -c Release >/dev/null || { echo "build failed"; exit 2; }

check() { # name, expected message fragment, env assignments...
  local name="$1" expect="$2"; shift 2
  local out code
  out=$(env ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS=http://127.0.0.1:5099 "$@" \
        timeout 120 dotnet run --no-build -c Release --no-launch-profile 2>&1); code=$?
  if [ "$code" -eq 0 ] || [ "$code" -eq 124 ]; then echo "FAIL $name: host did not exit with an error (exit=$code)"; return 1; fi
  if ! grep -q "Invalid secret configuration" <<<"$out" || ! grep -q "$expect" <<<"$out"; then
    echo "FAIL $name: no clear configuration error in output"; return 1; fi
  if grep -q "not-a-secret-marker" <<<"$out"; then echo "FAIL $name: value leaked into output"; return 1; fi
  echo "PASS $name (exit=$code)"
}

rc=0
check "both missing"             "StringEncryption__DefaultPassPhrase" || rc=1
check "certificate missing"      "OpenIddict__CertificatePassPhrase"   StringEncryption__DefaultPassPhrase=real-value-not-a-secret-marker || rc=1
check "string-encryption empty"  "StringEncryption__DefaultPassPhrase" StringEncryption__DefaultPassPhrase= OpenIddict__CertificatePassPhrase=real-value-not-a-secret-marker || rc=1
check "both placeholders"        "placeholder"                         StringEncryption__DefaultPassPhrase=change-me-not-a-secret-marker OpenIddict__CertificatePassPhrase=change-me-not-a-secret-marker || rc=1
exit $rc
