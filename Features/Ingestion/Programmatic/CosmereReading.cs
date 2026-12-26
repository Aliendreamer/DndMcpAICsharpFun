using System.Text.Encodings.Web;
using System.Text.Json;

namespace DndMcpAICsharpFun.Features.Ingestion.Programmatic;

/// <summary>
/// The files of a Cosmere book: its text and the report of the reading. They stand in a folder of their own, because
/// everything that walks the canonical folder expects D&amp;D entries, and nothing of them goes to the search.
/// </summary>
public static class CosmereReading
{
    private const string Folder = "cosmere";
    private const string Report = "report";

    private static readonly JsonWriterOptions Readable = new()
    {
        Indented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string BookPath(string canonicalDirectory, string slug) =>
        Path.Combine(canonicalDirectory, Folder, slug + ".json");

    public static string ReportPath(string canonicalDirectory, string slug) =>
        Path.Combine(canonicalDirectory, Folder, slug + ".report.json");

    /// <summary>The key of the book's lock, apart from a D&amp;D book of the same slug.</summary>
    public static string LockKey(string slug) => Folder + "/" + slug;

    /// <summary>
    /// Writes the extractor's result as the two files, each whole or not at all, and returns the line that says what was
    /// read. A result of another shape is refused before anything is written.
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
        var summary = Summarize(report);

        Directory.CreateDirectory(Path.Combine(canonicalDirectory, Folder));
        var bookPath = BookPath(canonicalDirectory, slug);
        var reportPath = ReportPath(canonicalDirectory, slug);
        try
        {
            await WriteTempAsync(bookPath, writer =>
            {
                writer.WriteStartObject();
                foreach (var property in result.EnumerateObject().Where(p => p.Name != Report))
                    property.WriteTo(writer);
                writer.WriteEndObject();
            }, ct);
            await WriteTempAsync(reportPath, report.WriteTo, ct);
            File.Move(reportPath + ".tmp", reportPath, overwrite: true);
            File.Move(bookPath + ".tmp", bookPath, overwrite: true);
        }
        finally
        {
            File.Delete(bookPath + ".tmp");
            File.Delete(reportPath + ".tmp");
        }

        return (summary, report);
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