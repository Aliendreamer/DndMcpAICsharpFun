# <a id="DndMcpAICsharpFun_Features_Ingestion"></a> Namespace DndMcpAICsharpFun.Features.Ingestion

### Namespaces

 [DndMcpAICsharpFun.Features.Ingestion.Entities](DndMcpAICsharpFun.Features.Ingestion.Entities.md)

 [DndMcpAICsharpFun.Features.Ingestion.EntityExtraction](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.md)

 [DndMcpAICsharpFun.Features.Ingestion.Extraction](DndMcpAICsharpFun.Features.Ingestion.Extraction.md)

 [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)

 [DndMcpAICsharpFun.Features.Ingestion.Pdf](DndMcpAICsharpFun.Features.Ingestion.Pdf.md)

 [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)

 [DndMcpAICsharpFun.Features.Ingestion.Tracking](DndMcpAICsharpFun.Features.Ingestion.Tracking.md)

### Classes

 [BlockIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.BlockIngestionOrchestrator.md)

 [BookDeletionService](DndMcpAICsharpFun.Features.Ingestion.BookDeletionService.md)

 [BookFileHash](DndMcpAICsharpFun.Features.Ingestion.BookFileHash.md)

The hash a book's file is known by (<code>IngestionRecord.FileHash</code>): SHA-256 in lower-case hex.

 [BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)

Progress of a long book job: pages (or steps) done of total; <code>Total</code> is 0 while unknown.

 [BookMetadataDeriver](DndMcpAICsharpFun.Features.Ingestion.BookMetadataDeriver.md)

Single source of truth for a book's canonical SourceBook / Edition (shared by the LLM and programmatic pipelines).

 [IngestionQueueWorker](DndMcpAICsharpFun.Features.Ingestion.IngestionQueueWorker.md)

 [IngestionWorkItem](DndMcpAICsharpFun.Features.Ingestion.IngestionWorkItem.md)

 [RegistryReconcileService](DndMcpAICsharpFun.Features.Ingestion.RegistryReconcileService.md)

Metadata-only reconcile for <code>IngestionRecords</code>: a past DB reset can wipe tracking rows
while the vector store (<code>dnd_blocks</code> in Qdrant) still holds the ingested blocks. For every
`BookCatalog` entry that has blocks in Qdrant but no matching <code>IngestionRecord</code>
(matched by <code>DisplayName</code>), this creates a best-effort tracking row from the block count
alone — no re-ingest, no re-embed. Existing records are never modified or deleted.

### Interfaces

 [IBlockIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.IBlockIngestionOrchestrator.md)

 [IBookDeletionService](DndMcpAICsharpFun.Features.Ingestion.IBookDeletionService.md)

 [IIngestionQueue](DndMcpAICsharpFun.Features.Ingestion.IIngestionQueue.md)

### Enums

 [DeleteBookResult](DndMcpAICsharpFun.Features.Ingestion.DeleteBookResult.md)

 [IngestionWorkType](DndMcpAICsharpFun.Features.Ingestion.IngestionWorkType.md)

