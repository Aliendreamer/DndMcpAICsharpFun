using System.Text.Json;
using System.Text.RegularExpressions;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The encounter panel (Scratchpad and Game table): environment, monster cards and Reroll, over a fake monster source.</summary>
[Collection("postgres")]
public sealed class EncounterPanelTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly BunitContext _ctx = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private static MonsterRef Mon(string name, double cr, int xp, int ac, int hp, params string[] environments) =>
        new(name.ToLowerInvariant(), name, cr, xp, 0, hp, null, ac, environments);

    private sealed class RecordingSource : IEncounterMonsterSource
    {
        public List<(DndVersion Edition, string? Theme)> Calls { get; } = [];

        /// <summary>What the source returns; tests swap it to give a later build different monsters.</summary>
        public IReadOnlyList<MonsterRef> Pool { get; set; } = All;

        private static readonly IReadOnlyList<MonsterRef> All =
        [
            Mon("Goblin", 0.25, 50, 15, 7, "forest"),
            Mon("Wolf", 0.25, 50, 13, 11, "forest"),
            Mon("Dire Wolf", 1, 200, 14, 37, "forest"),
            Mon("Scorpion", 0.25, 50, 11, 5, "desert"),
            Mon("Mummy", 3, 700, 11, 58, "desert"),
            Mon("Jackal", 0.125, 25, 12, 3, "desert"),
        ];

        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null)
        {
            lock (Calls) Calls.Add((ed, theme));
            return Task.FromResult(Pool);
        }
    }

    private sealed class MonsterStore : IEntityRetrievalService
    {
        public int Loads;

        /// <summary>Makes the first lookup find nothing, like a failed or timed-out load.</summary>
        public bool FailFirst { get; set; }

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct)
        {
            if (Interlocked.Increment(ref Loads) == 1 && FailFirst)
                return Task.FromResult<EntityFullResult?>(null);
            using var doc = JsonDocument.Parse("""{"size":["S"],"type":"humanoid","ac":[15],"hp":{"average":7,"formula":"2d6"},"cr":"1/4"}""");
            var envelope = new EntityEnvelope(id, EntityType.Monster, "Goblin", "MM", "Edition2024", 1,
                new FirstAppearance("MM", "Edition2024", 1), [], [], "", doc.RootElement.Clone());
            return Task.FromResult<EntityFullResult?>(new EntityFullResult(envelope));
        }

        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<EntityEnvelope>>([]);

        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([]);

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntityDiagnosticResult>>([]);
    }

    private (RecordingSource Source, MonsterStore Store) Setup()
    {
        var source = new RecordingSource();
        var store = new MonsterStore();
        var assessor = new EncounterAssessor();
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new EncounterDesignService(
            assessor, new EncounterGenerator(source, assessor), null!, null!, store));
        _ctx.Services.AddSingleton(new CampaignLogRepository(new TestDb(pg), TimeProvider.System, pg.Gate, null, pg.Session));
        _ctx.Services.AddSingleton(new ChatCardLoader(store, NullLogger<ChatCardLoader>.Instance));
        return (source, store);
    }

    private IRenderedComponent<EncounterPanel> Render(
        long campaign = 0, Func<BuiltEncounter, bool, bool, Task<bool>>? add = null) =>
        _ctx.Render<EncounterPanel>(p =>
        {
            p.Add(c => c.CampaignId, campaign);
            p.Add(c => c.UserId, OwnerId);
            p.Add(c => c.PartyLevels, [5, 5, 5, 5]);
            p.Add(c => c.Edition, DndVersion.Edition2024);
            if (add is not null) p.Add(c => c.AddToFight, add);
        });

    private static void Build(IRenderedComponent<EncounterPanel> cut)
    {
        cut.Find("button.encounter-build").Click();
        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster").Should().NotBeEmpty(), TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void A_page_can_put_actions_under_a_built_encounter()
    {
        Setup();
        DndMcpAICsharpFun.CompanionUI.Live.EncounterPanelState? seen = null;
        var cut = _ctx.Render<EncounterPanel>(p => p
            .Add(c => c.UserId, OwnerId).Add(c => c.PartyLevels, [5, 5, 5, 5]).Add(c => c.Edition, DndVersion.Edition2024)
            .Add(c => c.Actions, (DndMcpAICsharpFun.CompanionUI.Live.EncounterPanelState state) =>
                (Microsoft.AspNetCore.Components.RenderFragment)(b => { seen = state; b.AddMarkupContent(0, "<i class='extra'>x</i>"); })));
        cut.FindAll(".extra").Should().BeEmpty("nothing is built yet");

        Build(cut);

        cut.Find(".encounter-actions .extra");
        seen!.Edition.Should().Be(DndVersion.Edition2024);
        seen.Target.Should().Be(Difficulty.Medium);
        seen.ToDraft("N").Monsters.Sum(m => m.Count).Should().Be(seen.Built.Assessment.Monsters.Count);
    }

    [Fact]
    public async Task A_saved_encounter_loads_back_as_the_result()
    {
        Setup();
        var cut = Render();
        var saved = new SavedEncounterView(
            7, "Ambush", DndVersion.Edition2024, [new EncounterMonster("goblin", "Goblin", 3, 0.25, 50, 0, 7, null, 15)],
            Difficulty.Deadly, Difficulty.Hard, 150, 300, "desert", "raiders", [4, 4], DateTime.UtcNow, DateTime.UtcNow, []);

        await cut.InvokeAsync(() => cut.Instance.LoadAsync(saved));

        cut.Find(".encounter-result").TextContent.Should().Contain("Hard").And.Contain("Total XP 150");
        cut.Find(".encounter-monster-line").TextContent.Should().Contain("3× Goblin");
        cut.Find(".encounter-environment-used").TextContent.Should().Contain("Desert");
        cut.Find("select.encounter-environment").GetAttribute("value").Should().Be("desert");
    }

    private static string[] MonsterNames(IRenderedComponent<EncounterPanel> cut) =>
        [.. cut.FindAll(".encounter-monster-line").Select(l => Regex.Replace(l.TextContent.Trim(), @"^\d+× | · CR.*$", ""))];

    [Fact]
    public void A_build_shows_one_card_per_monster_with_count_cr_ac_and_hp()
    {
        Setup();
        var cut = Render();

        Build(cut);

        var lines = cut.FindAll(".encounter-monster-line").Select(l => l.TextContent.Trim()).ToList();
        lines.Should().OnlyHaveUniqueItems();
        lines.Should().OnlyContain(l => Regex.IsMatch(l, @"^\d+× .+ · CR [\d/.]+ · AC \d+ · HP \d+$"));
        lines.Count.Should().Be(MonsterNames(cut).Distinct().Count());
    }

    [Fact]
    public void A_goblin_card_line_shows_count_cr_ac_and_hp()
    {
        var (source, _) = Setup();
        source.Pool = [Mon("Goblin", 0.25, 50, 15, 7, "forest")];
        var cut = Render();

        Build(cut);

        cut.FindAll(".encounter-monster-line").Select(l => l.TextContent.Trim()).Should()
            .ContainSingle().Which.Should().MatchRegex(@"^\d+× Goblin · CR 1/4 · AC 15 · HP 7$");
    }

    [Fact]
    public void The_chosen_environment_reaches_the_builder_and_is_named_in_the_result()
    {
        Setup();
        var cut = Render();

        cut.Find("select.encounter-environment").Change("desert");
        Build(cut);

        cut.Find(".encounter-environment-used").TextContent.Should().Contain("Desert");
        MonsterNames(cut).Should().OnlyContain(n => n == "Scorpion" || n == "Mummy" || n == "Jackal");
    }

    [Fact]
    public void Reroll_builds_again_with_the_same_inputs_and_keeps_the_environment()
    {
        var (source, _) = Setup();
        var cut = Render();
        cut.FindAll("button.encounter-reroll").Should().BeEmpty();

        cut.Find("select.encounter-environment").Change("forest");
        cut.Find("input[type=text]").Input("wild");
        Build(cut);
        source.Calls.Should().HaveCount(1);
        MonsterNames(cut).Should().NotContain("Ogre");

        // Only the second build can produce an Ogre.
        source.Pool = [Mon("Ogre", 2, 450, 11, 59, "forest")];
        cut.Find("button.encounter-reroll").Click();

        cut.WaitForAssertion(() =>
        {
            source.Calls.Should().HaveCount(2);
            cut.Find("button.encounter-reroll").HasAttribute("disabled").Should().BeFalse();
            MonsterNames(cut).Should().Equal("Ogre");
        }, TimeSpan.FromSeconds(10));
        source.Calls.Distinct().Should().ContainSingle().Which.Should().Be((DndVersion.Edition2024, "wild"));
        cut.Find(".encounter-environment-used").TextContent.Should().Contain("Forest");
    }

    [Fact]
    public void Reroll_resets_the_added_state_for_the_new_result()
    {
        var (source, _) = Setup();
        var cut = Render(add: (_, _, _) => Task.FromResult(true));
        Build(cut);

        cut.Find("button.encounter-add-btn").Click();
        cut.WaitForAssertion(() => cut.Find("button.encounter-add-btn").TextContent.Trim().Should().Be("Added"), TimeSpan.FromSeconds(10));

        cut.Find("button.encounter-reroll").Click();

        cut.WaitForAssertion(() =>
        {
            source.Calls.Should().HaveCount(2);
            cut.Find("button.encounter-add-btn").TextContent.Trim().Should().Be("Add to the fight");
        }, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task Reroll_resets_the_saved_state_for_the_new_result()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var (source, _) = Setup();
        var cut = Render(campaign);
        Build(cut);

        cut.FindAll("button").Single(b => b.TextContent.Trim() == "Save to log").Click();
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Saved to the log."), TimeSpan.FromSeconds(10));

        cut.Find("button.encounter-reroll").Click();

        cut.WaitForAssertion(() =>
        {
            source.Calls.Should().HaveCount(2);
            cut.Markup.Should().NotContain("Saved to the log.");
            cut.FindAll("button").Should().Contain(b => b.TextContent.Trim() == "Save to log");
        }, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void Opening_a_card_shows_the_full_stat_block_loaded_once()
    {
        var (_, store) = Setup();
        var cut = Render();
        cut.Find("select.encounter-environment").Change("forest");
        Build(cut);
        store.Loads.Should().Be(0);

        cut.FindAll(".encounter-monster-head").First().Click();
        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster .entry-card-body").Should().ContainSingle(), TimeSpan.FromSeconds(10));
        cut.FindAll(".encounter-monster-head").First().Click();
        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster .entry-card").Should().BeEmpty(), TimeSpan.FromSeconds(10));
        cut.FindAll(".encounter-monster-head").First().Click();
        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster .entry-card-body").Should().ContainSingle(), TimeSpan.FromSeconds(10));

        store.Loads.Should().Be(1);
    }

    [Fact]
    public void A_failed_card_load_is_tried_again_when_the_row_is_reopened()
    {
        var (_, store) = Setup();
        store.FailFirst = true;
        var cut = Render();
        cut.Find("select.encounter-environment").Change("forest");
        Build(cut);

        cut.FindAll(".encounter-monster-head").First().Click();
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("No stat block found"), TimeSpan.FromSeconds(10));
        cut.FindAll(".encounter-monster-head").First().Click(); // close
        cut.FindAll(".encounter-monster-head").First().Click(); // open again: loads again

        cut.WaitForAssertion(() => cut.FindAll(".encounter-monster .entry-card-body").Should().ContainSingle(), TimeSpan.FromSeconds(10));
        store.Loads.Should().Be(2);
    }
}
