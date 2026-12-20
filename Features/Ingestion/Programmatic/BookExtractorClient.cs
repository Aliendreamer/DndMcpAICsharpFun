using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Ingestion.Programmatic;

public sealed record ExtractorJobStatus(string Status, int PagesDone, int PagesTotal, string? Error);

public sealed record ExtractedEntity(
    string Id,
    EntityType Type,
    string Name,
    int? Page,
    string CanonicalText,
    JsonElement Fields,
    IReadOnlyList<EntityCheck> Checks = null!,
    EntityProvenance Provenance = null!,
    IReadOnlyList<EntityNote>? Notes = null)
{
    // The extractor may omit these; normalise so downstream code (OverrideMerger) never sees null.
    public IReadOnlyList<EntityCheck> Checks { get; init; } = Checks ?? [];
    public EntityProvenance Provenance { get; init; } = Provenance ?? new EntityProvenance([]);
}

/// <summary>Progress of the extractor's page pre-render job (one at a time; it keeps the last run's numbers).</summary>
public sealed record RenderPagesStatus(
    bool Running,
    int BooksDone,
    int BooksTotal,
    string? CurrentBook,
    int Rendered,
    int Skipped,
    int Failed,
    IReadOnlyDictionary<string, string> Errors,
    double? StartedAt,
    double? FinishedAt);

public sealed record ExtractorBlockItem(string Type, string Text, int Page, int? Level);

public sealed record ExtractorBlocksResult(IReadOnlyList<ExtractorBlockItem> Items);

/// <summary>The extractor answered 409: another job is already running.</summary>
public sealed class BookExtractorBusyException()
    : InvalidOperationException("The book extractor is busy; try again when its current job ends.");

public sealed record ExtractorResult(IReadOnlyList<ExtractedEntity> Entities, JsonElement Report);

public interface IBookExtractorClient
{
    Task<string> SubmitAsync(string pdfPath, string bookSlug, CancellationToken ct);
    Task<ExtractorJobStatus> GetStatusAsync(string jobId, CancellationToken ct);
    Task<ExtractorResult> GetResultAsync(string jobId, CancellationToken ct);

    /// <summary>Starts a prose-blocks job for the PDF (path relative to the books dir); a 409 throws <see cref="BookExtractorBusyException"/>.</summary>
    Task<string> SubmitBlocksAsync(string pdfPath, CancellationToken ct);

    Task<ExtractorBlocksResult> GetBlocksResultAsync(string jobId, CancellationToken ct);
    Task<byte[]> GetPageImageAsync(string pdfPath, int page, CancellationToken ct);

    /// <summary>A PDF page (1-based, by position) as a JPEG; <paramref name="size"/> is <c>page</c> or <c>cover</c>.</summary>
    Task<byte[]> GetPageJpegAsync(string pdfPath, int page, string size, CancellationToken ct);

    Task<int> GetPageCountAsync(string pdfPath, CancellationToken ct);

    /// <summary>Starts the render-every-page job for the given PDFs (relative to the books dir); returns the running job's status if one is already running.</summary>
    Task<RenderPagesStatus> StartRenderPagesAsync(IReadOnlyList<string> pdfPaths, CancellationToken ct);

    Task<RenderPagesStatus> GetRenderPagesStatusAsync(CancellationToken ct);
}

/// <summary>HTTP client for the Python book-extractor service (<c>Tools/BookExtractor</c>).</summary>
public sealed class BookExtractorClient(HttpClient http) : IBookExtractorClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private sealed record SubmitResponse(string JobId);

    public async Task<string> SubmitAsync(string pdfPath, string bookSlug, CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync("/jobs", new { pdfPath, bookSlug }, Json, ct);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<SubmitResponse>(Json, ct);
        return body?.JobId ?? throw new InvalidOperationException("Extractor returned no jobId.");
    }

    public async Task<string> SubmitBlocksAsync(string pdfPath, CancellationToken ct)
    {
        var bookSlug = Path.GetFileNameWithoutExtension(pdfPath);
        using var response = await http.PostAsJsonAsync("/jobs", new { pdfPath, bookSlug, kind = "blocks" }, Json, ct);
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            throw new BookExtractorBusyException();
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<SubmitResponse>(Json, ct);
        return body?.JobId ?? throw new InvalidOperationException("Extractor returned no jobId.");
    }

    public async Task<ExtractorBlocksResult> GetBlocksResultAsync(string jobId, CancellationToken ct)
    {
        var result = await GetJsonAsync<ExtractorBlocksResult>($"/jobs/{Uri.EscapeDataString(jobId)}/result", ct);
        return result.Items is null ? throw new InvalidOperationException("Extractor returned no blocks result.") : result;
    }

    public async Task<ExtractorJobStatus> GetStatusAsync(string jobId, CancellationToken ct) =>
        await GetJsonAsync<ExtractorJobStatus>($"/jobs/{Uri.EscapeDataString(jobId)}", ct);

    public async Task<ExtractorResult> GetResultAsync(string jobId, CancellationToken ct) =>
        await GetJsonAsync<ExtractorResult>($"/jobs/{Uri.EscapeDataString(jobId)}/result", ct);

    public async Task<byte[]> GetPageImageAsync(string pdfPath, int page, CancellationToken ct)
    {
        using var response = await http.GetAsync(
            $"/page-image?pdfPath={Uri.EscapeDataString(pdfPath)}&page={page}", ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync(ct);
    }

    public async Task<byte[]> GetPageJpegAsync(string pdfPath, int page, string size, CancellationToken ct)
    {
        using var response = await http.GetAsync(
            $"/page-image?pdfPath={Uri.EscapeDataString(pdfPath)}&page={page}&size={Uri.EscapeDataString(size)}", ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync(ct);
    }

    private sealed record PageCountResponse(int Pages);

    public async Task<int> GetPageCountAsync(string pdfPath, CancellationToken ct) =>
        (await GetJsonAsync<PageCountResponse>($"/page-count?pdfPath={Uri.EscapeDataString(pdfPath)}", ct)).Pages;

    public async Task<RenderPagesStatus> StartRenderPagesAsync(IReadOnlyList<string> pdfPaths, CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync("/render-pages", new { pdfPaths }, Json, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<RenderPagesStatus>(Json, ct)
            ?? throw new InvalidOperationException("Extractor returned an empty body for /render-pages.");
    }

    public async Task<RenderPagesStatus> GetRenderPagesStatusAsync(CancellationToken ct) =>
        await GetJsonAsync<RenderPagesStatus>("/render-pages/status", ct);

    private async Task<T> GetJsonAsync<T>(string url, CancellationToken ct)
    {
        using var response = await http.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(Json, ct)
            ?? throw new InvalidOperationException($"Extractor returned an empty body for {url}.");
    }
}