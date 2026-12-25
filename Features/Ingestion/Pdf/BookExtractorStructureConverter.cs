using System.Diagnostics;

using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Ingestion.Pdf;

/// <summary>
/// <see cref="IPdfStructureConverter"/> backed by the Python book extractor's "blocks" job:
/// submits the PDF, polls until done, and maps the prose items 1:1 to <see cref="PdfStructureItem"/>.
/// </summary>
public sealed partial class BookExtractorStructureConverter(
    IBookExtractorClient client,
    IOptions<BookExtractorOptions> extractorOptions,
    IOptions<IngestionOptions> ingestionOptions,
    ILogger<BookExtractorStructureConverter> logger) : IPdfStructureConverter
{
    public async Task<PdfStructureDocument> ConvertAsync(
        string filePath, CancellationToken ct = default, IProgress<BookJobProgress>? progress = null)
    {
        var opts = extractorOptions.Value;
        var relative = Path.GetRelativePath(ingestionOptions.Value.BooksPath, filePath);

        var jobId = await SubmitWhenFreeAsync(relative, opts, progress, ct);

        var sw = Stopwatch.StartNew();
        while (true)
        {
            var status = await client.GetStatusAsync(jobId, ct);
            progress?.Report(new BookJobProgress(status.PagesDone, status.PagesTotal, "reading PDF"));
            if (status.Status == "done") break;
            if (status.Status == "failed")
                throw new InvalidOperationException(
                    $"Extractor job {jobId} failed: {status.Error ?? "unknown error"}");
            if (sw.Elapsed >= opts.Timeout)
                throw new TimeoutException(
                    $"Extractor job {jobId} did not finish within {opts.Timeout} ({status.PagesDone}/{status.PagesTotal} pages).");
            await Task.Delay(opts.PollInterval, ct);
        }

        var result = await client.GetBlocksResultAsync(jobId, ct);
        var items = result.Items
            .Select(i => new PdfStructureItem(i.Type, i.Text, i.Page, i.Level))
            .ToList();
        LogConverted(logger, Path.GetFileName(filePath), items.Count);
        return new PdfStructureDocument("", items);
    }

    // The extractor runs one job at a time: while another one runs this waits its turn, as long as a job may take.
    private async Task<string> SubmitWhenFreeAsync(
        string relative, BookExtractorOptions opts, IProgress<BookJobProgress>? progress, CancellationToken ct)
    {
        var waited = Stopwatch.StartNew();
        while (true)
        {
            try
            {
                return await client.SubmitBlocksAsync(relative, ct);
            }
            catch (BookExtractorBusyException) when (waited.Elapsed < opts.Timeout)
            {
                progress?.Report(new BookJobProgress(0, 0, "waiting for the book reader"));
            }
            await Task.Delay(opts.PollInterval, ct);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Book extractor produced {ItemCount} block items for {FileName}")]
    private static partial void LogConverted(ILogger logger, string fileName, int itemCount);
}