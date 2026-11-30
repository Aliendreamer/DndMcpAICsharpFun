#!/bin/sh
# Builds the default chat model `ministral-3-text:8b` in the shared Ollama: the Ministral 3 8B Instruct Q4_K_M GGUF
# (unsloth) with the official ministral-3 template and parser, text only. The `ministral-3:8b` Ollama tag carries a
# vision part that pushes the model to ~10 GB and half onto the CPU on an 8 GB GPU.
set -eu
C=${OLLAMA_CONTAINER:-personalcommandcenter-ollama-1}
H=$(cd "$(dirname "$0")" && pwd)
URL=https://huggingface.co/unsloth/Ministral-3-8B-Instruct-2512-GGUF/resolve/main/Ministral-3-8B-Instruct-2512-Q4_K_M.gguf
T=$(mktemp -d)
curl -fL -o "$T/ministral-3-8b-q4km.gguf" "$URL"   # ~5.2 GB
docker cp "$T/ministral-3-8b-q4km.gguf" "$C:/tmp/ministral-3-8b-q4km.gguf"
docker cp "$H/ministral-3-text.Modelfile" "$C:/tmp/ministral-3-text.Modelfile"
docker exec "$C" ollama create ministral-3-text:8b -f /tmp/ministral-3-text.Modelfile
docker exec "$C" rm -f /tmp/ministral-3-8b-q4km.gguf /tmp/ministral-3-text.Modelfile
rm -r "$T"
