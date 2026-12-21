using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Components.ComponentWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The scratchpad's roll: server faces, the caller's own hero, and nothing written or announced.</summary>
[Collection("postgres")]
public sealed class UnsavedRollTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long Player = CampaignAccessWorld.PlayerId;
    private const long Owner = CampaignAccessWorld.OwnerId;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static RollRequest D20(long? heroId = null, RollPurpose? purpose = null) => new(
        new Dictionary<int, int> { [20] = 1 }, RollMode.Normal, purpose ?? new RollPurpose(RollPurposeKind.Free, null), heroId);

    private static RollLogPayload PayloadOf(CampaignLogEntry entry) => JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!;

    [Fact]
    public async Task A_free_roll_uses_the_servers_faces_and_writes_nothing()
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(13));
        using var _ = fight.AsUser(Player);

        var outcome = await fight.Rolls.RollUnsavedAsync(Player, D20(), DndVersion.Edition2014);

        outcome.Refusal.Should().Be(RollRefusal.None);
        PayloadOf(outcome.Entry!).Dice.Should().Equal(13);
        PayloadOf(outcome.Entry!).Total.Should().Be(13);
        (await fight.ExecuteScalarAsync("SELECT count(*) FROM \"CampaignLogEntries\"")).Should().Be(0);
        fight.Announcer.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task A_roll_for_the_callers_own_hero_works_in_any_campaign_and_adds_the_bonus()
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(pg, campaign, Player, "Mira", PlainSheet());
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(10));
        using var _ = fight.AsUser(Player);

        var outcome = await fight.Rolls.RollUnsavedAsync(
            Player, D20(hero, new RollPurpose(RollPurposeKind.Initiative, null)), DndVersion.Edition2014);

        outcome.Refusal.Should().Be(RollRefusal.None);
        var payload = PayloadOf(outcome.Entry!);
        payload.HeroId.Should().Be(hero);
        payload.Roller.Should().Be("Mira");
        payload.BonusUnknown.Should().BeFalse();
        (await fight.ExecuteScalarAsync("SELECT count(*) FROM \"CampaignLogEntries\"")).Should().Be(0);
    }

    [Fact]
    public async Task Someone_elses_hero_is_refused_and_nothing_is_rolled()
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(pg, campaign, Owner, "Boss", PlainSheet());
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(10));
        using var _ = fight.AsUser(Player);

        var outcome = await fight.Rolls.RollUnsavedAsync(Player, D20(hero), DndVersion.Edition2014);

        outcome.Refusal.Should().Be(RollRefusal.NotYourHero);
        outcome.Entry.Should().BeNull();
        (await fight.ExecuteScalarAsync("SELECT count(*) FROM \"CampaignLogEntries\"")).Should().Be(0);
    }

    [Fact]
    public async Task A_bonus_without_a_hero_or_a_dm_purpose_is_invalid()
    {
        var campaign = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using var fight = await FightHarness.StartAsync(pg, campaign, random: new ScriptedRandom(10));
        using var _ = fight.AsUser(Player);

        (await fight.Rolls.RollUnsavedAsync(Player, D20(null, new RollPurpose(RollPurposeKind.Initiative, null)), DndVersion.Edition2014))
            .Refusal.Should().Be(RollRefusal.Invalid);
        (await fight.Rolls.RollUnsavedAsync(Player, D20(null, new RollPurpose(RollPurposeKind.Dm, "x")), DndVersion.Edition2014))
            .Refusal.Should().Be(RollRefusal.Invalid);
    }
}
