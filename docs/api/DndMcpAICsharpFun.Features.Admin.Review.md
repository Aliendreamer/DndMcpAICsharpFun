# <a id="DndMcpAICsharpFun_Features_Admin_Review"></a> Namespace DndMcpAICsharpFun.Features.Admin.Review

### Classes

 [EntityReviewService](DndMcpAICsharpFun.Features.Admin.Review.EntityReviewService.md)

The admin review surface for programmatically extracted entities (canonical files with schema "2").
Every write follows one flow: load overrides, change them, save, re-derive the entity in the canonical file,
rewrite the file, then re-index that one entity (an entity that is not Accepted is removed from dnd_entities).

 [FieldHints](DndMcpAICsharpFun.Features.Admin.Review.FieldHints.md)

Short hints for the review page: what shape a field takes (from the type's fields schema) and an example
value taken from an accepted entity of the same type.

 [ReviewBooks](DndMcpAICsharpFun.Features.Admin.Review.ReviewBooks.md)

 [ReviewListItem](DndMcpAICsharpFun.Features.Admin.Review.ReviewListItem.md)

 [ReviewReindexJob](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexJob.md)

 [ReviewReindexQueue](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexQueue.md)

Review saves and approvals write the canonical file and return at once; re-indexing the entity into
dnd_entities (an embedding call that waits on Ollama loading its model, ~7 s) runs here in the background.

 [ReviewReindexWorker](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexWorker.md)

