#!/bin/bash
# Runs the built image against the stand-in and waits until every ticket of the scenario ended as expected.
# Usage: test-container.sh <harness image> <stand-in image> [AzureBoards|Jira]
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
export HARNESS_IMAGE="$1"
export STAND_IN_IMAGE="$2"
export TICKET_SOURCE="${3:-AzureBoards}"
export HARNESS_CONFIG="$root/GMForce.AI.Harness.StandIn/Configuration"
export CLAUDE_OAUTH_TOKEN="stand-in-secret-claude"
export TICKETS_TOKEN="stand-in-secret-tickets"
export GITHUB_TOKEN="stand-in-secret-github"

compose() {
    docker compose --project-name "harness-test-${TICKET_SOURCE,,}" --file "$root/Deployment/docker-compose.yaml" \
        --file "$root/GMForce.AI.Harness.StandIn/docker-compose.test.yaml" "$@"
}

finish() {
    status=$?
    if (( status != 0 )); then
        compose logs --no-color --tail 200
    fi
    if [[ -z "${KEEP_CONTAINERS:-}" ]]; then
        compose down --volumes --timeout 5
    fi
    exit "$status"
}
trap finish EXIT

# The verdict is read inside the network, so the stand-in needs no published port.
verdict() {
    compose exec -T harness curl --silent --max-time 5 http://stand-in:8080/verdict || true
}

compose up --detach
deadline=$((SECONDS + ${TEST_TIMEOUT:-600}))
until [[ "$(verdict)" == *'"passed":true'* ]]; do
    if [[ -z "$(compose ps --status running --quiet harness)" ]]; then
        echo "The harness has stopped." >&2
        exit 1
    fi
    if (( SECONDS > deadline )); then
        echo "The scenario did not end as expected: $(verdict)" >&2
        exit 1
    fi
    sleep 3
done

# A log line or an image layer with a secret would be a leak.
if compose logs --no-color harness | grep -F "stand-in-secret"; then
    echo "The log contains a secret." >&2
    exit 1
fi
# Each user searches its own folders, because nobody in the container may read all of them. Only status 1 means
# that everything was read and nothing was found.
search() {
    status=0
    compose exec -T --user "$1" harness sh -c "grep -rlF stand-in-secret $2" || status=$?
    if (( status != 1 )); then
        echo "A file in '$2' contains a secret or could not be read." >&2
        exit 1
    fi
}
search harness "/app /data/harness /data/mirror"
search agent "/data/agent /home/agent"

# The runs must outlive the container, as in a deployment.
runs() {
    compose exec -T harness sh -c "curl --silent --fail --max-time 5 http://localhost:8080/api/runs | jq --raw-output '.runs[].id' | sort"
}
before="$(runs)"
compose up --detach --force-recreate --no-deps --wait --wait-timeout 180 harness
if [[ -z "$before" || "$(runs)" != "$before" ]]; then
    echo "The runs are gone after the container was replaced." >&2
    exit 1
fi

# Another website must not be able to press the page's buttons.
answer="$(compose exec -T harness sh -c "curl --silent --output /dev/null --write-out '%{http_code}' --request POST \
    --header 'Origin: https://elsewhere.example' --header 'Sec-Fetch-Site: cross-site' \
    http://localhost:8080/api/runs/00000000-0000-0000-0000-000000000001/retry")"
if [[ "$answer" != 400 && "$answer" != 403 ]]; then
    echo "A request from another website was answered with $answer." >&2
    exit 1
fi
echo "The scenario passed with $TICKET_SOURCE."
