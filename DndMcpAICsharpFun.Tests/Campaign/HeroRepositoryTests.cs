using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class HeroRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private long _campaignId;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var campRepo = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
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

    private async Task<long> HeroOfAsync(long campaignId, long userId)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, "Seen", TimeProvider.System.GetUtcNow().UtcDateTime) { UserId = userId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 0, hero.CreatedAt, new CharacterSheet()));
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return hero.Id;
    }

    [Fact]
    public async Task Owner_and_party_members_read_other_members_heroes()
    {
        await pg.MemberAsync(_campaignId, 2, CampaignRole.Player);
        await pg.MemberAsync(_campaignId, 3, CampaignRole.Player);
        var heroOfTwo = await HeroOfAsync(_campaignId, 2);

        using (pg.Session.RunAsUser(1))
        {
            (await _repo.GetVisibleAsync(heroOfTwo, 1)).Should().NotBeNull();
            (await _repo.GetVisibleSnapshotsAsync(heroOfTwo, 1)).Should().ContainSingle();
        }

        using (pg.Session.RunAsUser(3))
            (await _repo.GetVisibleAsync(heroOfTwo, 3)).Should().NotBeNull();
    }

    [Fact]
    public async Task Public_watcher_reads_a_hero_and_a_stranger_does_not_on_a_private_campaign()
    {
        var heroId = await HeroOfAsync(_campaignId, 1);

        using (pg.Session.RunAsUser(9))
        {
            (await _repo.GetVisibleAsync(heroId, 9)).Should().BeNull();
            (await _repo.GetVisibleSnapshotsAsync(heroId, 9)).Should().BeEmpty();
        }

        await using (var db = pg.NewContext())
            await db.Campaigns.Where(c => c.Id == _campaignId).ExecuteUpdateAsync(s => s.SetProperty(c => c.IsPublic, true), TestContext.Current.CancellationToken);

        using (pg.Session.RunAsUser(9))
            (await _repo.GetVisibleAsync(heroId, 9)).Should().NotBeNull();
    }

    [Fact]
    public async Task A_practice_hero_is_visible_only_to_its_owner()
    {
        long practice;
        using (pg.Session.RunAsUser(1))
        {
            practice = await _repo.CreatePracticeAsync(1, "Solo", DndVersion.Edition2024, new CharacterSheet());
            (await _repo.GetVisibleAsync(practice, 1)).Should().NotBeNull();
        }
        using (pg.Session.RunAsUser(2))
            (await _repo.GetVisibleAsync(practice, 2)).Should().BeNull();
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
        // User 2 is a real Player member of the campaign, refused by role (not by a session mismatch).
        await pg.MemberAsync(_campaignId, 2, CampaignRole.Player);
        long id;
        using (pg.Session.RunAsUser(1))
            id = await _repo.CreateAsync(_campaignId, "Boromir");

        using (pg.Session.RunAsUser(2))
        {
            var save = () => _repo.SaveSnapshotAsync(2, id, 1, "Sneaky", new CharacterSheet());

            await save.Should().ThrowAsync<UnauthorizedAccessException>();
            (await _repo.GetSnapshotsAsync(2, id)).Should().BeEmpty();
        }

        using var _ = pg.Session.RunAsUser(1);
        (await _repo.GetSnapshotsAsync(1, id)).Should().ContainSingle(); // only the blank one from creation
    }

    [Fact]
    public async Task Move_out_cleans_combatants_and_foreign_bastion_links()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "Pip");
        await MoveAsync(CampaignAccessWorld.PlayerId, hero, c);
        long foreign, own, combat;
        await using (var seed = pg.NewContext())
        {
            var f = new Bastion { UserId = CampaignAccessWorld.CoDmId, Name = "Foreign", CampaignId = c, CreatedAt = DateTime.UtcNow };
            var o = new Bastion { UserId = CampaignAccessWorld.PlayerId, Name = "Own", CampaignId = c, CreatedAt = DateTime.UtcNow };
            var fight = new DndMcpAICsharpFun.Features.Combat.Combat
            {
                CampaignId = c, UserId = CampaignAccessWorld.OwnerId, Name = "Ambush", Status = DndMcpAICsharpFun.Features.Combat.CombatStatus.Active,
                CreatedAt = DateTime.UtcNow,
            };
            seed.Bastions.AddRange(f, o);
            seed.Combats.Add(fight);
            await seed.SaveChangesAsync(TestContext.Current.CancellationToken);
            seed.BastionHeroes.AddRange(new BastionHero(f.Id, hero), new BastionHero(o.Id, hero));
            seed.Combatants.Add(new DndMcpAICsharpFun.Features.Combat.Combatant { CombatId = fight.Id, HeroId = hero, Name = "Pip", IsPlayer = true });
            await seed.SaveChangesAsync(TestContext.Current.CancellationToken);
            (foreign, own, combat) = (f.Id, o.Id, fight.Id);
        }

        using (pg.Session.RunAsUser(CampaignAccessWorld.PlayerId))
            (await _repo.MoveOutAsync(hero, CampaignAccessWorld.PlayerId)).Should().Be(MoveResult.Moved);

        await using var db = pg.NewContext();
        (await db.Combatants.AnyAsync(x => x.CombatId == combat, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await db.BastionHeroes.AnyAsync(l => l.BastionId == foreign, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await db.BastionHeroes.AnyAsync(l => l.BastionId == own && l.HeroId == hero, TestContext.Current.CancellationToken)).Should().BeTrue();
        (await db.Heroes.SingleAsync(h => h.Id == hero, TestContext.Current.CancellationToken)).CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task CampaignsByEdition_ListsOnlyTheUsersCampaignsOfThatEdition()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var older = await campaigns.CreateAsync(1, "Old rules", "", edition: DndVersion.Edition2014);
        await campaigns.CreateAsync(1, "New rules", "", edition: DndVersion.Edition2024);
        using (pg.Session.RunAsUser(2))
            await campaigns.CreateAsync(2, "Someone else", "", edition: DndVersion.Edition2014);

        var found = await campaigns.GetMovableTargetsAsync(1, DndVersion.Edition2014);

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

        var heroes = await _repo.GetByCampaignAsync(_campaignId, 1);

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
        var campaignId = await new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate)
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

    private async Task<long> PracticeHeroAsync(long user, string name, DndVersion edition = DndVersion.Edition2014)
    {
        using var _ = pg.Session.RunAsUser(user);
        return await _repo.CreatePracticeAsync(user, name, edition, new CharacterSheet());
    }

    private async Task<MoveResult> MoveAsync(long user, long hero, long campaign)
    {
        using var _ = pg.Session.RunAsUser(user);
        return await _repo.MoveToCampaignAsync(hero, campaign, user);
    }

    [Fact]
    public async Task Move_into_campaign_as_player_keeps_ownership()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "Pip");

        (await MoveAsync(CampaignAccessWorld.PlayerId, hero, c)).Should().Be(MoveResult.Moved);

        await using var db = pg.NewContext();
        var row = await db.Heroes.SingleAsync(h => h.Id == hero, TestContext.Current.CancellationToken);
        row.CampaignId.Should().Be(c);
        row.UserId.Should().Be(CampaignAccessWorld.PlayerId);
        row.PracticeEdition.Should().BeNull();
    }

    [Fact]
    public async Task Move_into_campaign_refused_for_viewer_stranger_edition_and_archived()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var viewerHero = await PracticeHeroAsync(CampaignAccessWorld.ViewerId, "V");
        var strangerHero = await PracticeHeroAsync(CampaignAccessWorld.StrangerId, "S");
        var newer = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "N", DndVersion.Edition2024);

        (await MoveAsync(CampaignAccessWorld.ViewerId, viewerHero, c)).Should().Be(MoveResult.NotFound);
        (await MoveAsync(CampaignAccessWorld.StrangerId, strangerHero, c)).Should().Be(MoveResult.NotFound);
        (await MoveAsync(CampaignAccessWorld.PlayerId, newer, c)).Should().Be(MoveResult.EditionMismatch);

        var frozen = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: true);
        var other = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "P");
        (await MoveAsync(CampaignAccessWorld.PlayerId, other, frozen)).Should().Be(MoveResult.Frozen);
    }

    [Fact]
    public async Task Move_out_returns_hero_to_practice_with_campaign_edition()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "Pip");
        await MoveAsync(CampaignAccessWorld.PlayerId, hero, c);

        using (pg.Session.RunAsUser(CampaignAccessWorld.PlayerId))
            (await _repo.MoveOutAsync(hero, CampaignAccessWorld.PlayerId)).Should().Be(MoveResult.Moved);

        await using var db = pg.NewContext();
        var row = await db.Heroes.SingleAsync(h => h.Id == hero, TestContext.Current.CancellationToken);
        row.CampaignId.Should().BeNull();
        row.PracticeEdition.Should().Be(DndVersion.Edition2014);
    }

    [Fact]
    public async Task Move_out_of_archived_campaign_is_refused()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "Pip");
        await MoveAsync(CampaignAccessWorld.PlayerId, hero, c);
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" = {c}""", TestContext.Current.CancellationToken);

        using (pg.Session.RunAsUser(CampaignAccessWorld.PlayerId))
            (await _repo.MoveOutAsync(hero, CampaignAccessWorld.PlayerId)).Should().Be(MoveResult.Frozen);

        await using var check = pg.NewContext();
        (await check.Heroes.SingleAsync(h => h.Id == hero, TestContext.Current.CancellationToken)).CampaignId.Should().Be(c);
    }

    [Fact]
    public async Task Player_cannot_save_snapshot_of_other_player_hero()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "Pip");
        await MoveAsync(CampaignAccessWorld.PlayerId, hero, c);
        // A second player in the same campaign.
        await pg.MemberAsync(c, 7, CampaignRole.Player);

        using (pg.Session.RunAsUser(7))
        {
            var act = () => _repo.SaveSnapshotAsync(7, hero, 1, "x", new CharacterSheet());
            await act.Should().ThrowAsync<UnauthorizedAccessException>();
        }

        await using var db = pg.NewContext();
        (await db.HeroSnapshots.CountAsync(s => s.HeroId == hero, TestContext.Current.CancellationToken)).Should().Be(1);
    }

    [Fact]
    public async Task CoDm_saves_snapshot_of_owner_party_hero()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await PracticeHeroAsync(CampaignAccessWorld.OwnerId, "Party NPC");
        await MoveAsync(CampaignAccessWorld.OwnerId, hero, c);
        var playerHero = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "Pip");
        await MoveAsync(CampaignAccessWorld.PlayerId, playerHero, c);

        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.CoDmId);
        await _repo.SaveSnapshotAsync(CampaignAccessWorld.CoDmId, hero, 1, "dm edit", new CharacterSheet());
        var act = () => _repo.SaveSnapshotAsync(CampaignAccessWorld.CoDmId, playerHero, 1, "nope", new CharacterSheet());
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Snapshot_use_is_own_or_owner_and_codm_only()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "Pip");
        await MoveAsync(CampaignAccessWorld.PlayerId, hero, c);
        await using var db = pg.NewContext();
        var snap = await db.HeroSnapshots.Where(s => s.HeroId == hero).Select(s => s.Id).FirstAsync(TestContext.Current.CancellationToken);

        foreach (var (user, allowed) in new[]
        {
            (CampaignAccessWorld.PlayerId, true), (CampaignAccessWorld.OwnerId, true), (CampaignAccessWorld.CoDmId, true),
            (CampaignAccessWorld.ViewerId, false), (CampaignAccessWorld.StrangerId, false),
        })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await _repo.GetSnapshotForUserAsync(snap, user) is not null).Should().Be(allowed, $"user {user}");
        }
    }

    [Fact]
    public async Task GetByCampaign_is_empty_for_a_non_member()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await PracticeHeroAsync(CampaignAccessWorld.PlayerId, "Pip");
        await MoveAsync(CampaignAccessWorld.PlayerId, hero, c);

        using (pg.Session.RunAsUser(CampaignAccessWorld.StrangerId))
            (await _repo.GetByCampaignAsync(c, CampaignAccessWorld.StrangerId)).Should().BeEmpty();
        using (pg.Session.RunAsUser(CampaignAccessWorld.ViewerId))
            (await _repo.GetByCampaignAsync(c, CampaignAccessWorld.ViewerId)).Should().ContainSingle();
    }

    [Fact]
    public async Task GetPracticeHeroes_lists_only_own_practice_heroes_of_the_edition()
    {
        var mine = await PracticeHeroAsync(1, "Mine");
        await PracticeHeroAsync(1, "Newer", DndVersion.Edition2024);
        await PracticeHeroAsync(2, "Theirs");
        var inCampaign = await PracticeHeroAsync(1, "Placed");
        await MoveAsync(1, inCampaign, _campaignId);

        using var _ = pg.Session.RunAsUser(1);
        (await _repo.GetPracticeHeroesAsync(1, DndVersion.Edition2014)).Select(h => h.Id).Should().Equal(mine);
    }
}