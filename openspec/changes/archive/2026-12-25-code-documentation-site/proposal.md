## Why

The code carries about 6,200 lines of XML doc comments that can only be read one file at a time. The owner wants documentation generated from them, with .NET
tooling (roadmap 60), kept in git and not published.

## What Changes

- One script, `Tools/ApiDocs/generate.sh`, writes the documentation of the code to `docs/api` as Markdown. The owner runs it by hand and commits the result.
- DocFX is pinned as a local .NET tool, so every run uses the same version.
- Database migrations, the methods Razor generates and `_Imports` are left out.
- A DocFX warning (a broken reference, a malformed comment) stops the script. The comments that caused one are fixed.

Not part of it: a website, publishing, a pipeline step, writing the comments that are missing.

## Capabilities

### New Capabilities

- `code-documentation-site`: what the generated documentation holds, how it is made, and what it must not change.

### Modified Capabilities

None.

## Impact

New `Tools/ApiDocs/` and the generated `docs/api/`; an entry in `.config/dotnet-tools.json`; an exclusion in `.markdownlint-cli2.jsonc`; comment fixes in six source
files; a section in README. No change to how the app behaves.
