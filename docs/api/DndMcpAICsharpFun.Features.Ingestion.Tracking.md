# <a id="DndMcpAICsharpFun_Features_Ingestion_Tracking"></a> Namespace DndMcpAICsharpFun.Features.Ingestion.Tracking

### Classes

 [BookEditionFilter](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookEditionFilter.md)

Reads the <code>edition</code> filter: "2014", "2024" or an enum name such as "Edition2024"; empty means no filter.

 [BookListQuery](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookListQuery.md)

A filtered, ordered (by name) slice of the book registry. <code class="paramref">Search</code> is a case-insensitive
"contains" on the display name or the 5etools source key. The slice starts at <code class="paramref">Offset</code> when
given, else at the start of <code class="paramref">Page</code> (1-based).

 [BookRecordPage](DndMcpAICsharpFun.Features.Ingestion.Tracking.BookRecordPage.md)

 [IngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IngestionTracker.md)

### Interfaces

 [IBookListInvalidator](DndMcpAICsharpFun.Features.Ingestion.Tracking.IBookListInvalidator.md)

Told by the tracker when book records are added or removed, so cached book lists are dropped.

 [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

