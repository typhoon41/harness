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
export OPENAI_API_KEY="stand-in-secret-openai"
export TICKETS_TOKEN="stand-in-secret-tickets"
export GITHUB_TOKEN="stand-in-secret-github"
export LOGS_PASSWORD="stand-in-secret-logs"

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
deadline=$((SECONDS + ${TEST_TIMEOUT:-1800}))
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

# A log line or an image layer with a secret would be a leak. The scenario's own commands are logged too and contain
# "stand-in-secret" as a search text, so only the whole values count.
secrets='stand-in-secret-(claude|openai|tickets|github|logs)'
if compose logs --no-color harness | grep -E "$secrets"; then
    echo "The log contains a secret." >&2
    exit 1
fi
# Each user searches its own folders, because nobody in the container may read all of them. Only status 1 means
# that everything was read and nothing was found.
search() {
    status=0
    compose exec -T --user "$1" harness sh -c "grep -rlE '$secrets' $2" || status=$?
    if (( status != 1 )); then
        echo "A file in '$2' contains a secret or could not be read." >&2
        exit 1
    fi
}
search harness "/app /data/harness /data/mirror"
search agent "/data/agent /home/agent"
search reader "/home/reader"

# Asks the log store for one entry. The harness sends its entries every few seconds.
logged() {
    compose exec -T harness curl --silent --fail --max-time 10 --user "harness:$LOGS_PASSWORD" \
        --data-urlencode "query=$1" --data-urlencode "limit=1" http://logs:9428/select/logsql/query
}
sleep 5
for query in 'Kind:=Prompt RunId:*' 'Kind:=ToolCall _msg:"git commit"' 'Kind:=ToolResult' 'Kind:=ToolError' 'Kind:=result _msg:total_cost_usd' 'Command:git' \
    'Log:=Decisions Stage:=Estimation Choice:="quick does Coding"' 'Log:=Coding _msg:"loaded these skills"' \
    'Log:=Coding Agent:=foreign _msg:"loaded these skills"' 'Log:=Review Agent:=foreign _msg:"loaded these skills"' \
    'Stage:=Review Agent:=foreign Kind:=ToolError' \
    'Log:=Decisions Stage:=Pickup Choice:="leave the ticket for later"' 'Log:=Pickup _msg:"compares the tickets"' \
    'Log:=Decisions Stage:=Review Decider:=owner Choice:="wants changes"' 'Log:=Review _msg:"The greeting is too quiet"' \
    'Log:=Decisions Stage:=Merging _msg:"These checks failed: Build"' 'Log:=Decisions Stage:=Merging _msg:"The base branch has changed"' \
    'Log:=Decisions Stage:=TestDeployment Choice:=wait' 'Log:=Testing _msg:"loaded these skills"' 'Log:=Testing _msg:"Nobody can hear it"'; do
    if [[ -z "$(logged "$query")" ]]; then
        echo "The log store has no entry for: $query" >&2
        exit 1
    fi
done
if [[ -n "$(logged "~\"$secrets\"")" ]]; then
    echo "The log store contains a secret." >&2
    exit 1
fi
# The files for reading: one with the decisions and one per stage, each entry with its ticket and run. A ticket that is
# still being chosen has no run.
labelled() {
    if ! compose exec -T --user harness harness sh -c "grep --quiet --extended-regexp '$2' /data/harness/logs/$1-*.log"; then
        echo "The log file of '$1' is missing or has no labels." >&2
        exit 1
    fi
}
for log in decisions estimation coding publishing review merging testdeployment testing productionnotice handover; do
    labelled "$log" '[A-Z]+[#-][0-9]+ run=[0-9a-f-]{36} stage='
done
labelled pickup 'stage=Pickup'
# Generated code reaches the store over the network, so it must not be able to read or write there.
for path in select/logsql/query?query=* insert/jsonline; do
    answer="$(compose exec -T --user agent harness sh -c "curl --silent --output /dev/null --write-out '%{http_code}' 'http://logs:9428/$path'")"
    if [[ "$answer" != 401 ]]; then
        echo "The log store answered a request without a password with $answer." >&2
        exit 1
    fi
done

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
