#!/bin/bash
# Starts the harness as its own user. Switching to the agent's user is the only privilege it keeps.
set -euo pipefail

switching='-all,+setuid,+setgid'
exec setpriv --reuid=harness --regid=harness --init-groups \
    --inh-caps="$switching" --ambient-caps="$switching" \
    env HOME=/home/harness dotnet /app/GMForce.AI.Harness.Api.dll "$@"
