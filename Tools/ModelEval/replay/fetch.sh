# Runs inside the app container. stdin: one {"name":..,"arguments":{..}} per line, or LIST (MCP tool schemas).
# stdout: one JSON per input line. Keys are read here and never leave the container.
cfg() { for f in /app/Config/appsettings.${ASPNETCORE_ENVIRONMENT:-Production}.json /app/Config/appsettings.json; do
  v=$(sed -n "/\"$1\" *:/,/}/s/.*\"ApiKey\" *: *\"\\([^\"]*\\)\".*/\\1/p" $f 2>/dev/null | head -1); [ -n "$v" ] && { echo "$v"; return; }; done; }
K=$(cfg Mcp); A=$(cfg Admin)
p() { curl -s -m 120 -X POST http://localhost:5101/mcp -H "X-Mcp-Api-Key: $K" -H "Content-Type: application/json" -H "Accept: application/json, text/event-stream" "$@"; }
while IFS= read -r q; do
  if [ "$q" = LIST ]; then
    # MCP SDK 2.x server is stateless: no initialize/session, one request per call.
    p -d '{"jsonrpc":"2.0","id":1,"method":"tools/list","params":{}}' | sed -n 's/^data: //p' | head -1
  else
    curl -s -m 300 -X POST http://localhost:5101/admin/eval/tool -H "X-Admin-Api-Key: $A" -H "Content-Type: application/json" -d "$q" | tr -d '\n'; echo
  fi
done
