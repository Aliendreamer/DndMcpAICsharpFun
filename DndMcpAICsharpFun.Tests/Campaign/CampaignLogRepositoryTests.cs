using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class CampaignLogRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CampaignLogRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);

    private static readonly CombatLogPayload CombatFixture = new("Ambush", "2014", 3, []);

    private static readonly EncounterLogPayload EncounterFixture = new(
        "Deadly",
        500,
        750,
        new[] { 3, 3, 3, 3 },
        new[] { new EncounterMonsterLog("mm.monster.goblin", "Goblin", 0.25, 50) },
        true,
        null);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<(long user1, long campaign1, long user2)> SeedAsync()
    {
        var user1 = await _users.CreateAsync("owner");
        long campaign1;
        using (pg.Session.RunAsUser(user1))
            campaign1 = await _campaigns.CreateAsync(user1, "Owner's Campaign", "");
        var user2 = await _users.CreateAsync("intruder", TestContext.Current.CancellationToken);
        using (pg.Session.RunAsUser(user2))
            await _campaigns.CreateAsync(user2, "Intruder's Campaign", "");
        return (user1, campaign1, user2);
    }

    [Fact]
    public async Task AddCombat_and_AddEncounter_are_returned_newest_first_with_payload_round_trip()
    {
        var (user1, campaign1, _) = await SeedAsync();
        using var asOwner = pg.Session.RunAsUser(user1);

        var combatId = await _repo.AddCombatAsync(user1, campaign1, CombatFixture, "Deception");
        var encId = await _repo.AddEncounterAsync(user1, campaign1, EncounterFixture, "Boss fight", hidden: true);

        var entries = await _repo.GetByCampaignAsync(campaign1, user1);

        entries.Should().HaveCount(2);
        entries[0].Id.Should().Be(encId); // newest first
        entries[1].Id.Should().Be(combatId);

        var combatEntry = entries.Single(e => e.Id == combatId);
        combatEntry.Kind.Should().Be(CampaignLogKind.Combat);
        combatEntry.Label.Should().Be("Deception");
        combatEntry.Hidden.Should().BeFalse();
        var combatPayload = JsonSerializer.Deserialize<CombatLogPayload>(combatEntry.PayloadJson);
        combatPayload.Should().BeEquivalentTo(CombatFixture);

        var encEntry = entries.Single(e => e.Id == encId);
        encEntry.Kind.Should().Be(CampaignLogKind.Encounter);
        encEntry.Label.Should().Be("Boss fight");
        encEntry.Hidden.Should().BeTrue();
        var encPayload = JsonSerializer.Deserialize<EncounterLogPayload>(encEntry.PayloadJson);
        encPayload.Should().NotBeNull();
        encPayload!.Difficulty.Should().Be(EncounterFixture.Difficulty);
        encPayload.Monsters.Should().BeEquivalentTo(EncounterFixture.Monsters);
    }

    [Fact]
    public async Task Foreign_user_cannot_see_or_modify_another_users_campaign_log()
    {
        var (user1, campaign1, user2) = await SeedAsync();
        using var asOwner = pg.Session.RunAsUser(user1);

        var rollId = await _repo.AddCombatAsync(user1, campaign1, CombatFixture, "Deception");
        var encId = await _repo.AddEncounterAsync(user1, campaign1, EncounterFixture, "Boss fight", hidden: true);

        using (pg.Session.RunAsUser(user2))
        {
            // Foreign user sees nothing.
            (await _repo.GetByCampaignAsync(campaign1, user2)).Should().BeEmpty();

            // Foreign user cannot reveal.
            await _repo.RevealAsync(encId, campaign1, user2);
        }
        var stillHidden = (await _repo.GetByCampaignAsync(campaign1, user1)).Single(e => e.Id == encId);
        stillHidden.Hidden.Should().BeTrue();

        // Foreign user cannot delete.
        using (pg.Session.RunAsUser(user2))
            await _repo.DeleteAsync(rollId, campaign1, user2);
        (await _repo.GetByCampaignAsync(campaign1, user1)).Should().Contain(e => e.Id == rollId);

        // The owner can do both.
        await _repo.RevealAsync(encId, campaign1, user1);
        var revealed = (await _repo.GetByCampaignAsync(campaign1, user1)).Single(e => e.Id == encId);
        revealed.Hidden.Should().BeFalse();

        await _repo.DeleteAsync(rollId, campaign1, user1);
        (await _repo.GetByCampaignAsync(campaign1, user1)).Should().NotContain(e => e.Id == rollId);
    }

    [Fact]
    public async Task Deleting_campaign_cascades_campaign_log_entries()
    {
        var (user1, campaign1, _) = await SeedAsync();
        using var asOwner = pg.Session.RunAsUser(user1);
        await _repo.AddCombatAsync(user1, campaign1, CombatFixture, "Deception");

        await _campaigns.DeleteAsync(campaign1, user1);

        (await _repo.GetByCampaignAsync(campaign1, user1)).Should().BeEmpty();
    }
}