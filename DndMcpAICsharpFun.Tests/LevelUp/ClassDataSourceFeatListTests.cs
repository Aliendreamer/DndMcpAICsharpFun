using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Xunit;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>Feat lists come from a structured listing of every feat of the edition, never a capped ranked sample.</summary>
public sealed class ClassDataSourceFeatListTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>A store of many feats. The ranked search answers only 25 hits (as a capped semantic search would); only the
    /// full structured listing sees everything.</summary>
    private sealed class FeatStore : IEntityRetrievalService
    {
        public List<EntityEnvelope> Feats { get; } = [];
        public int FullListCalls;
        public TimeSpan Delay { get; set; }

        public void Add(string name, string edition, string? category, string extra = "")
        {
            var cat = category is null ? "" : $"\"category\":\"{category}\"";
            var json = "{" + string.Join(",", new[] { cat, extra }.Where(s => s.Length > 0)) + "}";
            using var doc = JsonDocument.Parse(json);
            Feats.Add(new EntityEnvelope(
                $"x.feat.{name.ToLowerInvariant().Replace(' ', '-')}", EntityType.Feat, name, "PHB", edition, 1,
                new FirstAppearance("PHB", edition, 1), [], [], "", doc.RootElement.Clone()));
        }

        public async Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
        {
            Interlocked.Increment(ref FullListCalls);
            if (Delay > TimeSpan.Zero) await Task.Delay(Delay, ct);
            return [.. Feats.Where(f => f.Type == query.Type && f.Edition == query.Edition)];
        }

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);

        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([.. Feats.Take(25).Select(f =>
                new EntitySearchResult(f.Id, f.Type, f.Name, f.SourceBook, f.Edition, 1, [], "s", 1f))]);

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntityDiagnosticResult>>([]);
    }

    private static FeatStore Store()
    {
        var store = new FeatStore();
        for (var i = 0; i < 120; i++) store.Add($"General {i:000}", "Edition2024", "G");
        store.Add("Elemental Adept", "Edition2024", "G", "\"repeatable\":true,\"prerequisite\":[{\"spellcasting\":true}]");
        foreach (var o in new[] { "Alert", "Crafter", "Healer", "Lucky", "Magic Initiate", "Musician", "Savage Attacker", "Skilled", "Tavern Brawler", "Tough" })
            store.Add(o, "Edition2024", "O");
        for (var i = 0; i < 12; i++) store.Add($"Boon of {i:00}", "Edition2024", "EB");
        for (var i = 0; i < 10; i++) store.Add($"Style {i}", "Edition2024", "FS");
        for (var i = 0; i < 90; i++) store.Add($"Old {i:000}", "Edition2014", null);
        return store;
    }

    private static ClassDataSource Source(FeatStore store, IFusionCache? cache = null) =>
        new(store, null!, cache ?? new FusionCache(new FusionCacheOptions()));

    [Fact]
    public async Task OriginFeats_AreAllTenOfThePhb24_NotACappedSample()
    {
        var options = await Source(Store()).OptionsAsync(ChoiceListKind.FeatCategory, "O", 0, DndVersion.Edition2024, Ct);

        options.Select(o => o.Name).Should().Equal(
            "Alert", "Crafter", "Healer", "Lucky", "Magic Initiate", "Musician", "Savage Attacker", "Skilled", "Tavern Brawler", "Tough");
    }

    [Fact]
    public async Task AsiFeats_2024_AreGeneralAndOriginFeats_WithPrerequisiteAndRepeatable()
    {
        var store = Store();
        store.Add("Ability Score Improvement", "Edition2024", "G");
        var options = await Source(store).OptionsAsync(ChoiceListKind.Feat, "Fighter", 0, DndVersion.Edition2024, Ct);

        options.Should().HaveCount(131); // 120 general + Elemental Adept + 10 origin; no boon, fighting style or the ASI feat itself
        options.Should().Contain(o => o.Name == "Alert");
        options.Should().NotContain(o => o.Name.StartsWith("Boon") || o.Name.StartsWith("Style") || o.Name == "Ability Score Improvement");
        var adept = options.Single(o => o.Name == "Elemental Adept");
        adept.Repeatable.Should().BeTrue();
        adept.Prerequisite.Should().Be("The ability to cast at least one spell");
    }

    [Fact]
    public async Task AsiFeats_2014_AreEveryFeatOfTheEdition()
    {
        var options = await Source(Store()).OptionsAsync(ChoiceListKind.Feat, "Fighter", 0, DndVersion.Edition2014, Ct);

        options.Should().HaveCount(90);
    }

    [Fact]
    public async Task EpicBoons_AreAllTwelve()
    {
        var options = await Source(Store()).OptionsAsync(ChoiceListKind.EpicBoon, "Fighter", 0, DndVersion.Edition2024, Ct);

        options.Should().HaveCount(12);
    }

    [Fact]
    public async Task WarmUpAndRequest_AskingForTheSameKeyAtOnce_ShareOneLoad()
    {
        var store = Store();
        store.Delay = TimeSpan.FromMilliseconds(300);
        var cache = new FusionCache(new FusionCacheOptions()); // the one shared singleton cache
        var warmUp = Source(store, cache); // the hosted warm-up's scope
        var request = Source(store, cache); // a user request's scope

        var both = await Task.WhenAll(
            warmUp.OptionsAsync(ChoiceListKind.FeatCategory, "O", 0, DndVersion.Edition2024, Ct),
            request.OptionsAsync(ChoiceListKind.FeatCategory, "O", 0, DndVersion.Edition2024, Ct));

        both[0].Should().HaveCount(10);
        both[1].Should().HaveCount(10);
        store.FullListCalls.Should().Be(1);
    }
}
