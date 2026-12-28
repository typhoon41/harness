#!/bin/bash
# Replaces itself with a command that runs as the agent and can never become another user again.
set -euo pipefail

# The agent can read the environment of every process of its user, so no setting of the harness may reach one.
for name in "${!Harness__@}" "${!Serilog__@}"; do
    unset "$name"
done

exec setpriv --reuid=agent --regid=agent --init-groups --inh-caps=-all --ambient-caps=-all --no-new-privs -- "$@"
