using System.Text.Encodings.Web;
using System.Text.Json;

using DndMcpAICsharpFun.Features.Cosmere;

namespace DndMcpAICsharpFun.Features.Ingestion.Programmatic;

/// <summary>
/// The files of a Cosmere book: its text, its records, the report of the reading and what an admin decided about the
/// records. They stand in a folder of their own, because
/// everything that walks the canonical folder expects D&amp;D entries, and nothing of them goes to the search.
/// </summary>
public static class CosmereReading
{
    private const string Folder = "cosmere";
    private const string Report = "report";
    private const string Records = "records";

    private static readonly JsonWriterOptions Readable = new()
    {
        Indented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string BookPath(string canonicalDirectory, string slug) =>
        Path.Combine(canonicalDirectory, Folder, slug + ".json");

    public static string ReportPath(string canonicalDirectory, string slug) =>
        Path.Combine(canonicalDirectory, Folder, slug + ".report.json");

    public static string RecordsPath(string canonicalDirectory, string slug) =>
        Path.Combine(canonicalDirectory, Folder, slug + ".records.json");

    /// <summary>The corrections and approvals of the book's records. Only the app writes it, a reading never.</summary>
    public static string OverridesPath(string canonicalDirectory, string slug) =>
        Path.Combine(canonicalDirectory, Folder, slug + ".overrides.json");

    /// <summary>The key of the book's lock, apart from a D&amp;D book of the same slug.</summary>
    public static string LockKey(string slug) => Folder + "/" + slug;

    /// <summary>
    /// Writes the extractor's result as the book, records and report files, each whole or not at all, and returns the line
    /// that says what was read. A result of another shape is refused before anything is written.
    /// </summary>
    public static async Task<(string Summary, JsonElement Report)> WriteAsync(
        string canonicalDirectory, string slug, JsonElement result, CancellationToken ct)
    {
        if (result.ValueKind != JsonValueKind.Object
            || !result.TryGetProperty("blocks", out var blocks) || blocks.ValueKind != JsonValueKind.Array
            || !result.TryGetProperty(Report, out var report) || report.ValueKind != JsonValueKind.Object)
            throw new InvalidOperationException("The book extractor returned no reading.");
        if (blocks.GetArrayLength() == 0)
            throw new InvalidOperationException("No text was found in this PDF, so nothing was saved. It may be a scanned copy.");
        var (records, recordsReport) = RecordsOf(result);
        var summary = Summarize(report);

        Directory.CreateDirectory(Path.Combine(canonicalDirectory, Folder));
        var bookPath = BookPath(canonicalDirectory, slug);
        var recordsPath = RecordsPath(canonicalDirectory, slug);
        var reportPath = ReportPath(canonicalDirectory, slug);
        try
        {
            await WriteTempAsync(bookPath, writer => WriteWithout(writer, result, Report, Records), ct);
            await WriteTempAsync(recordsPath, writer => WriteWithout(writer, records, Report), ct);
            await WriteTempAsync(reportPath, writer =>
            {
                writer.WriteStartObject();
                foreach (var property in report.EnumerateObject().Where(p => p.Name != Records))
                    property.WriteTo(writer);
                writer.WritePropertyName(Records);
                recordsReport.WriteTo(writer);
                writer.WriteEndObject();
            }, ct);
            // All three are whole before the first one takes its place.
            File.Move(reportPath + ".tmp", reportPath, overwrite: true);
            File.Move(recordsPath + ".tmp", recordsPath, overwrite: true);
            File.Move(bookPath + ".tmp", bookPath, overwrite: true);
        }
        finally
        {
            File.Delete(bookPath + ".tmp");
            File.Delete(recordsPath + ".tmp");
            File.Delete(reportPath + ".tmp");
        }

        return (summary, report);
    }

    private static (JsonElement Records, JsonElement Report) RecordsOf(JsonElement result)
    {
        const string refused = "The book extractor returned no records, so nothing was saved.";
        if (!result.TryGetProperty(Records, out var records) || records.ValueKind != JsonValueKind.Object
            || !records.TryGetProperty(Report, out var report) || report.ValueKind != JsonValueKind.Object)
            throw new InvalidOperationException(refused);
        try
        {
            // Read as the app will read it, so a file it could not open is never saved.
            var read = records.Deserialize<CosmereRecordsFile>(CosmereJson.Options)!;
            if (read.Records.Any(r => r.Fields.ValueKind != JsonValueKind.Object)
                || read.Records.DistinctBy(r => r.Id).Count() != read.Records.Count)
                throw new InvalidOperationException(refused);
        }
        catch (JsonException ex)
        {
            // Only the place: the parser's own message can quote the book.
            throw new InvalidOperationException($"{refused} The answer's shape is wrong at {ex.Path}.");
        }

        return (records, report);
    }

    private static void WriteWithout(Utf8JsonWriter writer, JsonElement source, params string[] left)
    {
        writer.WriteStartObject();
        foreach (var property in source.EnumerateObject().Where(p => !left.Contains(p.Name)))
            property.WriteTo(writer);
        writer.WriteEndObject();
    }

    private static async Task WriteTempAsync(string path, Action<Utf8JsonWriter> write, CancellationToken ct)
    {
        await using var stream = File.Create(path + ".tmp");
        await using var writer = new Utf8JsonWriter(stream, Readable);
        write(writer);
        await writer.FlushAsync(ct);
    }

    private static string Summarize(JsonElement report) =>
        $"Read {report.GetProperty("pages").GetInt32()} pages: {report.GetProperty("blocks").GetInt32()} blocks, " +
        $"{report.GetProperty("tables").GetInt32()} tables, " +
        $"{report.GetProperty("symbols").EnumerateObject().Sum(s => s.Value.GetInt32())} symbols. " +
        $"{report.GetProperty("looks").GetArrayLength()} places need a look.";
}