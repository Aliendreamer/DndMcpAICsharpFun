#!/usr/bin/env bash
set -euo pipefail

ENV=${1:?"Usage: ./start.sh <Development|Production>"}

if [[ "$ENV" != "Development" && "$ENV" != "Production" ]]; then
  echo "Error: environment must be Development or Production"
  exit 1
fi

# The commit shown at the bottom of every page (the image is built without .git).
GIT_REV=$(git rev-parse HEAD 2>/dev/null || true)
export GIT_REV

# Each compose file names its own environment and book storage.
if [[ "$ENV" == "Production" ]]; then
  exec docker compose -f docker-compose.prod.yml up --build -d
fi
exec docker compose up --build -d
