# Tasks

## 1. Guard

- [x] 1.1 Tests in `ExtractProgrammaticEndpointTests`: 409 without force when the canonical file exists (nothing
      queued); 202 with `force=true`; 202 when no canonical file exists (temp `CanonicalDirectory`)
- [x] 1.2 `ExtractProgrammatic` takes `bool? force` and `IOptions<EntityIngestionOptions>`; returns 409 when the
      canonical file exists and `force` is not true

## 2. API docs

- [x] 2.1 `DndMcpAICsharpFun.http`: document `force` and the 409; add a `?force=true` example
- [x] 2.2 `dnd-mcp-api.insomnia.json`: same change, kept in sync

## 3. Verify

- [x] 3.1 Build 0 warnings; full test suite green
