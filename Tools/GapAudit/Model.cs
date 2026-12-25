using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Tools.GapAudit;

public enum SourceId
{
    Foundry,
    Aurora,
    MpmbImports,
    MpmbSheet,
}

/// <summary>One entry of another project, its values already under our field names and in our shape.</summary>
/// <param name="NotCompared">The source's keys that were read and have no field of ours.</param>
public sealed record SourceEntry(
    SourceId Source,
    DndVersion Edition,
    EntityType Type,
    string Name,
    string? RaceName,
    string? BookSlug,
    IReadOnlyDictionary<string, JsonElement> Fields,
    IReadOnlyList<string> NotCompared);

/// <summary>One entity of a book file.</summary>
/// <param name="Removed">Fields a review set to nothing: they are not offered again.</param>
/// <param name="FileListValues">Values the book file holds in a list of its own instead of in the entity.</param>
public sealed record OurEntity(
    EntityEnvelope Envelope,
    string Slug,
    DndVersion Edition,
    IReadOnlySet<string> Removed,
    IReadOnlyDictionary<string, JsonElement> FileListValues);