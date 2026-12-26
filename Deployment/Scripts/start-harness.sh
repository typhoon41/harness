#!/bin/bash
# Starts the harness as its own user. Switching to the agent's user is the only privilege it keeps.
set -euo pipefail

if [[ -n "${LOGS_PASSWORD:-}" ]]; then
    login="$(printf 'harness:%s' "$LOGS_PASSWORD" | base64 --wrap=0)"
    export Serilog__WriteTo__Store__Args__headers__Authorization="Basic $login"
fi
unset LOGS_PASSWORD

switching='-all,+setuid,+setgid'
exec setpriv --reuid=harness --regid=harness --init-groups \
    --inh-caps="$switching" --ambient-caps="$switching" \
    env HOME=/home/harness dotnet /app/GMForce.AI.Harness.Api.dll "$@"
