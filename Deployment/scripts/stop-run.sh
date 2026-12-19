#!/bin/bash
# Kills every process of a run, recognised by the variable each of them inherits. Runs as the agent, so it reaches only the agent's.
set -uo pipefail

marker="HARNESS_RUN=$1"

processes_of_run() {
    for folder in /proc/[0-9]*; do
        if [[ -O "$folder" ]] && grep --quiet --null-data --line-regexp --fixed-strings "$marker" "$folder/environ" 2>/dev/null; then
            echo "${folder#/proc/}"
        fi
    done
}

# A process can start another one while its siblings are being killed.
for _ in 1 2 3 4 5; do
    mapfile -t found < <(processes_of_run)
    if (( ${#found[@]} == 0 )); then
        exit 0
    fi
    kill -KILL "${found[@]}" 2>/dev/null
    sleep 0.1
done
exit 1
