using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Downtime;
using DndMcpAICsharpFun.Features.Lore;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Rules;
using DndMcpAICsharpFun.Features.VectorStore;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using NSubstitute;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval;

/// <summary>
/// Startup guard (Task 6): warns, non-fatally, when a scoped retrieval key (RuleSources,
/// DowntimeSources, SettingCatalog) has zero blocks in dnd_blocks — the check that would have
/// caught the DMG-never-ingested gap in the live corpus.
/// </summary>
public sealed class ScopeHealthCheckTests
{
    // ── Catalog-drift guard (unknown source_key) ────────────────────────────

    [Fact]
    public async Task StartAsync_warns_for_unknown_source_key_drift_end_to_end()
    {
        var counts = BookCatalog.Keys.ToDictionary(k => k, _ => 10L, StringComparer.Ordinal);
        var vectorStore = Substitute.For<IVectorStoreService>();
        vectorStore.GetSourceKeyCountsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyDictionary<string, long>>(counts));
        vectorStore.GetUnknownSourceKeyBooksAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyDictionary<string, long>>(
                new Dictionary<string, long> { ["Homebrew Grimoire"] = 3 }));

        var services = new ServiceCollection();
        services.AddSingleton(vectorStore);
        await using var provider = services.BuildServiceProvider();
        var scopeFactory = provider.GetRequiredService<IServiceScopeFactory>();

        var capturingLogger = new FakeLogger<ScopeHealthCheck>();
        var check = new ScopeHealthCheck(scopeFactory, capturingLogger);

        await check.StartAsync(CancellationToken.None);

        capturingLogger.Collector.GetSnapshot().Should().ContainSingle(
            l => l.Level == LogLevel.Warning && l.Message.Contains('3'),
            "the unknown-source_key drift count must be logged even when every known key has blocks");
    }

    [Fact]
    public async Task StartAsync_is_silent_on_drift_when_every_block_matches_a_known_key()
    {
        var counts = BookCatalog.Keys.ToDictionary(k => k, _ => 10L, StringComparer.Ordinal);
        var vectorStore = Substitute.For<IVectorStoreService>();
        vectorStore.GetSourceKeyCountsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyDictionary<string, long>>(counts));
        vectorStore.GetUnknownSourceKeyBooksAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyDictionary<string, long>>(new Dictionary<string, long>()));

        var services = new ServiceCollection();
        services.AddSingleton(vectorStore);
        await using var provider = services.BuildServiceProvider();
        var scopeFactory = provider.GetRequiredService<IServiceScopeFactory>();

        var capturingLogger = new FakeLogger<ScopeHealthCheck>();
        var check = new ScopeHealthCheck(scopeFactory, capturingLogger);

        await check.StartAsync(CancellationToken.None);

        capturingLogger.Collector.GetSnapshot().Should().BeEmpty();
    }

    [Fact]
    public async Task StartAsync_does_not_throw_when_the_vector_store_call_fails()
    {
        var vectorStore = Substitute.For<IVectorStoreService>();
        vectorStore.GetSourceKeyCountsAsync(Arg.Any<CancellationToken>())
            .Returns<Task<IReadOnlyDictionary<string, long>>>(_ => throw new InvalidOperationException("Qdrant unreachable"));

        var services = new ServiceCollection();
        services.AddSingleton(vectorStore);
        await using var provider = services.BuildServiceProvider();
        var scopeFactory = provider.GetRequiredService<IServiceScopeFactory>();

        var capturingLogger = new FakeLogger<ScopeHealthCheck>();
        var check = new ScopeHealthCheck(scopeFactory, capturingLogger);

        await FluentActions.Awaiting(() => check.StartAsync(CancellationToken.None))
            .Should().NotThrowAsync();
        capturingLogger.Collector.GetSnapshot().Should().Contain(l => l.Level == LogLevel.Warning);
    }

    [Fact]
    public async Task StartAsync_warns_for_a_zero_count_scope_key_end_to_end()
    {
        var counts = BookCatalog.Keys.ToDictionary(k => k, k => k == "DMG" ? 0L : 10L, StringComparer.Ordinal);
        var vectorStore = Substitute.For<IVectorStoreService>();
        vectorStore.GetSourceKeyCountsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyDictionary<string, long>>(counts));

        var services = new ServiceCollection();
        services.AddSingleton(vectorStore);
        await using var provider = services.BuildServiceProvider();
        var scopeFactory = provider.GetRequiredService<IServiceScopeFactory>();

        var capturingLogger = new FakeLogger<ScopeHealthCheck>();
        var check = new ScopeHealthCheck(scopeFactory, capturingLogger);

        await check.StartAsync(CancellationToken.None);

        capturingLogger.Collector.GetSnapshot().Should().ContainSingle(
            l => l.Level == LogLevel.Warning && l.Message.Contains("DMG"));
    }

    // ── Consistency guard ────────────────────────────────────────────────────

    [Fact]
    public void Every_scope_key_across_RuleSources_DowntimeSources_and_SettingCatalog_is_a_BookCatalog_key()
    {
        var allScopeKeys = RuleSources.Keys
            .Concat(DowntimeSources.Keys)
            .Concat(SettingCatalog.AllScopeKeys)
            .ToHashSet(StringComparer.Ordinal);

        allScopeKeys.Should().NotBeEmpty();
        allScopeKeys.Should().BeSubsetOf(BookCatalog.Keys,
            "every scope key must resolve to a real book in the catalog, or the guard/scoping logic is silently wrong");
    }
}