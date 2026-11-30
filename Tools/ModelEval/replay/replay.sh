#!/bin/sh
# Replays saved eval turns with a prompt variant. 1) fetches the full tool results the turns used
# (via the app container, keys stay there; cached in $REPLAY_DIR), 2) asks Ollama for the answer only.
# usage: replay.sh <report.json> <persona.md> [--suffix F] [--closing F] [--label L] [case ids]
set -e
H=$(cd "$(dirname "$0")" && pwd); W=${REPLAY_DIR:-${TMPDIR:-/tmp}/replay}; mkdir -p "$W"
REPORT=$1; PERSONA=$2; shift 2
OPTS=""; while [ "${1#--}" != "$1" ]; do cp "$2" "$W/" 2>/dev/null || true; { [ "$1" = --label ] || [ "$1" = --think ] || [ "$1" = --model ] || [ "$1" = --native ] || [ "$1" = --repeat-penalty ] || [ "$1" = --sampling ]; } && OPTS="$OPTS $1 $2" || OPTS="$OPTS $1 /w/$(basename "$2")"; shift 2; done
cp "$PERSONA" "$W/persona.md"
REPLAY_DIR=$W python3 "$H/replay.py" needs "$REPORT" "$@" > "$W/needs.txt"
if [ -s "$W/needs.txt" ]; then
  docker cp "$H/fetch.sh" dndmcpaicsharpfun-app-1:/tmp/fetch.sh >/dev/null
  docker exec -i dndmcpaicsharpfun-app-1 sh /tmp/fetch.sh < "$W/needs.txt" > "$W/fetched.txt"
  REPLAY_DIR=$W python3 "$H/replay.py" ingest "$W/needs.txt" "$W/fetched.txt"
fi
docker run --rm --network container:dndmcpaicsharpfun-app-1 -e REPLAY_DIR=/w -v "$W":/w -v "$H":/h:ro \
  -v "$PWD/Tools/ModelEval/cases":/app/Tools/ModelEval/cases:ro -v "$PWD/$REPORT":/app/report.json:ro -w /app \
  python:3-alpine python /h/replay.py run /app/report.json /w/persona.md $OPTS "$@"
