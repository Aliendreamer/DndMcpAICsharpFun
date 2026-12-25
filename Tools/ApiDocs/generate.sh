#!/usr/bin/env bash
# Writes the documentation of the code to docs/api as Markdown, from the comments in the code.
# The pages in docs/api are replaced only when everything was read without a warning.
set -euo pipefail

cd "$(dirname "$0")/../.."
out=docs/api
fresh=obj/api-docs
mkdir -p "$fresh/api"
find "$fresh" -type f -name '*.md' -delete

dotnet tool restore
dotnet docfx metadata Tools/ApiDocs/docfx.json --output "$fresh" --warningsAsErrors

pages=$(find "$fresh/api" -name '*.md' | wc -l)
if [[ "$pages" -eq 0 ]]; then
  echo "Error: no page was written; docs/api is unchanged." >&2
  exit 1
fi

# DocFX leaves a reference inside a sentence as an <xref> tag, which GitHub hides: write the bare name instead.
find "$fresh/api" -name '*.md' -exec perl -pi -e '
  s/\r$//;
  s{<xref href="([^"]+)"[^>]*></xref>}{
    my $name = $1;
    $name =~ s/%([0-9A-Fa-f]{2})/chr hex $1/ge;
    $name =~ s/\(.*//;
    $name =~ s/`+\d+//g;
    $name =~ s/.*\.//;
    "`$name`"
  }ge' {} +
if grep -rlq '<xref' "$fresh/api"; then
  echo "Error: a reference was left as a tag; docs/api is unchanged." >&2
  exit 1
fi

{
  echo "# Code documentation"
  echo
  echo "Generated from the comments in the code by \`Tools/ApiDocs/generate.sh\`. Don't edit these pages: change the comment and run the script."
  echo
  echo "The reasons behind larger decisions are in [docs/adr](../adr/README.md)."
  echo
  grep -lE '^# <a id="[^"]*"></a> Namespace ' "$fresh"/api/*.md | LC_ALL=C sort | while read -r page; do
    name=$(basename "$page" .md)
    echo "- [$name]($name.md)"
  done
} > "$fresh/README.md"

mkdir -p "$out"
find "$out" -type f -name '*.md' -delete
find "$fresh/api" -name '*.md' -exec cp -t "$out" {} +
cp "$fresh/README.md" "$out/README.md"
echo "$pages pages in $out"
