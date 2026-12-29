#!/bin/bash
# Starts an image on this server and goes back to the previous one when it does not become healthy.
# Usage: deploy.sh <folder> <image>, with CLAUDE_OAUTH_TOKEN, TICKETS_TOKEN, GITHUB_TOKEN and LOGS_PASSWORD in the environment, and with
# OPENAI_API_KEY when a stage in agents.json has an agent of Codex.
set -euo pipefail

folder="$1"
image="$2"
source="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
: "${CLAUDE_OAUTH_TOKEN:?is missing}" "${TICKETS_TOKEN:?is missing}" "${GITHUB_TOKEN:?is missing}" "${LOGS_PASSWORD:?is missing}"
# Azure Pipelines passes a secret that does not exist as its own name, such as $(TicketsToken).
for token in "$CLAUDE_OAUTH_TOKEN" "$TICKETS_TOKEN" "$GITHUB_TOKEN" "$LOGS_PASSWORD"; do
    if [[ "$token" == '$('* ]]; then
        echo "The variable group Production has no secret ${token:2:-1}." >&2
        exit 1
    fi
done
if [[ "${OPENAI_API_KEY:=}" == '$('* ]]; then
    OPENAI_API_KEY=""
fi

for file in harness.json agents.json; do
    if [[ ! -f "$folder/Configuration/$file" ]]; then
        echo "Put the settings into $folder/Configuration/$file first." >&2
        exit 1
    fi
done

cd "$folder"
# Files with secrets are readable only by the user who deploys.
umask 077
for file in .env docker-compose.yaml; do
    rm -f "$file.previous"
    if [[ -f "$file" ]]; then
        cp "$file" "$file.previous"
    fi
done
if [[ "$source" != "$PWD" ]]; then
    cp "$source/docker-compose.yaml" docker-compose.yaml
fi
rm -f .env
cat > .env <<EOF
HARNESS_IMAGE='$image'
CLAUDE_OAUTH_TOKEN='$CLAUDE_OAUTH_TOKEN'
OPENAI_API_KEY='$OPENAI_API_KEY'
TICKETS_TOKEN='$TICKETS_TOKEN'
GITHUB_TOKEN='$GITHUB_TOKEN'
LOGS_PASSWORD='$LOGS_PASSWORD'
EOF

# The shell's variables would win over the file, also when going back to the previous version.
unset CLAUDE_OAUTH_TOKEN OPENAI_API_KEY TICKETS_TOKEN GITHUB_TOKEN LOGS_PASSWORD token
# Compose must not own the volume with the runs, or "docker compose down --volumes" would delete them. Changes nothing when it exists.
docker volume create harness_harness-data > /dev/null
start() {
    docker compose --project-name harness up --detach --wait --wait-timeout "${HEALTH_TIMEOUT:-180}"
}

if start; then
    rm -f .env.previous docker-compose.yaml.previous
    docker image prune --all --force --filter "label=org.opencontainers.image.title=harness" > /dev/null
    echo "$image is running."
    exit 0
fi

docker compose --project-name harness logs --no-color --tail 50 harness >&2 || true
if [[ -f .env.previous ]]; then
    mv .env.previous .env
    mv docker-compose.yaml.previous docker-compose.yaml
    start
    echo "$image did not become healthy. The previous version is running again." >&2
else
    docker compose --project-name harness down
    echo "$image did not become healthy and there is no previous version." >&2
fi
exit 1
