#!/usr/bin/env bash
# Runs a command from a clean copy of the repo (read-only mount at /repo, no host bin/obj mixed in).
set -eu
mkdir -p /work
tar -C /repo --exclude=./.git --exclude='bin' --exclude='obj' --exclude=node_modules -cf - . | tar -C /work -xf -
cd /work
exec "$@"
