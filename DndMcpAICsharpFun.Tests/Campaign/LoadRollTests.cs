using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>With the 2014 variant on, a heavily encumbered hero rolls Strength, Dexterity and Constitution with
/// disadvantage, and the result says why.</summary>
[Collection("postgres")]
public sealed class LoadRollTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Player = CampaignAccessWorld.PlayerId;
    private const string Named = "disadvantage: Heavily encumbered";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private sealed class NoWeights : IItemWeightSource
    {
        public Task<WeightBook> GetAsync(CancellationToken ct) => Task.FromResult(new WeightBook([]));
    }

    // Strength 10: heavily encumbered above 100 pounds. The line has its own weight, so no book is needed.
    private async Task<(FightHarness Fight, long Campaign, long Hero)> WorldAsync(bool variant)
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(c => c.Id == campaign).ExecuteUpdateAsync(
                s => s.SetProperty(c => c.Edition, DndVersion.Edition2014).SetProperty(c => c.UsesEncumbrance, variant), Ct);
        var sheet = PlainSheet();
        sheet.Equipment.Add(new EquipmentLine("Anvil", Weight: 110));
        var hero = await HeroAsync(pg, campaign, Player, "Mira", sheet);
        var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(15, 4), weights: new NoWeights());
        return (fight, campaign, hero);
    }

    private static RollRequest Request(long hero, RollPurposeKind kind, string? name, RollMode mode = RollMode.Normal) =>
        new(new Dictionary<int, int> { [20] = 1 }, mode, new RollPurpose(kind, name), hero);

    [Theory]
    [InlineData(true, "Dexterity", RollMode.Normal, "Disadvantage", true)]
    [InlineData(true, "Wisdom", RollMode.Normal, "Normal", false)]
    [InlineData(true, "Strength", RollMode.Advantage, "Normal", true)]
    [InlineData(true, "Constitution", RollMode.Disadvantage, "Disadvantage", true)]
    [InlineData(false, "Dexterity", RollMode.Normal, "Normal", false)]
    public async Task A_save_at_the_table_counts_the_load_and_names_it(
        bool variant, string ability, RollMode picked, string mode, bool named)
    {
        var (fight, campaign, hero) = await WorldAsync(variant);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);

        var outcome = await fight.Rolls.RollAsync(campaign, Player, Request(hero, RollPurposeKind.Save, ability, picked));

        outcome.Refusal.Should().Be(RollRefusal.None);
        var entry = (await fight.Rolls.GetAsync(campaign, Player))!.History.Single();
        using var scope = new AssertionScope();
        DiceBoxRules.PayloadOf(entry)!.Mode.Should().Be(mode);
        if (named)
        {
            DiceBoxRules.Summary(entry).Should().EndWith(Named);
            CampaignLogTexts.Read(entry)!.Line.Should().EndWith(Named);
        }
        else DiceBoxRules.Summary(entry).Should().NotContain(Named);
    }

    [Fact]
    public async Task Simulate_counts_the_load_as_the_table_does_and_a_reroll_keeps_it()
    {
        var (fight, _, hero) = await WorldAsync(variant: true);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);
        var request = Request(hero, RollPurposeKind.Initiative, null);

        var preview = (await fight.Rolls.PreviewAsync(Player, request, DndVersion.Edition2014, null))!;
        var first = (await fight.Rolls.RollUnsavedAsync(Player, request, DndVersion.Edition2014)).Entry!;
        var again = (await fight.Rolls.RollUnsavedAsync(Player, request, DndVersion.Edition2014, first)).Entry!;

        using var scope = new AssertionScope();
        preview.Mode.Should().Be(RollMode.Disadvantage);
        DiceBoxRules.Summary(first).Should().EndWith(Named);
        DiceBoxRules.PayloadOf(again)!.Mode.Should().Be("Disadvantage");
        DiceBoxRules.Summary(again).Should().EndWith(Named);
    }
}