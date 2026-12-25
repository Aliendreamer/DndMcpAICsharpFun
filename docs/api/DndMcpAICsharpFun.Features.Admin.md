# <a id="DndMcpAICsharpFun_Features_Admin"></a> Namespace DndMcpAICsharpFun.Features.Admin

### Namespaces

 [DndMcpAICsharpFun.Features.Admin.Books](DndMcpAICsharpFun.Features.Admin.Books.md)

 [DndMcpAICsharpFun.Features.Admin.Maintenance](DndMcpAICsharpFun.Features.Admin.Maintenance.md)

 [DndMcpAICsharpFun.Features.Admin.Review](DndMcpAICsharpFun.Features.Admin.Review.md)

### Classes

 [AdminApiKeyMiddleware](DndMcpAICsharpFun.Features.Admin.AdminApiKeyMiddleware.md)

 [AdminOptions](DndMcpAICsharpFun.Features.Admin.AdminOptions.md)

 [BookRegistrationResult.BadRequest](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.BadRequest.md)

 [BookRegistrationResult](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.md)

 [BookRegistrationService](DndMcpAICsharpFun.Features.Admin.BookRegistrationService.md)

 [BooksAdminEndpoints](DndMcpAICsharpFun.Features.Admin.BooksAdminEndpoints.md)

 [BulkAcceptRequest](DndMcpAICsharpFun.Features.Admin.BulkAcceptRequest.md)

 [BulkAcceptResponse](DndMcpAICsharpFun.Features.Admin.BulkAcceptResponse.md)

 [CanonicalCoverageWarning](DndMcpAICsharpFun.Features.Admin.CanonicalCoverageWarning.md)

Non-blocking 5etools coverage summary for one canonical file (Task 6, surface b): a book below
full coverage against its 5etools source is reported here — never as a `CanonicalValidationFailure`,
so it can never turn <code>POST /admin/canonical/validate</code> into a 422.

 [CanonicalNeedsReviewWarning](DndMcpAICsharpFun.Features.Admin.CanonicalNeedsReviewWarning.md)

 [CanonicalSidecarFiles](DndMcpAICsharpFun.Features.Admin.CanonicalSidecarFiles.md)

Sidecar JSON files written alongside a book's canonical <code>&lt;slug&gt;.json</code>
(errors / warnings / declined records and run checkpoints). They are NOT
`CanonicalJsonFile` documents, so any
enumeration of canonical files for validation or normalization MUST skip them — otherwise
the loader fails trying to parse a sidecar (e.g. <code>&lt;slug&gt;.declined.json</code>) as a
canonical file.

 [CanonicalValidationEndpoints](DndMcpAICsharpFun.Features.Admin.CanonicalValidationEndpoints.md)

 [CanonicalValidationFailure](DndMcpAICsharpFun.Features.Admin.CanonicalValidationFailure.md)

 [CanonicalValidationReport](DndMcpAICsharpFun.Features.Admin.CanonicalValidationReport.md)

 [CanonicalValidationService](DndMcpAICsharpFun.Features.Admin.CanonicalValidationService.md)

 [CanonicalValidationWarning](DndMcpAICsharpFun.Features.Admin.CanonicalValidationWarning.md)

 [DndChatEvalTurnRunner](DndMcpAICsharpFun.Features.Admin.DndChatEvalTurnRunner.md)

 [BookRegistrationResult.Duplicate](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.Duplicate.md)

The same file content is already registered; the message names that book.

 [EvalAdminEndpoints](DndMcpAICsharpFun.Features.Admin.EvalAdminEndpoints.md)

 [EvalMessage](DndMcpAICsharpFun.Features.Admin.EvalMessage.md)

One prior chat message; Role is "user" or "assistant".

 [EvalToolRequest](DndMcpAICsharpFun.Features.Admin.EvalToolRequest.md)

One chat tool call: the tool's name and its arguments, as the model would send them.

 [EvalTraceTag](DndMcpAICsharpFun.Features.Admin.EvalTraceTag.md)

How an eval turn is grouped in Langfuse.

 [EvalTurnRequest](DndMcpAICsharpFun.Features.Admin.EvalTurnRequest.md)

 [EvalTurnResponse](DndMcpAICsharpFun.Features.Admin.EvalTurnResponse.md)

 [FivetoolsAdminEndpoints](DndMcpAICsharpFun.Features.Admin.FivetoolsAdminEndpoints.md)

 [NeedsReviewEndpoints](DndMcpAICsharpFun.Features.Admin.NeedsReviewEndpoints.md)

 [NeedsReviewItem](DndMcpAICsharpFun.Features.Admin.NeedsReviewItem.md)

 [NeedsReviewListResponse](DndMcpAICsharpFun.Features.Admin.NeedsReviewListResponse.md)

 [NeedsReviewService](DndMcpAICsharpFun.Features.Admin.NeedsReviewService.md)

 [ProgrammaticEntityReviewException](DndMcpAICsharpFun.Features.Admin.ProgrammaticEntityReviewException.md)

Raised when the legacy HTTP triage is pointed at a programmatic entity (reviewed only via /admin/review).

 [RegisterBookRequest](DndMcpAICsharpFun.Features.Admin.RegisterBookRequest.md)

 [RepositoryEvalUserResolver](DndMcpAICsharpFun.Features.Admin.RepositoryEvalUserResolver.md)

 [ResolveRequest](DndMcpAICsharpFun.Features.Admin.ResolveRequest.md)

 [RetrievalAdminEndpoints](DndMcpAICsharpFun.Features.Admin.RetrievalAdminEndpoints.md)

 [RetrievalBackfillService](DndMcpAICsharpFun.Features.Admin.RetrievalBackfillService.md)

One-time backfill for the stable <code>source_key</code> migration: stamps <code>source_key</code>
onto every existing block in <code>dnd_blocks</code> keyed by its <code>source_book</code> display name,
using `BookCatalog` as the mapping. Safe to run repeatedly (idempotent) — each
call re-applies the same key to the same blocks and returns the same per-book counts.

 [BookRegistrationResult.Success](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.Success.md)

 [BookRegistrationResult.Unprocessable](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.Unprocessable.md)

### Interfaces

 [IEvalTurnRunner](DndMcpAICsharpFun.Features.Admin.IEvalTurnRunner.md)

Seam over `RunTurnAsync` so the endpoint is testable without the chat stack.

 [IEvalUserResolver](DndMcpAICsharpFun.Features.Admin.IEvalUserResolver.md)

Resolves the seeded <code>eval</code> user's id (null when absent).

