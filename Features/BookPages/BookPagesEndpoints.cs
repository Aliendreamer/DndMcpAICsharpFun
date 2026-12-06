using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.Extensions.Options;
using Polly.Timeout;

namespace DndMcpAICsharpFun.Features.BookPages;

/// <summary>Signed-in routes behind the chat's source-page links: a printed page image and the whole PDF.</summary>
internal static class BookPagesEndpoints
{
    internal static WebApplication MapBookPagesEndpoints(this WebApplication app)
    {
        app.MapGet("/books/{key}/pages/{page:int}/image", PageImage)
            .RequireAuthorization().RequireRateLimiting("global");
        app.MapGet("/books/{key}/pdf", Pdf)
            .RequireAuthorization().RequireRateLimiting("global");
        return app;
    }

    private static async Task<IResult> PageImage(
        string key, int page, HttpContext ctx, IBookFileLocator locator, IBookExtractorClient extractor,
        IOptions<IngestionOptions> options, CancellationToken ct)
    {
        if (page < 1) return Results.NotFound();
        var resolved = BookCatalog.ResolveKey(key);
        if (resolved is null || BookCatalog.PdfPage(resolved, page) is not { } pdfPage) return Results.NotFound();
        var path = await locator.FindPdfAsync(resolved, ct);
        if (path is null) return Results.NotFound();

        byte[] bytes;
        try
        {
            var relative = Path.GetRelativePath(options.Value.BooksPath, path);
            bytes = await extractor.GetPageImageAsync(relative, pdfPage, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or TimeoutRejectedException && !ct.IsCancellationRequested)
        {
            return Results.NotFound();
        }

        ctx.Response.Headers.CacheControl = "private, max-age=86400";
        var mime = bytes.Length > 2 && bytes[0] == 0xFF && bytes[1] == 0xD8 ? "image/jpeg" : "image/png";
        return Results.File(bytes, mime);
    }

    private static async Task<IResult> Pdf(string key, IBookFileLocator locator, CancellationToken ct)
    {
        var resolved = BookCatalog.ResolveKey(key);
        if (resolved is null) return Results.NotFound();
        var path = await locator.FindPdfAsync(resolved, ct);
        return path is null ? Results.NotFound() : Results.File(path, "application/pdf", enableRangeProcessing: true);
    }
}
