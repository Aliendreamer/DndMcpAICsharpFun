## 1. Comments

- [x] 1.1 Escape `D&D`, name the types that are gone in plain text, give the two overrides in `LookOnlyInterceptor.cs` their own summary
- [x] 1.2 `KeycloakOptions.cs`: the secret comes from the settings file, not from an environment variable

## 2. The script

- [x] 2.1 Pin DocFX in `.config/dotnet-tools.json`
- [x] 2.2 `Tools/ApiDocs/`: settings, filter, script; `docs/api/` generated, twice the same
- [x] 2.3 A broken reference stops it (tried in a copy)
- [x] 2.4 `docs/api/**` out of `.markdownlint-cli2.jsonc`

## 3. Finish

- [x] 3.1 README and CLAUDE.md; `pnpm lint:md` with no error
- [x] 3.2 The app builds without a warning; no documentation file in `dotnet publish`
- [x] 3.3 Commit, archive
