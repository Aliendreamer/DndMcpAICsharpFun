using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain.Entities;

/// <summary>Where a weight comes from, best first. <c>Entry</c> is the item's own <c>fields.weight</c> and is never
/// written in the list.</summary>
public enum ItemWeightOrigin { Entry, BookText, FiveTools, Foundry, Confirmed }

/// <summary>One weight of a book file's <c>itemWeights</c>, for an item whose entry has none.</summary>
/// <param name="Sentence">Origin BookText: the sentence of the book that says it.</param>
public sealed record CanonicalItemWeight(
    string EntityId,
    [property: JsonRequired] decimal Pounds,
    ItemWeightOrigin Origin,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Sentence = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Note = null);
