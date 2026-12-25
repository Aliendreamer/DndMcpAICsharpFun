using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Retrieval;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public sealed class CrossEncoderRerankerScoreTests
{
    // Passages are scored in groups, padded to the longest of each: the padding must not move a score, or search results
    // would depend on what else was found.
    [Fact]
    public async Task A_passage_scores_the_same_in_a_group_as_alone()
    {
        var models = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../models"));
        if (!File.Exists(Path.Combine(models, "model.onnx")) || !File.Exists(Path.Combine(models, "vocab.txt")))
            Assert.Skip("The model is not downloaded on this machine (models/ is git-ignored).");
        var ct = TestContext.Current.CancellationToken;
        using var reranker = new CrossEncoderReranker(
            new RerankerOptions { ModelPath = models }, Substitute.For<IHttpClientFactory>(),
            NullLogger<CrossEncoderReranker>.Instance);
        await reranker.InitializeAsync(ct);
        const string query = "How much damage does an ancient red dragon's fire breath do?";
        string[] passages =
        [
            "Fire.",
            .. Enumerable.Range(1, 9).Select(i => string.Concat(Enumerable.Repeat("The goblin takes the Hide action. ", i * 9))),
            "Fire Breath. The ancient red dragon exhales fire in a 90-foot cone: 91 (26d6) fire damage on a failed save.",
        ];

        var together = await reranker.RerankAsync(query, passages, ct);

        together.Should().HaveCount(passages.Length);
        together.Should().HaveElementAt(passages.Length - 1, together.Max());
        for (var i = 0; i < passages.Length; i++)
            together[i].Should().BeApproximately((await reranker.RerankAsync(query, [passages[i]], ct))[0], 0.001f);
    }
}