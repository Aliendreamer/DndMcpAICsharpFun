using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>A roll for a hero counts the hero's exhaustion, read by the server when it rolls, and names it.</summary>
[Collection("postgres")]
public sealed class ExhaustionRollTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Player = CampaignAccessWorld.PlayerId;
    private const long Owner = CampaignAccessWorld.OwnerId;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<(FightHarness Fight, long Campaign, long Hero)> WorldAsync(DndVersion edition, int exhaustion, params int[] faces)
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(c => c.Id == campaign).ExecuteUpdateAsync(s => s.SetProperty(c => c.Edition, edition), Ct);
        var hero = await HeroAsync(pg, campaign, Player, "Mira", PlainSheet());
        await ExhaustAsync(hero, exhaustion);
        var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(faces));
        return (fight, campaign, hero);
    }

    private async Task ExhaustAsync(long hero, int level)
    {
        await using var db = pg.NewContext();
        (await db.HeroStates.Where(s => s.HeroId == hero).ExecuteUpdateAsync(s => s.SetProperty(x => x.Exhaustion, level), Ct))
            .Should().Be(1);
    }

    private static RollRequest Request(long? hero, RollPurposeKind kind, RollMode mode = RollMode.Normal, int d20 = 1, int d6 = 0) =>
        new(new Dictionary<int, int> { [20] = d20, [6] = d6 }, mode,
            new RollPurpose(kind, kind switch
            {
                RollPurposeKind.Skill => "Stealth",
                RollPurposeKind.Save or RollPurposeKind.Ability => "Wisdom",
                RollPurposeKind.WeaponAttack or RollPurposeKind.WeaponDamage => "Longsword",
                _ => null,
            }), hero);

    private static RollLogPayload PayloadOf(CampaignLogEntry entry) => JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!;

    private static async Task<CampaignLogEntry> RollAsync(FightHarness fight, long campaign, RollRequest request)
    {
        var outcome = await fight.Rolls.RollAsync(campaign, Player, request);
        outcome.Refusal.Should().Be(RollRefusal.None);
        var rolls = (await fight.Rolls.GetAsync(campaign, Player))!;
        return rolls.History.Single(e => e.Id == outcome.EntryId);
    }

    [Theory]
    [InlineData(RollPurposeKind.Skill, true)]
    [InlineData(RollPurposeKind.Ability, true)]
    [InlineData(RollPurposeKind.Initiative, true)]
    [InlineData(RollPurposeKind.Save, true)]
    [InlineData(RollPurposeKind.SpellAttack, true)]
    [InlineData(RollPurposeKind.WeaponAttack, true)]
    [InlineData(RollPurposeKind.WeaponDamage, false)]
    [InlineData(RollPurposeKind.Free, false)]
    public async Task In_2024_every_d20_test_loses_two_a_level_and_damage_and_free_rolls_do_not(RollPurposeKind kind, bool affected)
    {
        var (fight, campaign, hero) = await WorldAsync(DndVersion.Edition2024, 2, 12);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);

        var entry = await RollAsync(fight, campaign, Request(hero, kind));

        var payload = PayloadOf(entry);
        var own = payload.Bonus ?? 0;
        payload.Total.Should().Be(12 + own - (affected ? 4 : 0));
        payload.Exhaustion.Should().Be(affected ? 2 : null);
        if (affected)
        {
            DiceBoxRules.Summary(entry).Should().Contain($"= {payload.Total}, Exhaustion 2: -4").And.NotContain("- 4");
            CampaignLogTexts.Read(entry)!.Line.Should().EndWith($"= {payload.Total}, Exhaustion 2: -4");
        }
        else
        {
            DiceBoxRules.Summary(entry).Should().NotContain("Exhaustion");
            CampaignLogTexts.Read(entry)!.Line.Should().NotContain("Exhaustion");
        }
    }

    [Theory]
    [InlineData(RollPurposeKind.Skill, 1, true)]
    [InlineData(RollPurposeKind.Ability, 1, true)]
    [InlineData(RollPurposeKind.Initiative, 1, true)]
    [InlineData(RollPurposeKind.Save, 2, false)]
    [InlineData(RollPurposeKind.SpellAttack, 2, false)]
    [InlineData(RollPurposeKind.WeaponAttack, 2, false)]
    [InlineData(RollPurposeKind.Save, 3, true)]
    [InlineData(RollPurposeKind.SpellAttack, 3, true)]
    [InlineData(RollPurposeKind.WeaponAttack, 3, true)]
    [InlineData(RollPurposeKind.WeaponDamage, 5, false)]
    [InlineData(RollPurposeKind.Free, 5, false)]
    public async Task In_2014_checks_have_disadvantage_from_level_1_and_attacks_and_saves_from_level_3(
        RollPurposeKind kind, int level, bool affected)
    {
        var (fight, campaign, hero) = await WorldAsync(DndVersion.Edition2014, level, 15, 4);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);

        var entry = await RollAsync(fight, campaign, Request(hero, kind));

        var payload = PayloadOf(entry);
        payload.Mode.Should().Be(affected ? "Disadvantage" : "Normal");
        payload.Dice.Should().HaveCount(affected ? 2 : 1);
        payload.Total.Should().Be((affected ? 4 : 15) + (payload.Bonus ?? 0));
        if (affected) DiceBoxRules.Summary(entry).Should().Contain($"= {payload.Total}, Exhaustion {level}: disadvantage");
        else DiceBoxRules.Summary(entry).Should().NotContain("Exhaustion");
    }

    [Fact]
    public async Task Advantage_and_the_exhaustion_cancel_out_and_the_result_says_why()
    {
        var (fight, campaign, hero) = await WorldAsync(DndVersion.Edition2014, 3, 15, 4);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);

        var entry = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.WeaponAttack, RollMode.Advantage));

        PayloadOf(entry).Mode.Should().Be("Normal");
        PayloadOf(entry).Dice.Should().Equal(15);
        DiceBoxRules.Summary(entry).Should().Contain("Exhaustion 3: cancels advantage");
        CampaignLogTexts.Read(entry)!.Line.Should().EndWith("Exhaustion 3: cancels advantage");
    }

    [Fact]
    public async Task A_chosen_disadvantage_stays()
    {
        var (fight, campaign, hero) = await WorldAsync(DndVersion.Edition2014, 1, 15, 4);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);

        var entry = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.Skill, RollMode.Disadvantage));

        PayloadOf(entry).Mode.Should().Be("Disadvantage");
        DiceBoxRules.Summary(entry).Should().EndWith("Exhaustion 1: disadvantage");
    }

    [Theory]
    [InlineData(DndVersion.Edition2014, 2, 0)]
    [InlineData(DndVersion.Edition2024, 2, 0)]
    [InlineData(DndVersion.Edition2014, 0, 1)]
    [InlineData(DndVersion.Edition2024, 0, 1)]
    public async Task A_pool_without_exactly_one_d20_is_left_alone(DndVersion edition, int d20, int d6)
    {
        var (fight, campaign, hero) = await WorldAsync(edition, 5, 6, 6);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);

        var entry = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.Skill, d20: d20, d6: d6));

        var payload = PayloadOf(entry);
        payload.Exhaustion.Should().BeNull();
        payload.Mode.Should().Be("Normal");
        payload.Total.Should().Be(6 * (d20 + d6) + (payload.Bonus ?? 0));
        DiceBoxRules.Summary(entry).Should().NotContain("Exhaustion");
    }

    [Fact]
    public async Task An_unknown_bonus_stays_unknown_and_the_penalty_is_still_applied_and_named()
    {
        var (fight, campaign, hero) = await WorldAsync(DndVersion.Edition2024, 1, 12);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);

        // No weapon data: the attack's bonus cannot be worked out.
        var entry = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.WeaponAttack));

        PayloadOf(entry).BonusUnknown.Should().BeTrue();
        DiceBoxRules.Summary(entry).Should().Be("d20 12 = 10, Exhaustion 1: -2, bonus unknown");
        CampaignLogTexts.Read(entry)!.Line.Should().EndWith("d20 → [12] = 10, Exhaustion 1: -2");
    }

    [Fact]
    public async Task A_reroll_keeps_the_exhaustion_of_the_first_roll()
    {
        var (fight, campaign, hero) = await WorldAsync(DndVersion.Edition2024, 2, 12, 9);
        await using var _f = fight;
        CampaignLogEntry first;
        using (fight.AsUser(Player))
            first = await RollAsync(fight, campaign, Request(hero, RollPurposeKind.Initiative));
        await ExhaustAsync(hero, 5);
        using (fight.AsUser(Owner))
            (await fight.Rolls.AllowRerollAsync(campaign, Owner, first.Id)).Should().Be(RollRefusal.None);
        using var _ = fight.AsUser(Player);

        (await fight.Rolls.RerollAsync(campaign, Player, first.Id)).Refusal.Should().Be(RollRefusal.None);

        var again = (await fight.Rolls.GetAsync(campaign, Player))!.History.Single();
        PayloadOf(again).Total.Should().Be(9 - 4);
        DiceBoxRules.HistoryLine(again).Should().Be("Mira · Initiative · d20 9 = 5, Exhaustion 2: -4, rerolled");
    }

    [Fact]
    public async Task A_scratchpad_roll_counts_exhaustion_by_the_picked_edition_and_saves_nothing()
    {
        var (fight, _, hero) = await WorldAsync(DndVersion.Edition2014, 2, 12);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);

        var outcome = await fight.Rolls.RollUnsavedAsync(Player, Request(hero, RollPurposeKind.Initiative), DndVersion.Edition2024);

        DiceBoxRules.Summary(outcome.Entry!).Should().Be("d20 12 = 8, Exhaustion 2: -4");
        (await fight.ExecuteScalarAsync("SELECT count(*) FROM \"CampaignLogEntries\"")).Should().Be(0);
    }

    [Theory]
    [InlineData(DndVersion.Edition2024, 2, 0, "Exhaustion 2: -4")]
    [InlineData(DndVersion.Edition2014, 1, 3, "Exhaustion 1: disadvantage")]
    [InlineData(DndVersion.Edition2024, 0, 4, null)]
    public async Task A_scratchpad_reroll_keeps_what_the_first_roll_had(DndVersion edition, int before, int after, string? kept)
    {
        var (fight, _, hero) = await WorldAsync(edition, before, 12, 12, 12, 12);
        await using var _f = fight;
        using var _ = fight.AsUser(Player);
        var request = Request(hero, RollPurposeKind.Initiative);
        var first = (await fight.Rolls.RollUnsavedAsync(Player, request, edition)).Entry!;
        await ExhaustAsync(hero, after);

        var again = (await fight.Rolls.RollUnsavedAsync(Player, request, edition, first)).Entry!;

        PayloadOf(again).Rerolled.Should().BeTrue();
        PayloadOf(again).Exhaustion.Should().Be(PayloadOf(first).Exhaustion);
        PayloadOf(again).Mode.Should().Be(PayloadOf(first).Mode);
        PayloadOf(again).Total.Should().Be(PayloadOf(first).Total);
        if (kept is null) DiceBoxRules.Summary(again).Should().NotContain("Exhaustion");
        else DiceBoxRules.Summary(again).Should().EndWith(kept);
    }
}
