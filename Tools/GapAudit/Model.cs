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
/// <param name="Books">The books the source says it is in, by title or short key, the first printing named first.</param>
/// <param name="NotCompared">The source's keys that were read and have no field of ours.</param>
public sealed record SourceEntry(
    SourceId Source,
    DndVersion Edition,
    EntityType Type,
    string Name,
    string? RaceName,
    IReadOnlyList<string> Books,
    IReadOnlyDictionary<string, JsonElement> Fields,
    IReadOnlyList<string> NotCompared);

/// <summary>One entity of a book file.</summary>
/// <param name="BookTitle">The title the book file gives itself.</param>
/// <param name="Removed">Fields a review set to nothing: they are not offered again.</param>
/// <param name="FileListValues">Values the book file holds in a list of its own instead of in the entity.</param>
public sealed record OurEntity(
    EntityEnvelope Envelope,
    string Slug,
    string BookTitle,
    DndVersion Edition,
    IReadOnlySet<string> Removed,
    IReadOnlyDictionary<string, JsonElement> FileListValues);