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

    // It is read as an empty sheet, so the hero list still opens; that empty one must never become the next version.
    [Fact]
    public async Task A_sheet_that_cannot_be_read_is_not_saved_over_or_copied()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(_campaignId, "Boromir");
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync(
                $"""UPDATE "HeroSnapshots" SET "CharacterJson" = '[]' WHERE "HeroId" = {id}""", TestContext.Current.CancellationToken);

        var latest = (await _repo.GetByIdAsync(id))!.LatestSnapshot!;
        var save = () => _repo.SaveSnapshotAsync(1, id, 1, "Edited", new CharacterSheet { MaxHitPoints = 10 });

        latest.Sheet.Unreadable.Should().BeTrue();
        await save.Should().ThrowAsync<UnreadableSheetException>();
        (await _repo.GetSnapshotsAsync(1, id)).Should().ContainSingle();
        (await _repo.CopyToCampaignAsync(latest.Id, _campaignId, "Copy", 1)).Refusal.Should().Be(HeroCopyRefusal.Unreadable);
    }

    private async Task BreakNewestSheetAsync(long heroId)
    {
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync(
            $"""
            UPDATE "HeroSnapshots" SET "CharacterJson" = '[]'
            WHERE "Id" = (SELECT "Id" FROM "HeroSnapshots" WHERE "HeroId" = {heroId} ORDER BY "CreatedAt" DESC LIMIT 1)
            """,
            TestContext.Current.CancellationToken);
    }

    // Nobody should need the database to get such a hero back.
    [Fact]
    public async Task Repair_brings_back_the_newest_version_that_can_be_read_and_keeps_the_damage()
    {
        long id;
        using (pg.Session.RunAsUser(1))
        {
            id = await _repo.CreateAsync(_campaignId, "Boromir");
            await _repo.SaveSnapshotAsync(1, id, 1, "Older", new CharacterSheet { MaxHitPoints = 20 });
            await _repo.SaveSnapshotAsync(1, id, 2, "Good", new CharacterSheet { MaxHitPoints = 30, Strength = 17 });
            await _repo.SaveSnapshotAsync(1, id, 3, "Broken", new CharacterSheet { MaxHitPoints = 40 });
            await using (var db = pg.NewContext())
                await db.HeroStates.Where(s => s.HeroId == id)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.CurrentHp, 7), TestContext.Current.CancellationToken);
            await BreakNewestSheetAsync(id);
        }

        await pg.MemberAsync(_campaignId, 2, CampaignRole.Player);
        using (pg.Session.RunAsUser(2))
        {
            var foreign = () => _repo.RepairSheetAsync(2, id);
            await foreign.Should().ThrowAsync<UnauthorizedAccessException>();
        }

        using var _ = pg.Session.RunAsUser(1);
        var repair = await _repo.RepairSheetAsync(1, id);
        var again = await _repo.RepairSheetAsync(1, id);

        repair!.From.Should().NotBeNull();
        again.Should().BeNull("a sheet that can be read is never replaced");
        var hero = (await _repo.GetByIdAsync(id))!;
        hero.LatestSnapshot!.Sheet.Strength.Should().Be(17);
        hero.State!.CurrentHp.Should().Be(7);
        (await _repo.GetSnapshotsAsync(1, id)).Should().HaveCount(5).And.Contain(s => s.SessionLabel == "Broken");
        await _repo.SaveSnapshotAsync(1, id, 4, "Edited", hero.LatestSnapshot.Sheet);
    }

    [Fact]
    public async Task Repair_gives_an_empty_sheet_when_no_version_can_be_read()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(_campaignId, "Boromir");
        await BreakNewestSheetAsync(id);

        var repair = await _repo.RepairSheetAsync(1, id);
        await _repo.SaveSnapshotAsync(1, id, 1, "Filled in", new CharacterSheet { MaxHitPoints = 12 });

        repair.Should().Be(new SheetRepair(null, 0));
        var hero = (await _repo.GetByIdAsync(id))!;
        hero.LatestSnapshot!.Sheet.Unreadable.Should().BeFalse();
        hero.State!.CurrentHp.Should().Be(12);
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
                CampaignId = c,
                UserId = CampaignAccessWorld.OwnerId,
                Name = "Ambush",
                Status = DndMcpAICsharpFun.Features.Combat.CombatStatus.Active,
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
        var row = await db.Heroes.SingleAsync(h => h.Id == hero, TestContext.Current.CancellationToken);
        row.CampaignId.Should().BeNull();
        row.PracticeEdition.Should().Be(DndVersion.Edition2014);
    }

    [Fact]
    public async Task GetByCampaignAsync_ReturnsAllHeroesWithLatestSnapshot()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.CreateAsync(_campaignId, "Hero A");
        await pg.ExtraHeroAsync(_campaignId, "Hero B");

        var heroes = await _repo.GetByCampaignAsync(_campaignId, 1);

        heroes.Should().HaveCount(2);
        heroes.All(h => h.LatestSnapshot != null).Should().BeTrue();
    }

    // Task 4.3 (audit P3): DeleteAsync now takes an owning userId scope (mirrors
    // CampaignRepository.DeleteAsync) instead of deleting by bare hero id.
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
}