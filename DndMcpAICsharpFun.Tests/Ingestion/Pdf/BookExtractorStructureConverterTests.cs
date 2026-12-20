using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Pdf;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Ingestion.Pdf;

public sealed class BookExtractorStructureConverterTests
{
    private sealed class CapturingProgress : IProgress<BookJobProgress>
    {
        public List<BookJobProgress> Reports { get; } = [];
        public void Report(BookJobProgress value) => Reports.Add(value);
    }

    private static BookExtractorStructureConverter Sut(IBookExtractorClient client) => new(
        client,
        Options.Create(new BookExtractorOptions { PollInterval = TimeSpan.Zero, Timeout = TimeSpan.FromMinutes(1) }),
        Options.Create(new IngestionOptions { BooksPath = "/books" }),
        NullLogger<BookExtractorStructureConverter>.Instance);

    private static IBookExtractorClient Client(ExtractorBlocksResult? result = null, ExtractorJobStatus? status = null)
    {
        var client = Substitute.For<IBookExtractorClient>();
        client.SubmitBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns("job1");
        client.GetStatusAsync("job1", Arg.Any<CancellationToken>())
            .Returns(status ?? new ExtractorJobStatus("done", 1, 1, null));
        client.GetBlocksResultAsync("job1", Arg.Any<CancellationToken>())
            .Returns(result ?? new ExtractorBlocksResult([]));
        return client;
    }

    [Fact]
    public async Task Maps_items_in_order()
    {
        var client = Client(new ExtractorBlocksResult(
        [
            new ExtractorBlockItem("section_header", "Goblins", 3, 1),
            new ExtractorBlockItem("text", "They lurk.", 3, null),
            new ExtractorBlockItem("text", "More.", 4, null),
        ]));

        var doc = await Sut(client).ConvertAsync("/books/x/xge.pdf", TestContext.Current.CancellationToken);

        doc.Markdown.Should().BeEmpty();
        doc.Items.Should().Equal(
            new PdfStructureItem("section_header", "Goblins", 3, 1),
            new PdfStructureItem("text", "They lurk.", 3, null),
            new PdfStructureItem("text", "More.", 4, null));
    }

    [Fact]
    public async Task Sends_path_relative_to_books()
    {
        var client = Client();

        await Sut(client).ConvertAsync("/books/x/xge.pdf", TestContext.Current.CancellationToken);

        await client.Received(1).SubmitBlocksAsync("x/xge.pdf", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Reports_reading_pdf_progress()
    {
        var client = Client(status: new ExtractorJobStatus("done", 12, 300, null));
        var progress = new CapturingProgress();

        await Sut(client).ConvertAsync("/books/xge.pdf", TestContext.Current.CancellationToken, progress);

        progress.Reports.Should().Contain(new BookJobProgress(12, 300, "reading PDF"));
    }

    [Fact]
    public async Task Busy_extractor_gives_busy_message()
    {
        var client = Client();
        client.SubmitBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns<string>(_ => throw new BookExtractorBusyException());

        var act = () => Sut(client).ConvertAsync("/books/xge.pdf", TestContext.Current.CancellationToken);

        (await act.Should().ThrowAsync<InvalidOperationException>())
            .WithMessage("The book extractor is busy; try again when its current job ends.");
    }

    [Fact]
    public async Task Failed_job_surfaces_error()
    {
        var client = Client(status: new ExtractorJobStatus("failed", 0, 10, "boom"));

        var act = () => Sut(client).ConvertAsync("/books/xge.pdf", TestContext.Current.CancellationToken);

        (await act.Should().ThrowAsync<InvalidOperationException>()).WithMessage("*boom*");
        await client.DidNotReceive().GetBlocksResultAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}
