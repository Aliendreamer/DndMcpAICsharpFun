#!/bin/sh
# Multi-turn context test (see multiturn.py). Needs docker (run with the sandbox off), the app up.
# usage: multiturn.sh <persona.md> [--closing F] [--label L] [conversation ids]
set -e
H=$(cd "$(dirname "$0")" && pwd); RP="$H/../replay"; W=${REPLAY_DIR:-${TMPDIR:-/tmp}/replay}; mkdir -p "$W"
PERSONA=$1; shift
OPTS=""; while [ "${1#--}" != "$1" ]; do cp "$2" "$W/" 2>/dev/null || true; [ "$1" = --label ] && OPTS="$OPTS $1 $2" || OPTS="$OPTS $1 /w/$(basename "$2")"; shift 2; done
cp "$PERSONA" "$W/persona.md"
run() { docker run --rm --network container:dndmcpaicsharpfun-app-1 -e REPLAY_DIR=/w -v "$W":/w -v "$H/..":/m:ro \
  -v "$PWD/Tools/ModelEval/cases":/app/Tools/ModelEval/cases:ro -w /app python:3-alpine python /m/multiturn/multiturn.py "$@"; }
fetch() {
  run needs > "$W/needs-mt.txt"
  [ -s "$W/needs-mt.txt" ] || return 1
  docker cp "$RP/fetch.sh" dndmcpaicsharpfun-app-1:/tmp/fetch.sh >/dev/null
  docker exec -i dndmcpaicsharpfun-app-1 sh /tmp/fetch.sh < "$W/needs-mt.txt" > "$W/fetched-mt.txt"
  REPLAY_DIR=$W python3 "$RP/replay.py" ingest "$W/needs-mt.txt" "$W/fetched-mt.txt"
}
fetch || true
# A run that asks for uncached tools is repeated once they are fetched (at most 3 rounds).
for i in 1 2 3; do
  run run /w/persona.md $OPTS "$@"
  fetch || break
done
