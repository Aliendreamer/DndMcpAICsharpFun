using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Library;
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
        app.MapGet("/books/{key}/pdf-pages/{page:int}/image", PdfPage)
            .RequireAuthorization().RequireRateLimiting("bookPages");
        app.MapGet("/books/{key}/pdf", Pdf)
            .RequireAuthorization().RequireRateLimiting("global");
        return app;
    }

    private static async Task<IResult> PageImage(
        string key, int page, HttpContext ctx, IBookFileLocator locator, IBookLibrary library,
        IBookExtractorClient extractor, IOptions<IngestionOptions> options, CancellationToken ct)
    {
        if (page < 1) return Results.NotFound();
        string? path;
        Func<string, Task<byte[]>> picture;
        if (BookCatalog.ResolveKey(key) is { } resolved)
        {
            if (BookCatalog.PdfPage(resolved, page) is not { } pdfPage) return Results.NotFound();
            path = await locator.FindPdfAsync(resolved, ct);
            picture = file => extractor.GetPageImageAsync(file, pdfPage, ct);
        }
        else
        {
            // A Cosmere book is in no catalog: its key is its slug, and the Library knows its page offset.
            if (await library.FindAsync(key, ct) is not { Group: LibraryGroup.Cosmere } book) return Results.NotFound();
            path = await locator.FindCosmerePdfAsync(book.Key, ct);
            picture = file => extractor.GetPageJpegAsync(file, page + (book.PageOffset ?? 0), "page", ct);
        }
        if (path is null) return Results.NotFound();

        var relative = Path.GetRelativePath(options.Value.BooksPath, path);
        var bytes = await FetchAsync(() => picture(relative), ct);
        if (bytes is null) return Results.NotFound();

        ctx.Response.Headers.CacheControl = "private, max-age=86400";
        var mime = bytes.Length > 2 && bytes[0] == 0xFF && bytes[1] == 0xD8 ? "image/jpeg" : "image/png";
        return Results.File(bytes, mime);
    }

    private static async Task<IResult> PdfPage(
        string key, int page, string? size, HttpContext ctx, IBookFileLocator locator, IBookExtractorClient extractor,
        IOptions<IngestionOptions> options, CancellationToken ct)
    {
        size ??= "page";
        if (page < 1 || size is not ("page" or "cover")) return Results.NotFound();
        // The Library reads Cosmere books through this route too; they are in no catalog, so their key is their slug.
        var path = BookCatalog.ResolveKey(key) is { } resolved
            ? await locator.FindPdfAsync(resolved, ct)
            : await locator.FindCosmerePdfAsync(key, ct);
        if (path is null) return Results.NotFound();

        var relative = Path.GetRelativePath(options.Value.BooksPath, path);
        var bytes = await FetchAsync(() => extractor.GetPageJpegAsync(relative, page, size, ct), ct);
        if (bytes is null) return Results.NotFound();

        ctx.Response.Headers.CacheControl = "private, max-age=86400";
        return Results.File(bytes, "image/jpeg");
    }

    // Any extractor failure (down, timed out, bad page) is a plain 404 to the caller, never the extractor's own error.
    private static async Task<byte[]?> FetchAsync(Func<Task<byte[]>> fetch, CancellationToken ct)
    {
        try
        {
            return await fetch();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or TimeoutRejectedException && !ct.IsCancellationRequested)
        {
            return null;
        }
    }

    private static async Task<IResult> Pdf(string key, IBookFileLocator locator, CancellationToken ct)
    {
        var resolved = BookCatalog.ResolveKey(key);
        if (resolved is null) return Results.NotFound();
        var path = await locator.FindPdfAsync(resolved, ct);
        return path is null ? Results.NotFound() : Results.File(path, "application/pdf", enableRangeProcessing: true);
    }
}