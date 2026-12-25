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
    private static BookExtractorStructureConverter Sut(IBookExtractorClient client, TimeSpan? timeout = null) => new(
        client,
        Options.Create(new BookExtractorOptions { PollInterval = TimeSpan.Zero, Timeout = timeout ?? TimeSpan.FromMinutes(1) }),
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
    public async Task A_busy_extractor_is_waited_for_and_the_job_says_so()
    {
        var client = Client(new ExtractorBlocksResult([new ExtractorBlockItem("text", "They lurk.", 3, null)]));
        client.SubmitBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(
            _ => throw new BookExtractorBusyException(), _ => throw new BookExtractorBusyException(), _ => "job1");
        var progress = Substitute.For<IProgress<BookJobProgress>>();

        var doc = await Sut(client).ConvertAsync("/books/xge.pdf", TestContext.Current.CancellationToken, progress);

        doc.Items.Should().ContainSingle();
        progress.Received(2).Report(new BookJobProgress(0, 0, "waiting for the book reader"));
    }

    [Fact]
    public async Task An_extractor_busy_past_the_time_limit_or_a_failed_job_is_surfaced()
    {
        // Busy extractor gives busy message
        {
            var client = Client();
            client.SubmitBlocksAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns<string>(_ => throw new BookExtractorBusyException());

            var act = () => Sut(client, TimeSpan.Zero).ConvertAsync("/books/xge.pdf", TestContext.Current.CancellationToken);

            (await act.Should().ThrowAsync<InvalidOperationException>())
                .WithMessage("The book extractor is busy; try again when its current job ends.");
        }

        // Failed job surfaces error
        {
            var client = Client(status: new ExtractorJobStatus("failed", 0, 10, "boom"));

            var act = () => Sut(client).ConvertAsync("/books/xge.pdf", TestContext.Current.CancellationToken);

            (await act.Should().ThrowAsync<InvalidOperationException>()).WithMessage("*boom*");
            await client.DidNotReceive().GetBlocksResultAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        }
    }
}