namespace DndMcpAICsharpFun.Domain;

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
    /// <summary>The background search update after a review; only ever an outcome, never offered as a button.</summary>
    UpdateSearch,
}