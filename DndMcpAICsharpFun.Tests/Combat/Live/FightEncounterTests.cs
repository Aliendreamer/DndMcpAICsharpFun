using System.Text;

using Akka.Actor;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>A fight and the encounter it was started from.</summary>
[Collection("postgres")]
public sealed class FightEncounterTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<long> CampaignAsync() => SeedCampaignAsync(pg, isPublic: false, archived: false);

    private static async Task<FightEnded> EndAsync(FightHarness fight, bool defeated)
    {
        using var _ = fight.AsUser(OwnerId);
        return await fight.Service.EndAsync(fight.CampaignId, OwnerId, new Dictionary<long, int>(), defeated);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Ending_a_fight_of_an_encounter_stores_what_the_dm_said_and_announces_encounters(bool defeated)
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        var id = await pg.FightOfAsync(campaign, encounter, CombatStatus.Active);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        (await fight.FightAsync()).CampaignEncounterId.Should().Be(encounter);
        using (fight.AsUser(OwnerId))
            (await fight.Service.GetForDmAsync(campaign, OwnerId))!.Combat.CampaignEncounterId.Should().Be(encounter);

        (await EndAsync(fight, defeated)).Refusal.Should().Be(FightRefusal.None);

        var row = await fight.CombatRowAsync(id);
        row!.Status.Should().Be(CombatStatus.Ended);
        row.Defeated.Should().Be(defeated);
        row.CampaignEncounterId.Should().Be(encounter);
        fight.Announcer.Items.Should().Contain(i => i.Part == CampaignPart.Encounters);
    }

    [Fact]
    public async Task Ending_a_fight_without_an_encounter_changes_the_state_of_none()
    {
        var campaign = await CampaignAsync();
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        var id = (await fight.StartFightAsync()).State!.CombatId;
        await fight.AddFighterAsync("Angry guard", 11);

        (await EndAsync(fight, defeated: true)).Refusal.Should().Be(FightRefusal.None);

        (await fight.CombatRowAsync(id))!.Defeated.Should().BeFalse();
        fight.Announcer.Items.Should().NotContain(i => i.Part == CampaignPart.Encounters);
    }

    [Fact]
    public async Task A_fight_whose_encounter_is_removed_while_it_runs_ends_as_usual()
    {
        var campaign = await CampaignAsync();
        var encounter = await pg.EncounterAsync(campaign);
        var id = await pg.FightOfAsync(campaign, encounter, CombatStatus.Active);
        await using var fight = await FightHarness.StartAsync(pg, campaign);
        await fight.AddFighterAsync("Goblin", 7);
        var library = new EncounterLibraryRepository(new TestDb(pg), TimeProvider.System);
        using (fight.AsUser(OwnerId))
            (await library.RemoveFromCampaignAsync(encounter, Ct)).Error.Should().BeNull();
        var goblin = (await fight.FightAsync()).Fighters.Single();
        await fight.DoAsync(FightHarness.Dm, new AdjustHp(goblin.Id, -2));

        (await EndAsync(fight, defeated: true)).Refusal.Should().Be(FightRefusal.None);

        var row = await fight.CombatRowAsync(id);
        row!.Status.Should().Be(CombatStatus.Ended);
        row.CampaignEncounterId.Should().BeNull("the running fight never writes the link back");
        row.Defeated.Should().BeFalse();
        (await fight.RowsAsync(id)).Single().CurrentHp.Should().Be(5);
    }

    [Fact]
    public void A_stored_fight_without_an_encounter_field_still_loads()
    {
        using var system = ActorSystem.Create("old-journal");
        var serializer = new FightSerializer((ExtendedActorSystem)system);
        var old = """
            {"CombatId":1,"CampaignId":2,"Name":"Ambush","Edition":"Edition2014","Round":3,"CurrentTurnId":null,
             "FirstTurnPassed":false,"ShowAll":false,"Fighters":[],"RemovedIds":[]}
            """;

        var state = (FightState)serializer.FromBinary(Encoding.UTF8.GetBytes(old), FightSerializer.StateManifest);

        state.Round.Should().Be(3);
        state.CampaignEncounterId.Should().BeNull();
    }
}
