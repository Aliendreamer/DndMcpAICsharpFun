using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Microsoft.Extensions.Logging;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class ChatCardLoaderTests
{
    private readonly IEntityRetrievalService _service = Substitute.For<IEntityRetrievalService>();
    private readonly ILogger<ChatCardLoader> _logger = Substitute.For<ILogger<ChatCardLoader>>();

    private ChatCardLoader Loader(TimeSpan? timeout = null) =>
        timeout is { } t ? new ChatCardLoader(_service, _logger) { Timeout = t } : new ChatCardLoader(_service, _logger);

    private static EntityFullResult Result(string id, EntityType type = EntityType.Item, string fields = """{"entries":["x"]}""")
    {
        var e = EntryCardBuilderTests.Envelope(type, id, fields);
        return new EntityFullResult(e with { Id = id });
    }

    private void Returns(params EntityFullResult[] results) =>
        _service.GetByIdsAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(results.ToDictionary(r => r.Envelope.Id, StringComparer.Ordinal) as IReadOnlyDictionary<string, EntityFullResult>);

    private int WarningCount() =>
        _logger.ReceivedCalls().Count(c => c.GetMethodInfo().Name == "Log" && (LogLevel)c.GetArguments()[0]! == LogLevel.Warning);

    [Fact]
    public async Task Returns_a_card_per_found_id_and_skips_an_absent_one()
    {
        Returns(Result("a"), Result("b"));
        var cards = await Loader().LoadAsync(["a", "b", "gone"], TestContext.Current.CancellationToken);
        cards.Keys.Should().BeEquivalentTo(["a", "b"]);
        cards["a"].Id.Should().Be("a");
    }

    [Fact]
    public async Task No_ids_makes_no_call()
    {
        var cards = await Loader().LoadAsync([], TestContext.Current.CancellationToken);
        cards.Should().BeEmpty();
        await _service.DidNotReceiveWithAnyArgs().GetByIdsAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Entry_without_a_card_type_is_left_out()
    {
        Returns(Result("a"), Result("lore", EntityType.Lore));
        var cards = await Loader().LoadAsync(["a", "lore"], TestContext.Current.CancellationToken);
        cards.Keys.Should().BeEquivalentTo(["a"]);
    }

    [Fact]
    public async Task Service_failure_gives_an_empty_result_and_one_warning()
    {
        _service.GetByIdsAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("boom"));
        var cards = await Loader().LoadAsync(["a"], TestContext.Current.CancellationToken);
        cards.Should().BeEmpty();
        WarningCount().Should().Be(1);
    }

    [Fact]
    public async Task Service_that_never_answers_is_given_up_on()
    {
        _service.GetByIdsAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(_ => new TaskCompletionSource<IReadOnlyDictionary<string, EntityFullResult>>().Task);
        var cards = await Loader(TimeSpan.FromMilliseconds(150)).LoadAsync(["a"], TestContext.Current.CancellationToken);
        cards.Should().BeEmpty();
        WarningCount().Should().Be(1);
    }

    [Fact]
    public async Task One_entry_whose_build_throws_leaves_the_others()
    {
        var bad = Result("bad");
        // An element of a disposed document throws when read.
        var doc = System.Text.Json.JsonDocument.Parse("{}");
        var element = doc.RootElement;
        doc.Dispose();
        bad = bad with { Envelope = bad.Envelope with { Fields = element } };
        Returns(Result("a"), bad, Result("c"));
        var cards = await Loader().LoadAsync(["a", "bad", "c"], TestContext.Current.CancellationToken);
        cards.Keys.Should().Contain(["a", "c"]);
    }

    [Fact]
    public async Task Cancelling_throws()
    {
        _service.GetByIdsAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(_ => new TaskCompletionSource<IReadOnlyDictionary<string, EntityFullResult>>().Task);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var load = Loader(TimeSpan.FromSeconds(30)).LoadAsync(["a"], cts.Token);
        await cts.CancelAsync();
        await load.Invoking(t => t).Should().ThrowAsync<OperationCanceledException>();
    }
}