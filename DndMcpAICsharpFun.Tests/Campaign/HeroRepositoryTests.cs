using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class HeroRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private long _campaignId;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var campRepo = new CampaignRepository(new TestDb(pg), TimeProvider.System);
        using var _ = pg.Session.RunAsUser(1);
        _campaignId = await campRepo.CreateAsync(1, "Test Campaign", "");
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task CreateAsync_InsertsHeroWithBlankSnapshot()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(_campaignId, "Gandalf");

        var hero = await _repo.GetByIdAsync(id);

        hero.Should().NotBeNull();
        hero!.Name.Should().Be("Gandalf");
        hero.LatestSnapshot.Should().NotBeNull();
        hero.LatestSnapshot!.SessionNumber.Should().Be(0);
    }

    [Fact]
    public async Task SaveSnapshotAsync_AddsNewSnapshot()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(_campaignId, "Frodo");
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Rogue", Level = 3 }] };

        await _repo.SaveSnapshotAsync(1, id, 2, "After Moria", sheet);

        var hero = await _repo.GetByIdAsync(id);
        hero!.LatestSnapshot!.SessionNumber.Should().Be(2);
        hero.LatestSnapshot.SessionLabel.Should().Be("After Moria");
        hero.LatestSnapshot.Sheet.Level.Should().Be(3);
        hero.LatestSnapshot.Sheet.Class.Should().Be("Rogue");
    }

    [Fact]
    public async Task SnapshotsOfAnotherUsersHero_AreNeitherSavedNorListed()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(_campaignId, "Boromir");

        var save = () => _repo.SaveSnapshotAsync(2, id, 1, "Sneaky", new CharacterSheet());

        await save.Should().ThrowAsync<UnauthorizedAccessException>();
        (await _repo.GetSnapshotsAsync(2, id)).Should().BeEmpty();
        (await _repo.GetSnapshotsAsync(1, id)).Should().ContainSingle(); // only the blank one from creation
    }

    [Fact]
    public async Task CampaignsByEdition_ListsOnlyTheUsersCampaignsOfThatEdition()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System);
        var older = await campaigns.CreateAsync(1, "Old rules", "", edition: DndVersion.Edition2014);
        await campaigns.CreateAsync(1, "New rules", "", edition: DndVersion.Edition2024);
        using (pg.Session.RunAsUser(2))
            await campaigns.CreateAsync(2, "Someone else", "", edition: DndVersion.Edition2014);

        var found = await campaigns.GetByEditionAsync(1, DndVersion.Edition2014);

        found.Select(c => c.Id).Should().Contain(older);
        found.Should().OnlyContain(c => c.UserId == 1);
        found.Select(c => c.Name).Should().NotContain(["New rules", "Someone else"]);
    }

    [Fact]
    public async Task GetSnapshotsAsync_ReturnsAllInDescendingOrder()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(_campaignId, "Aragorn");
        await _repo.SaveSnapshotAsync(1, id, 1, "Session 1", new CharacterSheet { Classes = [new ClassLevel { Level = 1 }] });
        await _repo.SaveSnapshotAsync(1, id, 2, "Session 2", new CharacterSheet { Classes = [new ClassLevel { Level = 2 }] });

        var snapshots = await _repo.GetSnapshotsAsync(1, id);

        // 3 total: initial blank + 2 saved; latest first
        snapshots.Should().HaveCount(3);
        snapshots[0].SessionNumber.Should().Be(2);
        snapshots[1].SessionNumber.Should().Be(1);
    }

    [Fact]
    public async Task GetSnapshotAsync_ReturnsFullSheet()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(_campaignId, "Legolas");
        var sheet = new CharacterSheet { Race = "Elf", Classes = [new ClassLevel { Class = "Ranger", Level = 7 }] };
        await _repo.SaveSnapshotAsync(1, id, 3, "Helm's Deep", sheet);

        var snapshots = await _repo.GetSnapshotsAsync(1, id);
        var full = await _repo.GetSnapshotAsync(snapshots[0].Id);

        full.Should().NotBeNull();
        full!.Sheet.Level.Should().Be(7);
        full.Sheet.Race.Should().Be("Elf");
    }

    [Fact]
    public async Task GetByCampaignAsync_ReturnsAllHeroesWithLatestSnapshot()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.CreateAsync(_campaignId, "Hero A");
        await _repo.CreateAsync(_campaignId, "Hero B");

        var heroes = await _repo.GetByCampaignAsync(_campaignId);

        heroes.Should().HaveCount(2);
        heroes.All(h => h.LatestSnapshot != null).Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_RemovesHeroAndSnapshots()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(_campaignId, "Boromir");
        await _repo.SaveSnapshotAsync(1, id, 1, "S1", new CharacterSheet());

        await _repo.DeleteAsync(id, 1);

        var hero = await _repo.GetByIdAsync(id);
        hero.Should().BeNull();

        var snapshots = await _repo.GetSnapshotsAsync(1, id);
        snapshots.Should().BeEmpty();
    }


    // Task 4.3 (audit P3): DeleteAsync now takes an owning userId scope (mirrors
    // CampaignRepository.DeleteAsync) instead of deleting by bare hero id.
    [Fact]
    public async Task DeleteAsync_ForAnotherUser_IsNoOp()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(_campaignId, "Samwise");

        await _repo.DeleteAsync(id, userId: 999);

        var hero = await _repo.GetByIdAsync(id);
        hero.Should().NotBeNull("a non-owning userId must not be able to delete another user's hero");
    }

    [Fact]
    public async Task GetSnapshotWithEdition_returns_campaign_edition()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaignId = await new CampaignRepository(new TestDb(pg), TimeProvider.System)
            .CreateAsync(1, "2024 Campaign", "", edition: DndVersion.Edition2024);
        var heroId = await _repo.CreateAsync(campaignId, "Edda");
        var snapshotId = (await _repo.GetSnapshotsAsync(1, heroId))[0].Id;

        var result = await _repo.GetSnapshotWithEditionForUserAsync(snapshotId, 1);

        result.Should().NotBeNull();
        result!.Value.Edition.Should().Be(DndVersion.Edition2024);
        result.Value.Snapshot.Id.Should().Be(snapshotId);
    }

    [Fact]
    public async Task GetSnapshotWithEdition_null_for_other_user()
    {
        using var _ = pg.Session.RunAsUser(1);
        var heroId = await _repo.CreateAsync(_campaignId, "Edda");
        var snapshotId = (await _repo.GetSnapshotsAsync(1, heroId))[0].Id;

        (await _repo.GetSnapshotWithEditionForUserAsync(snapshotId, 999)).Should().BeNull();
    }

    [Fact]
    public async Task SetBuild_OtherUsersHero_ReturnsFalseAndChangesNothing()
    {
        using var _ = pg.Session.RunAsUser(1);
        var heroId = await _repo.CreatePracticeAsync(1, "Mine", DndVersion.Edition2024, new CharacterSheet());

        (await _repo.SetBuildAsync(heroId, 999, 5)).Should().BeFalse();
        (await _repo.GetByIdAsync(heroId))!.BuildId.Should().BeNull();
    }
}