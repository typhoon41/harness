#!/bin/bash
# Replaces itself with a command that runs as another user and can never become a different one again.
# Usage: run-as <user> <command> [arguments]
set -euo pipefail

user="$1"
shift

# A user can read the environment of each of its own processes, so no setting of the harness may reach one.
for name in "${!Harness__@}" "${!Serilog__@}"; do
    unset "$name"
done

exec setpriv --reuid="$user" --regid="$user" --init-groups --inh-caps=-all --ambient-caps=-all --no-new-privs -- "$@"
