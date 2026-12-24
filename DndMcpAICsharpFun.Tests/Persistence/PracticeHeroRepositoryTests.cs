using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class PracticeHeroRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task GetForUser_OtherUsersHero_ReturnsNull()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _heroes.CreatePracticeAsync(1, "Mine", DndVersion.Edition2014, new CharacterSheet());

        (await _heroes.GetForUserAsync(id, 2)).Should().BeNull();
        var own = await _heroes.GetForUserAsync(id, 1);
        own.Should().NotBeNull();
        own!.Value.Edition.Should().Be(DndVersion.Edition2014);
    }

    [Fact]
    public async Task MoveToCampaign_SameEdition_Moves()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaignId = await _campaigns.CreateAsync(1, "C", "d", edition: DndVersion.Edition2024);
        var id = await _heroes.CreatePracticeAsync(1, "Mover", DndVersion.Edition2024, new CharacterSheet());

        (await _heroes.MoveToCampaignAsync(id, campaignId, 1)).Should().Be(MoveResult.Moved);

        var hero = (await _heroes.GetByIdAsync(id))!;
        hero.CampaignId.Should().Be(campaignId);
        hero.PracticeEdition.Should().BeNull();
        (await _heroes.MoveToCampaignAsync(id, campaignId, 1)).Should().Be(MoveResult.AlreadyInCampaign);
    }

    [Fact]
    public async Task MoveToCampaign_OtherEdition_ReturnsEditionMismatch()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaignId = await _campaigns.CreateAsync(1, "C", "d", edition: DndVersion.Edition2014);
        var id = await _heroes.CreatePracticeAsync(1, "Mover", DndVersion.Edition2024, new CharacterSheet());

        (await _heroes.MoveToCampaignAsync(id, campaignId, 1)).Should().Be(MoveResult.EditionMismatch);
        (await _heroes.GetByIdAsync(id))!.CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task SnapshotWithEdition_PracticeHero_UsesPracticeEdition()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _heroes.CreatePracticeAsync(1, "P", DndVersion.Edition2024, new CharacterSheet());
        var snapshotId = (await _heroes.GetSnapshotsAsync(1, id)).Single().Id;

        var found = await _heroes.GetSnapshotWithEditionForUserAsync(snapshotId, 1);

        found.Should().NotBeNull();
        found!.Value.Edition.Should().Be(DndVersion.Edition2024);
        (await _heroes.GetSnapshotWithEditionForUserAsync(snapshotId, 2)).Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_CampaignHero_TakesOwnerFromCampaign()
    {
        using var _ = pg.Session.RunAsUser(7);
        var campaignId = await _campaigns.CreateAsync(7, "C", "d");
        var id = await _heroes.CreateAsync(campaignId, "H");

        (await _heroes.GetByIdAsync(id))!.UserId.Should().Be(7);
    }

    [Fact]
    public async Task DeleteCampaign_LeavesPracticeHeroes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaignId = await _campaigns.CreateAsync(1, "C", "d");
        await _heroes.CreateAsync(campaignId, "In Campaign");
        var practiceId = await _heroes.CreatePracticeAsync(1, "Practice", DndVersion.Edition2014, new CharacterSheet());

        await _campaigns.DeleteAsync(campaignId, 1);

        var left = await _heroes.GetAllByUserAsync(1);
        left.Should().ContainSingle().Which.Hero.Id.Should().Be(practiceId);
    }

    [Fact]
    public async Task Delete_RemovesHeroAndSnapshots_LeavesCampaign()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaignId = await _campaigns.CreateAsync(1, "C", "d");
        var inCampaign = await _heroes.CreateAsync(campaignId, "Campaign Hero");
        var practice = await _heroes.CreatePracticeAsync(1, "Practice", DndVersion.Edition2014, new CharacterSheet());
        await _heroes.SaveSnapshotAsync(1, practice, 1, "Level 2", new CharacterSheet());

        await _heroes.DeleteAsync(practice, 1);
        await _heroes.DeleteAsync(inCampaign, 1);

        (await _heroes.GetByIdAsync(practice)).Should().BeNull();
        (await _heroes.GetSnapshotsAsync(1, practice)).Should().BeEmpty();
        (await _heroes.GetByIdAsync(inCampaign)).Should().BeNull();
        (await _campaigns.GetByIdAsync(campaignId, 1)).Should().NotBeNull();
    }

    [Fact]
    public async Task Delete_OtherUsersHero_NoOp()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _heroes.CreatePracticeAsync(1, "Mine", DndVersion.Edition2014, new CharacterSheet());

        await _heroes.DeleteAsync(id, 2);

        (await _heroes.GetByIdAsync(id)).Should().NotBeNull();
        (await _heroes.GetSnapshotsAsync(1, id)).Should().ContainSingle();
    }

    [Fact]
    public async Task GetAllByUser_ExcludesOtherUsersPracticeHero_AndMixesCampaignAndPractice()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaignId = await _campaigns.CreateAsync(1, "C", "d");
        await _heroes.CreateAsync(campaignId, "Campaign Hero");
        await _heroes.CreatePracticeAsync(1, "Mine", DndVersion.Edition2014, new CharacterSheet());
        using (pg.Session.RunAsUser(2))
            await _heroes.CreatePracticeAsync(2, "Theirs", DndVersion.Edition2014, new CharacterSheet());

        var all = await _heroes.GetAllByUserAsync(1);

        all.Select(r => r.Hero.Name).Should().BeEquivalentTo(["Campaign Hero", "Mine"]);
    }
}