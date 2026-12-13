using DndMcpAICsharpFun.Features.Ingestion;

namespace DndMcpAICsharpFun.Features.Admin.Books;

/// <summary>A per-book administration action (Admin ▸ Books). Stored as a string on the book row.</summary>
public enum BookAction
{
    IngestText,
    ExtractEntities,
    ApplyOverrides,
    FillFields,
    ReembedEntities,
    SyncRelatedLore,
    RebuildRuleTables,
    RenderPages,
    Delete,
}

public static class BookActionMap
{
    /// <summary>The one place an ingestion queue work type is mapped to the admin action it represents.</summary>
    public static BookAction From(IngestionWorkType type) => type switch
    {
        IngestionWorkType.IngestBlocks => BookAction.IngestText,
        IngestionWorkType.IngestEntities => BookAction.ReembedEntities,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "No book action for this work type."),
    };
}