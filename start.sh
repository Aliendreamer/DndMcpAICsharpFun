#!/usr/bin/env bash
set -euo pipefail

ENV=${1:?"Usage: ./start.sh <Development|Production>"}

if [[ "$ENV" != "Development" && "$ENV" != "Production" ]]; then
  echo "Error: environment must be Development or Production"
  exit 1
fi

# Each compose file names its own environment and book storage.
if [[ "$ENV" == "Production" ]]; then
  exec docker compose -f docker-compose.prod.yml up --build -d
fi
exec docker compose up --build -d
