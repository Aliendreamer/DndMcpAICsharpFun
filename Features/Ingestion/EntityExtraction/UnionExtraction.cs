using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

/// <summary>The model selected a type branch; carries the merged fields.</summary>
public sealed record TypedExtraction(EntityType Type, JsonElement Fields, string? Confidence);

/// <summary>The model chose the <c>none</c> branch.</summary>
public sealed record DeclinedExtraction(string? Reason);

/// <summary>No valid output after retries.</summary>
public sealed record FailedExtraction(string? Error);

/// <summary>
/// Result of <see cref="CandidateExtractor.ExtractUnionAsync"/> — the model-selected type and merged
/// fields, a decline, or a failure. Keeps the orchestrator free of response-parsing concerns.
/// Switch over it exhaustively (no catch-all arm): the compiler proves every case is handled.
/// </summary>
public readonly union UnionExtraction(TypedExtraction, DeclinedExtraction, FailedExtraction);

/// <summary>Fields extracted for a forced-type candidate (all chunks merged).</summary>
public sealed record ExtractedFields(JsonElement Fields);

/// <summary>Forced-type field extraction produced no usable chunk.</summary>
public sealed record FieldsExtractionFailed(string Error);

/// <summary>
/// Result of <see cref="CandidateExtractor.ExtractFieldsAsync"/>: merged fields or a failure.
/// Switch over it exhaustively (no catch-all arm).
/// </summary>
public readonly union FieldsExtraction(ExtractedFields, FieldsExtractionFailed);
