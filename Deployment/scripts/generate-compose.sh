#!/bin/bash
# Writes Deployment/docker-compose.yaml from the Aspire host. With --check it only fails when the file is out of date.
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")/../.."
output="$(mktemp --directory)"
trap 'rm -rf "$output"' EXIT
target="$output"
if command -v cygpath > /dev/null; then
    target="$(cygpath --mixed "$output")"
fi

aspire publish --apphost GMForce.AI.Harness.Host/GMForce.AI.Harness.Host.csproj --output-path "$target" --non-interactive

if [[ "${1:-}" == "--check" ]]; then
    diff --strip-trailing-cr "$output/docker-compose.yaml" Deployment/docker-compose.yaml \
        || { echo "Run Deployment/scripts/generate-compose.sh and commit the result." >&2; exit 1; }
else
    tr -d '\r' < "$output/docker-compose.yaml" > Deployment/docker-compose.yaml
fi
