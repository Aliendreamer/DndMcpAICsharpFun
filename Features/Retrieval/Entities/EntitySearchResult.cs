using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Retrieval.Entities;

public sealed record EntitySearchResult(
    string Id,
    EntityType Type,
    string Name,
    string SourceBook,
    string Edition,
    int? Page,
    IReadOnlyList<string> SettingTags,
    string Snippet,
    float Score,
    // Authority label (extraction-authority-ladder T3): canon / canon-unindexed /
    // verified-thirdparty / homebrew. Surfaced so consumers can down-weight or filter on provenance.
    string Authority = "",
    // ModelPicks: the parts of a long text, numbered from 1, each named by its headings.
    IReadOnlyList<string>? Parts = null,
    // The ids of the entry's own book's Lore entries; null when it has none or the point predates the field.
    IReadOnlyList<string>? RelatedLore = null);

public sealed record EntityDiagnosticResult(
    string Id,
    EntityType Type,
    string Name,
    string SourceBook,
    string Edition,
    int? Page,
    IReadOnlyList<string> SettingTags,
    string PointId,
    System.Text.Json.JsonElement Fields,
    float Score,
    string Authority = "");