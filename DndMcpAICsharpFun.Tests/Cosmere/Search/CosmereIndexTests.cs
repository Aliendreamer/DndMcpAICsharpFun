using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Cosmere.Search;

using static DndMcpAICsharpFun.Tests.Cosmere.Search.CosmereShelf;

namespace DndMcpAICsharpFun.Tests.Cosmere.Search;

public sealed class CosmereIndexTests
{
    private const string Slug = "some-world";

    private readonly FakeCosmereVectors _vectors = new();
    private readonly FakeEmbeddings _embeddings = new();
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    [Fact]
    public async Task Only_what_is_new_or_changed_is_worked_out_and_what_is_gone_is_removed()
    {
        using var shelf = new CosmereShelf("Some World");
        var index = new CosmereIndex(shelf.Catalog(), _vectors, _embeddings);
        await shelf.ReadAsync(Slug, Made("Blob"), Made("Wick"), Made("Line", "term", "", """{"pages":["4"]}"""));

        (await index.FillAsync(Slug, null, _ct)).Should().Be(new CosmereFill(2, 2, 0));
        (await index.FillAsync(Slug, null, _ct)).Should().Be(new CosmereFill(2, 0, 0));

        await shelf.CorrectAsync(Slug, "some-world.rule.blob", "text", "\"Other words.\"");
        _embeddings.Texts.Clear();
        (await index.FillAsync(Slug, null, _ct)).Should().Be(new CosmereFill(2, 1, 0));
        _embeddings.Texts.Should().ContainSingle().Which.Should().Contain("Other words.");

        await shelf.ReadAsync(Slug, Made("Blob"));
        (await index.FillAsync(Slug, null, _ct)).Removed.Should().Be(1);
        _vectors.Points.Keys.Should().Equal("some-world.rule.blob");
    }

    // The fill runs with no user: an adventure must reach the search, or an admin finds it by name only.
    [Fact]
    public async Task An_adventure_is_put_into_the_search_though_no_user_runs_the_fill()
    {
        using var shelf = new CosmereShelf("Some World");
        shelf.SetAdventure("Some World");
        await shelf.ReadAsync(Slug, Made("Blob"));

        using (shelf.Session.EnterSystemMode("test"))
            await new CosmereIndex(shelf.Catalog(), _vectors, _embeddings).FillAsync(Slug, null, _ct);

        _vectors.Points.Keys.Should().Equal("some-world.rule.blob");
    }

    [Fact]
    public async Task A_failure_keeps_the_batches_that_were_saved_and_the_next_fill_does_the_rest()
    {
        using var shelf = new CosmereShelf("Some World");
        var index = new CosmereIndex(shelf.Catalog(), _vectors, _embeddings);
        await shelf.ReadAsync(Slug, [.. Enumerable.Range(1, 40).Select(i => Made($"Blob {i}"))]);
        _embeddings.FailsAfter = 1;

        var fill = () => index.FillAsync(Slug, null, _ct);

        // The message reaches a log and the Books tab: it says nothing of the error, which can quote the text.
        (await fill.Should().ThrowAsync<InvalidOperationException>()).Which.ToString().Should().NotContain("secret words");
        var kept = _vectors.Points.Count;
        kept.Should().BeInRange(1, 39);

        _embeddings.FailsAfter = null;
        (await index.FillAsync(Slug, null, _ct)).Embedded.Should().Be(40 - kept);
        _vectors.Points.Should().HaveCount(40);
    }
}