using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Downtime;
using DndMcpAICsharpFun.Features.Retrieval;

using NSubstitute;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Downtime;

public sealed class DowntimeServiceTests
{
    private static List<RetrievalResult> Results(params (string text, string book)[] rows) =>
        rows.Select(r => new RetrievalResult(
            r.text,
            new ChunkMetadata(
                SourceBook: r.book,
                Version: DndVersion.Edition2014,
                Category: ContentCategory.Rule,
                EntityName: null,
                Chapter: "Downtime",
                PageNumber: 0,
                ChunkIndex: 0,
                SectionTitle: "Crafting"),
            Score: 0.9f)).ToList();

    [Fact]
    public async Task Scopes_retrieval_to_the_downtime_books_at_higher_topK()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Crafting: ...", "Xanathar's Guide to Everything")));
        var svc = new DowntimeService(rag);

        var result = await svc.PlanAsync("craft plate armor", edition: null, CancellationToken.None);

        result.Passages.Should().ContainSingle();
        result.Passages[0].SourceBook.Should().Be("Xanathar's Guide to Everything");

        await rag.Received().SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.SourceKeys != null
                && q.SourceKeys.Contains("XGE")
                && q.SourceKeys.Contains("DMG")
                && q.TopK == DowntimeSources.TopK),
            Arg.Any<CancellationToken>());
    }
}