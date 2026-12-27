using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Features.Cosmere;

/// <summary>The box of a record on one page and column, in PDF points.</summary>
public sealed record CosmereMark(int Page, IReadOnlyList<int> Box);

public sealed record CosmereQuestion(string Check, int Page, string Detail);

public sealed record CosmereRecord(
    string Id, string Kind, string Name, IReadOnlyList<string> Place, int Page,
    IReadOnlyList<CosmereMark> Marks, JsonElement Fields, string Text, IReadOnlyList<CosmereQuestion> Questions);

public sealed record CosmereContent(string Title, int Level, int Page);

/// <summary>The records of a book as the last reading made them: <c>&lt;slug&gt;.records.json</c>.</summary>
/// <param name="PageOffset">PDF page minus printed page; null when no page prints a number.</param>
public sealed record CosmereRecordsFile(
    string Game, string Book, int? PageOffset, IReadOnlyList<double> PageSize,
    IReadOnlyList<CosmereContent> Contents, IReadOnlyList<CosmereRecord> Records);

/// <param name="Read">The value as the reader gave it when it was corrected; JSON null when it had left the field out.</param>
/// <param name="Seen">For a record whose id got a twin number: SHA-256 of the record as read when it was corrected.</param>
public sealed record RecordCorrection(
    string RecordId, string Field, JsonElement Read, JsonElement Value, string Reason, DateTimeOffset At,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Seen = null);

/// <param name="Seen">SHA-256 of the record as read when it was approved.</param>
public sealed record RecordApproval(string RecordId, string Seen, string Reason, DateTimeOffset At);

/// <summary>What people decided about a book's records: <c>&lt;slug&gt;.overrides.json</c>. A reading never writes it.</summary>
public sealed record RecordOverrides(IReadOnlyList<RecordCorrection> Corrections, IReadOnlyList<RecordApproval> Approvals)
{
    public static readonly RecordOverrides None = new([], []);
}

/// <param name="Record">The record with its corrections laid over it, and the questions still open.</param>
/// <param name="Shown">What a save says it was looking at: the record as read and its corrections.</param>
public sealed record ReviewedRecord(
    CosmereRecord Record, IReadOnlyList<RecordCorrection> Corrections, RecordApproval? Approval, string Shown);

/// <summary>A save made over something newer than the page showed.</summary>
public sealed class RecordChangedException() : InvalidOperationException(
    "This record changed since you opened it: the book was read again, or someone else saved. " +
    "It now shows the newest: look, and save once more.");

/// <summary>A correction (or, without a field, an approval) whose record is no longer in the book's records.</summary>
public sealed record GoneOverride(string RecordId, string? Field);

/// <param name="Read">The records file as the reading wrote it, without anything people decided.</param>
public sealed record OverlayResult(
    IReadOnlyList<ReviewedRecord> Records, IReadOnlyList<GoneOverride> Gone, CosmereRecordsFile Read);

/// <summary>The names of a record's parts that can be corrected.</summary>
public static class RecordFields
{
    public const string Name = "name";
    public const string Text = "text";

    /// <summary>Before the key of one of <see cref="CosmereRecord.Fields"/>, as in <c>fields.price</c>.</summary>
    public const string Prefix = "fields.";
}

/// <summary>The check the app adds itself: a correction or approval whose place now reads differently.</summary>
public static class RecordChecks
{
    public const string Changed = "changed";

    /// <summary>The detail of <see cref="Changed"/> when it is the approval that no longer holds.</summary>
    public const string Approval = "approval";
}

public static class CosmereJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };
}