#!/usr/bin/env bash
# One-command chat-quality eval against the running app. Uses the GPU for ~15-20 minutes.
#   Tools/ModelEval/run-full.sh                          # all questions, 1 run each (fixed seed)
#   Tools/ModelEval/run-full.sh --categories spell,lore  # some categories
#   Tools/ModelEval/run-full.sh --set reference          # 50 harder questions to improve the chat against
#   Tools/ModelEval/run-full.sh --set crosscheck         # 50 others: never tune on these, only compare
#   Tools/ModelEval/run-full.sh --set all                # both (100 questions; about 1 hour)
# Any ModelEval option can be added. The admin key is read inside the app container and never leaves it.
# The report lands in Tools/ModelEval/reports/. Exit: 0 OK, 2 a category regressed, 1 setup trouble.
# The threshold is pinned per set in reports/<set>/baseline.txt (one report file name); move it to raise the bar.
set -euo pipefail
self=$(realpath "$0")
cd "$(dirname "$self")/../.."
set_name=core
rest=()
while [ $# -gt 0 ]; do
  if [ "$1" = --set ]; then set_name=${2:?--set needs core, reference, crosscheck or all}; shift 2; else rest+=("$1"); shift; fi
done
case "$set_name" in
  core) cases=Tools/ModelEval/cases/manual.json; reports=Tools/ModelEval/reports ;;
  # Hand-written questions only: no generated ones.
  reference|crosscheck) cases=Tools/ModelEval/cases/$set_name.json; reports=Tools/ModelEval/reports/$set_name; rest+=(--count 0) ;;
  all)
    worst=0
    for s in reference crosscheck; do
      # Keep going after infra errors (exit 1, e.g. a few timeouts): they must not cost the other set's report.
      c=0; "$self" --set "$s" ${rest[@]+"${rest[@]}"} || c=$?
      case "$c" in 0) ;; 1) worst=1 ;; *) [ "$worst" -eq 1 ] || worst=$c ;; esac
    done
    exit "$worst" ;;
  *) echo "Unknown --set $set_name (core, reference, crosscheck, all)"; exit 1 ;;
esac
mkdir -p "$reports"
app=${APP_CONTAINER:-dndmcpaicsharpfun-app-1}
out=$(mktemp -d)
remote=/tmp/model-eval-$$
cleanup() {
  rm -rf "${out:?}"
  docker exec -u 0 "$app" rm -rf "$remote" >/dev/null 2>&1 || true
}
trap cleanup EXIT

echo "Building the eval tool..."
dotnet publish Tools/ModelEval -c Release -o "$out/bin" -v q --nologo >"$out/build.log" 2>&1 || { tail -20 "$out/build.log"; exit 1; }
# A publish carries the decrypted settings along; the tool does not need them.
rm -rf "$out/bin/Config"
# The threshold: the report named in <reports>/baseline.txt when there is one, else the newest report.
if [ -f "$reports/baseline.txt" ]; then
  baseline="$reports/$(tr -d '[:space:]' < "$reports/baseline.txt")"
  [ -f "$baseline" ] || { echo "baseline.txt names a missing report: $baseline"; exit 1; }
else
  baseline=$(ls -1 "$reports"/*-full.json 2>/dev/null | tail -1 || true)
fi
docker exec "$app" mkdir -p "$remote/reports"
docker cp -q "$out/bin" "$app:$remote/bin"
docker cp -q "$cases" "$app:$remote/manual.json"
args=(--mode full --canonical-dir /books/canonical --manual "$remote/manual.json" --reports-dir "$remote/reports" --set "$set_name")
if [ -n "$baseline" ]; then
  docker cp -q "$baseline" "$app:$remote/baseline.json"
  args+=(--baseline "$remote/baseline.json")
  echo "Comparing with $(basename "$baseline")"
fi
code=0
docker exec -w /app "$app" sh -c '
  key() { sed -n "/\"Admin\"/,/}/s/.*\"ApiKey\" *: *\"\([^\"]*\)\".*/\1/p" "$1" | head -1; }
  ADMIN_API_KEY=$(key "/app/Config/appsettings.${ASPNETCORE_ENVIRONMENT:-Production}.json")
  [ -n "$ADMIN_API_KEY" ] || ADMIN_API_KEY=$(key /app/Config/appsettings.json)
  export ADMIN_API_KEY
  dll=$1; shift
  exec dotnet "$dll" "$@"' sh "$remote/bin/ModelEval.dll" "${args[@]}" ${rest[@]+"${rest[@]}"} || code=$?
report=$(docker exec "$app" sh -c "ls -1 $remote/reports 2>/dev/null | tail -1")
if [ -n "$report" ]; then
  docker cp -q "$app:$remote/reports/$report" "$reports/$report"
  echo "Saved $reports/$report"
  # Trend report (never changes the exit code): trend mode records the report and renders the HTML.
  html=Tools/ModelEval/reports/aieval/$set_name/report.html
  if trend_err=$(dotnet "$out/bin/ModelEval.dll" --mode trend --set "$set_name" --report "$reports/$report" 2>&1); then
    echo "Trend report: $html"
  else
    echo "Trend report not updated: $(printf '%s' "$trend_err" | tail -3 | tr '\n' ' ')"
  fi
fi
exit "$code"
