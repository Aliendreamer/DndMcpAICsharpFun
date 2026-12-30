using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class CampaignRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CampaignRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly ChatRepository _chat = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task CreatePracticeAsync_leaves_no_hero_behind_when_the_first_snapshot_cannot_be_saved()
    {
        using var _ = pg.Session.RunAsUser(1);

        // A null label breaks the snapshot's NOT NULL column after the hero row has gone in.
        var act = async () => await _heroes.CreatePracticeAsync(1, "Orphan", DndVersion.Edition2014, new CharacterSheet(), null!);

        await act.Should().ThrowAsync<DbUpdateException>();
        await using var db = pg.NewContext();
        (await db.Heroes.AnyAsync(TestContext.Current.CancellationToken)).Should().BeFalse();
    }

    [Fact]
    public async Task A_connection_lost_while_a_campaign_is_made_is_tried_again()
    {
        using var _ = pg.Session.RunAsUser(1);
        var lost = 0;
        var probe = new Combat.Live.CommandProbe
        {
            RefusedWith = new Npgsql.NpgsqlException("connection lost", new IOException()),
            RefuseWhen = sql => sql.Contains("INSERT INTO \"CampaignMembers\"") && Interlocked.Increment(ref lost) == 1,
        };
        var repo = new CampaignRepository(new Combat.Live.ProbeDb(pg, probe), TimeProvider.System, pg.Gate);

        var id = await repo.CreateAsync(1, "Phandalin", "");

        lost.Should().BeGreaterThan(1);
        (await _repo.GetMineAsync(1)).Should().ContainSingle().Which.Id.Should().Be(id);
    }

    [Fact]
    public async Task CreateAndGetAll_ReturnsOnlyUserCampaigns()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.CreateAsync(1, "Campaign A", "desc");
        await _repo.CreateAsync(1, "Campaign B", "");
        using (pg.Session.RunAsUser(2))
            await _repo.CreateAsync(2, "Other User", "");

        var campaigns = await _repo.GetMineAsync(1);

        campaigns.Should().HaveCount(2);
        campaigns.Select(c => c.Name).Should().BeEquivalentTo(["Campaign A", "Campaign B"]);

        var id = campaigns.Single(c => c.Name == "Campaign A").Id;
        await _heroes.CreateAsync(id, "A");
        await pg.ExtraHeroAsync(id, "B");
        var dead = await pg.ExtraHeroAsync(id, "C");
        var former = await pg.ExtraHeroAsync(id, "D");
        await using (var db = pg.NewContext())
        {
            await db.Heroes.Where(h => h.Id == dead).ExecuteUpdateAsync(
                s => s.SetProperty(h => h.Standing, HeroStanding.Dead), TestContext.Current.CancellationToken);
            await db.Heroes.Where(h => h.Id == former).ExecuteUpdateAsync(
                s => s.SetProperty(h => h.Standing, HeroStanding.Former), TestContext.Current.CancellationToken);
        }

        (await _repo.GetMineAsync(1)).Single(c => c.Id == id).HeroCount.Should().Be(2);
        (await _repo.GetMineWithRoleAsync(1, GameSystem.Dnd)).Single(c => c.Campaign.Id == id).Campaign.HeroCount.Should().Be(2);
    }

    // Task 4.3 (audit P3): campaign delete must also clean up its ChatTurns, without touching
    // other campaigns' (or the user's campaign-less) chat turns.
    [Fact]
    public async Task Delete_RemovesOnlyItsOwnChatTurns()
    {
        using var _ = pg.Session.RunAsUser(1);
        var deletedCampaignId = await _repo.CreateAsync(1, "ToDelete", "");
        var keptCampaignId = await _repo.CreateAsync(1, "Kept", "");

        await _chat.AddAsync(new ChatTurn { UserId = 1, CampaignId = deletedCampaignId, Role = "user", Content = "gone" });
        await _chat.AddAsync(new ChatTurn { UserId = 1, CampaignId = keptCampaignId, Role = "user", Content = "stays" });
        await _chat.AddAsync(new ChatTurn { UserId = 1, CampaignId = null, Role = "user", Content = "general chat, no campaign" });

        await _repo.DeleteAsync(deletedCampaignId, 1);

        (await _chat.GetHistoryAsync(1, GameSystem.Dnd, deletedCampaignId)).Should().BeEmpty();
        (await _chat.GetHistoryAsync(1, GameSystem.Dnd, keptCampaignId)).Should().ContainSingle(t => t.Content == "stays");
        (await _chat.GetHistoryAsync(1, GameSystem.Dnd, null)).Should().ContainSingle(t => t.Content == "general chat, no campaign");
    }

    [Fact]
    public async Task SetUsesBastions_Own2024Ok_2014AndOtherUserRefused()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c2024 = await _repo.CreateAsync(1, "New", "", null, DndVersion.Edition2024);
        var c2014 = await _repo.CreateAsync(1, "Old", "", null, DndVersion.Edition2014);

        (await _repo.SetUsesBastionsAsync(c2024, 1, true)).Should().BeTrue();
        (await _repo.GetByIdAsync(c2024, 1))!.UsesBastions.Should().BeTrue();

        (await _repo.SetUsesBastionsAsync(c2014, 1, true)).Should().BeFalse();
        (await _repo.GetByIdAsync(c2014, 1))!.UsesBastions.Should().BeFalse();

        (await _repo.SetUsesBastionsAsync(c2024, 2, false)).Should().BeFalse();
        (await _repo.GetByIdAsync(c2024, 1))!.UsesBastions.Should().BeTrue();

        // Moving the campaign to 2014 clears the tick.
        await _repo.SetBooksAsync(c2024, 1, DndVersion.Edition2014, []);
        (await _repo.GetByIdAsync(c2024, 1))!.UsesBastions.Should().BeFalse();
    }

    [Fact]
    public async Task GetMineWithRole_returns_the_role_and_skips_pending_invites()
    {
        var owned = await pg.CampaignAsync(CampaignAccessWorld.OwnerId, "Owned");
        await pg.MemberAsync(owned, CampaignAccessWorld.PlayerId, CampaignRole.CoDm);
        var invited = await pg.CampaignAsync(CampaignAccessWorld.OwnerId, "Invited");
        await pg.MemberAsync(invited, CampaignAccessWorld.PlayerId, CampaignRole.Player, MembershipStatus.Invited);

        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.PlayerId);
        var mine = await _repo.GetMineWithRoleAsync(CampaignAccessWorld.PlayerId, GameSystem.Dnd);

        var only = mine.Should().ContainSingle().Subject;
        only.Campaign.Id.Should().Be(owned);
        only.Role.Should().Be(CampaignRole.CoDm);
        only.IsPublic.Should().BeFalse();
    }

    [Fact]
    public async Task GetPublicAsync_lists_public_campaigns_the_user_is_not_in()
    {
        var joined = await pg.CampaignAsync(CampaignAccessWorld.OwnerId, "Joined", isPublic: true);
        await pg.MemberAsync(joined, CampaignAccessWorld.StrangerId, CampaignRole.Player);
        var open = await pg.CampaignAsync(CampaignAccessWorld.OwnerId, "Open", isPublic: true);
        await pg.CampaignAsync(CampaignAccessWorld.OwnerId, "Closed");

        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.StrangerId);
        var listed = await _repo.GetPublicAsync(CampaignAccessWorld.StrangerId, GameSystem.Dnd, 0, 10);

        listed.Select(c => c.Campaign.Id).Should().Equal(open);
        (await _repo.GetPublicAsync(CampaignAccessWorld.StrangerId, GameSystem.Dnd, 1, 10)).Should().BeEmpty();
    }

    [Fact]
    public async Task GetPublicAsync_lists_an_archived_campaign_after_live_ones_and_marks_it()
    {
        var archived = await pg.CampaignAsync(CampaignAccessWorld.OwnerId, "Old", isPublic: true, archivedAt: DateTime.UtcNow);
        var live = await pg.CampaignAsync(CampaignAccessWorld.OwnerId, "Live", isPublic: true);

        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.StrangerId);
        var listed = await _repo.GetPublicAsync(CampaignAccessWorld.StrangerId, GameSystem.Dnd, 0, 10);

        listed.Select(c => c.Campaign.Id).Should().Equal(live, archived);
        listed.Select(c => c.IsArchived).Should().Equal(false, true);
    }

    [Fact]
    public async Task GetMovableTargets_are_live_same_edition_playing_roles()
    {
        var player = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: true);
        var viewerOnly = await pg.CampaignAsync(CampaignAccessWorld.OwnerId, "Watch");
        await pg.MemberAsync(viewerOnly, CampaignAccessWorld.PlayerId, CampaignRole.Viewer);
        var newer = await pg.CampaignAsync(CampaignAccessWorld.OwnerId, "New", DndVersion.Edition2024);
        await pg.MemberAsync(newer, CampaignAccessWorld.PlayerId, CampaignRole.Player);

        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.PlayerId);
        var targets = await _repo.GetMovableTargetsAsync(CampaignAccessWorld.PlayerId, DndVersion.Edition2014);

        targets.Select(c => c.Id).Should().Equal(player);
    }

    [Fact]
    public async Task CoDm_cannot_change_settings()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);

        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.CoDmId);
        (await _repo.SetSettingAsync(c, CampaignAccessWorld.CoDmId, "mine now")).Should().BeFalse();
        (await _repo.SetBooksAsync(c, CampaignAccessWorld.CoDmId, DndVersion.Edition2014, [])).Should().BeFalse();
        (await _repo.DeleteAsync(c, CampaignAccessWorld.CoDmId)).Should().BeFalse();
        (await _repo.SetPublicAsync(c, CampaignAccessWorld.CoDmId, true)).Should().BeFalse();

        await using var db = pg.NewContext();
        var stored = await db.Campaigns.SingleAsync(x => x.Id == c, TestContext.Current.CancellationToken);
        stored.Setting.Should().BeNull();
        stored.IsPublic.Should().BeFalse();
    }

    [Fact]
    public async Task Owner_makes_campaign_public_then_stranger_reads_party()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
        {
            var hero = await _heroes.CreatePracticeAsync(CampaignAccessWorld.OwnerId, "Party", DndVersion.Edition2014, new CharacterSheet());
            await _heroes.MoveToCampaignAsync(hero, c, CampaignAccessWorld.OwnerId);
        }

        using (pg.Session.RunAsUser(CampaignAccessWorld.StrangerId))
            (await _repo.GetByIdAsync(c, CampaignAccessWorld.StrangerId)).Should().BeNull();

        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
            (await _repo.SetPublicAsync(c, CampaignAccessWorld.OwnerId, true)).Should().BeTrue();

        using (pg.Session.RunAsUser(CampaignAccessWorld.StrangerId))
        {
            (await _repo.GetByIdAsync(c, CampaignAccessWorld.StrangerId)).Should().NotBeNull();
            (await _heroes.GetByCampaignAsync(c, CampaignAccessWorld.StrangerId)).Should().ContainSingle(h => h.Name == "Party");
        }

        // Making it private hides it again.
        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
            (await _repo.SetPublicAsync(c, CampaignAccessWorld.OwnerId, false)).Should().BeTrue();

        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.StrangerId);
        (await _repo.GetByIdAsync(c, CampaignAccessWorld.StrangerId)).Should().BeNull();
    }

    [Fact]
    public async Task Owner_own_hero_does_not_block_an_edition_change()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.OwnerId);
        var hero = await _heroes.CreatePracticeAsync(CampaignAccessWorld.OwnerId, "Party", DndVersion.Edition2014, new CharacterSheet());
        await _heroes.MoveToCampaignAsync(hero, c, CampaignAccessWorld.OwnerId);

        (await _repo.SetBooksAsync(c, CampaignAccessWorld.OwnerId, DndVersion.Edition2024, [])).Should().BeTrue();
    }

    [Fact]
    public async Task Edition_change_blocked_by_member_hero()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        using (pg.Session.RunAsUser(CampaignAccessWorld.PlayerId))
        {
            var hero = await _heroes.CreatePracticeAsync(CampaignAccessWorld.PlayerId, "Pip", DndVersion.Edition2014, new CharacterSheet());
            await _heroes.MoveToCampaignAsync(hero, c, CampaignAccessWorld.PlayerId);
        }

        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.OwnerId);
        (await _repo.TrySetBooksAsync(c, CampaignAccessWorld.OwnerId, DndVersion.Edition2024, [])).Should().Be(OwnerEditResult.BlockedByMemberHeroes);
        (await _repo.TrySetBooksAsync(c, CampaignAccessWorld.CoDmId, DndVersion.Edition2014, [])).Should().Be(OwnerEditResult.NotAllowed);
        (await _repo.TrySetBooksAsync(c, CampaignAccessWorld.OwnerId, DndVersion.Edition2014, [])).Should().Be(OwnerEditResult.Ok);
        CampaignRepository.Describe(OwnerEditResult.BlockedByMemberHeroes).Should().Contain("heroes");
    }

    [Fact]
    public async Task Only_the_owner_of_a_2014_campaign_switches_encumbrance_and_2024_clears_it()
    {
        var ct = TestContext.Current.CancellationToken;
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        var access = new DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess(
            new TestDb(pg), pg.Session,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess>.Instance);

        foreach (var user in new[] { CampaignAccessWorld.CoDmId, CampaignAccessWorld.PlayerId, CampaignAccessWorld.ViewerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await _repo.TrySetUsesEncumbranceAsync(c, user, true)).Should().Be(OwnerEditResult.NotAllowed, $"user {user}");
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "UsesEncumbrance" = true WHERE "Id" = {c}""", ct))
                .Should().Be(0, $"the database refuses user {user} too");
        }

        using var owner = pg.Session.RunAsUser(CampaignAccessWorld.OwnerId);
        (await _repo.TrySetUsesEncumbranceAsync(c, CampaignAccessWorld.OwnerId, true)).Should().Be(OwnerEditResult.Ok);
        (await access.ForAsync(c, CampaignAccessWorld.OwnerId, ct))!.UsesEncumbrance.Should().BeTrue();

        (await _repo.TrySetBooksAsync(c, CampaignAccessWorld.OwnerId, DndVersion.Edition2024, [])).Should().Be(OwnerEditResult.Ok);
        (await _repo.GetByIdAsync(c, CampaignAccessWorld.OwnerId))!.UsesEncumbrance.Should().BeFalse();
        (await _repo.TrySetUsesEncumbranceAsync(c, CampaignAccessWorld.OwnerId, true)).Should().Be(OwnerEditResult.NotAllowed);
    }

    [Fact]
    public async Task Bastions_off_blocked_by_member_bastion()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using (var seed = pg.NewContext())
        {
            await seed.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "Edition" = 1, "UsesBastions" = true WHERE "Id" = {c}""", TestContext.Current.CancellationToken);
            seed.Bastions.Add(new Bastion { UserId = CampaignAccessWorld.PlayerId, Name = "Keep", CampaignId = c, CreatedAt = DateTime.UtcNow });
            await seed.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        using var _ = pg.Session.RunAsUser(CampaignAccessWorld.OwnerId);
        (await _repo.TrySetUsesBastionsAsync(c, CampaignAccessWorld.OwnerId, false)).Should().Be(OwnerEditResult.BlockedByMemberBastions);
        (await _repo.TrySetBooksAsync(c, CampaignAccessWorld.OwnerId, DndVersion.Edition2014, [])).Should().Be(OwnerEditResult.BlockedByMemberBastions);
        (await _repo.TrySetUsesBastionsAsync(c, CampaignAccessWorld.OwnerId, true)).Should().Be(OwnerEditResult.Ok);
    }

    private async Task<(CampaignRepository Repo, Microsoft.Extensions.Time.Testing.FakeTimeProvider Clock, long CampaignId)> ArchivedAYearAgoAsync(TimeSpan age)
    {
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 12, 15, 9, 0, 0, TimeSpan.Zero));
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: true);
        var archivedAt = clock.GetUtcNow().UtcDateTime - age;
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = {archivedAt} WHERE "Id" = {c}""", TestContext.Current.CancellationToken);
        return (new CampaignRepository(new TestDb(pg), clock, pg.Gate, pg.Session), clock, c);
    }

    [Fact]
    public async Task Admin_delete_before_a_year_refused()
    {
        var (repo, _, c) = await ArchivedAYearAgoAsync(TimeSpan.FromDays(300));

        using (pg.Session.RunAsUser(CampaignAccessWorld.AdminId, isAdmin: true))
            (await repo.AdminDeleteArchivedAsync(c, CampaignAccessWorld.AdminId)).Should().BeFalse();
        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
            (await repo.AdminDeleteArchivedAsync(c, CampaignAccessWorld.OwnerId)).Should().BeFalse();

        await using var db = pg.NewContext();
        (await db.Campaigns.AnyAsync(x => x.Id == c, TestContext.Current.CancellationToken)).Should().BeTrue();
    }

    [Fact]
    public async Task Admin_delete_after_a_year_succeeds()
    {
        var (repo, _, c) = await ArchivedAYearAgoAsync(TimeSpan.FromDays(400));

        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
            (await repo.AdminDeleteArchivedAsync(c, CampaignAccessWorld.OwnerId)).Should().BeFalse("only an admin may");
        using (pg.Session.RunAsUser(CampaignAccessWorld.AdminId, isAdmin: true))
            (await repo.AdminDeleteArchivedAsync(c, CampaignAccessWorld.AdminId)).Should().BeTrue();

        await using var db = pg.NewContext();
        (await db.Campaigns.AnyAsync(x => x.Id == c, TestContext.Current.CancellationToken)).Should().BeFalse();
    }

    [Fact]
    public async Task Admin_delete_without_a_session_returns_false()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: true);
        var repo = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate, session: null);

        using (pg.Session.RunAsUser(CampaignAccessWorld.AdminId, isAdmin: true))
            (await repo.AdminDeleteArchivedAsync(c, CampaignAccessWorld.AdminId)).Should().BeFalse();

        await using var db = pg.NewContext();
        (await db.Campaigns.AnyAsync(x => x.Id == c, TestContext.Current.CancellationToken)).Should().BeTrue();
    }

    [Fact]
    public async Task Admin_delete_writes_audit_lines()
    {
        var log = new ListLogger();
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 12, 15, 9, 0, 0, TimeSpan.Zero));
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: true);
        var archivedAt = clock.GetUtcNow().UtcDateTime.AddDays(-400);
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = {archivedAt} WHERE "Id" = {c}""", TestContext.Current.CancellationToken);
        var repo = new CampaignRepository(new TestDb(pg), clock, pg.Gate, pg.Session, log);

        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
            await repo.AdminDeleteArchivedAsync(c, CampaignAccessWorld.OwnerId);
        using (pg.Session.RunAsUser(CampaignAccessWorld.AdminId, isAdmin: true))
            await repo.AdminDeleteArchivedAsync(c, CampaignAccessWorld.AdminId);

        log.Lines.Should().Contain(l => l.Level == Microsoft.Extensions.Logging.LogLevel.Warning && l.Text.Contains("not admin"));
        log.Lines.Should().Contain(l => l.Level == Microsoft.Extensions.Logging.LogLevel.Information
            && l.Text.Contains($"campaign {c}") && l.Text.Contains(CampaignAccessWorld.AdminId.ToString()));
    }

    private sealed class ListLogger : Microsoft.Extensions.Logging.ILogger<CampaignRepository>
    {
        public List<(Microsoft.Extensions.Logging.LogLevel Level, string Text)> Lines { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel) => true;

        public void Log<TState>(Microsoft.Extensions.Logging.LogLevel logLevel, Microsoft.Extensions.Logging.EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter) => Lines.Add((logLevel, formatter(state, exception)));
    }

    [Fact]
    public async Task Delete_returns_member_hero_and_bastion()
    {
        var c = await CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        long playerHero, ownerHero;
        using (pg.Session.RunAsUser(CampaignAccessWorld.PlayerId))
        {
            playerHero = await _heroes.CreatePracticeAsync(CampaignAccessWorld.PlayerId, "Pip", DndVersion.Edition2014, new CharacterSheet());
            await _heroes.MoveToCampaignAsync(playerHero, c, CampaignAccessWorld.PlayerId);
        }
        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
        {
            ownerHero = await _heroes.CreatePracticeAsync(CampaignAccessWorld.OwnerId, "Party", DndVersion.Edition2014, new CharacterSheet());
            await _heroes.MoveToCampaignAsync(ownerHero, c, CampaignAccessWorld.OwnerId);
        }
        long bastion, coDmBastion, combat;
        await using (var seed = pg.NewContext())
        {
            var b = new Bastion { UserId = CampaignAccessWorld.PlayerId, Name = "Keep", CampaignId = c, CreatedAt = DateTime.UtcNow };
            var foreign = new Bastion { UserId = CampaignAccessWorld.CoDmId, Name = "Tower", CampaignId = c, CreatedAt = DateTime.UtcNow };
            var fight = new DndMcpAICsharpFun.Features.Combat.Combat
            {
                CampaignId = c,
                UserId = CampaignAccessWorld.OwnerId,
                Name = "Ambush",
                CreatedAt = DateTime.UtcNow,
                Status = DndMcpAICsharpFun.Features.Combat.CombatStatus.Active,
            };
            seed.Bastions.AddRange(b, foreign);
            seed.Combats.Add(fight);
            await seed.SaveChangesAsync(TestContext.Current.CancellationToken);
            seed.BastionHeroes.AddRange(new BastionHero(b.Id, ownerHero), new BastionHero(foreign.Id, playerHero));
            seed.Combatants.Add(new DndMcpAICsharpFun.Features.Combat.Combatant { CombatId = fight.Id, HeroId = playerHero, Name = "Pip", IsPlayer = true });
            await seed.SaveChangesAsync(TestContext.Current.CancellationToken);
            (bastion, coDmBastion, combat) = (b.Id, foreign.Id, fight.Id);
        }

        using (pg.Session.RunAsUser(CampaignAccessWorld.OwnerId))
            (await _repo.DeleteAsync(c, CampaignAccessWorld.OwnerId)).Should().BeTrue();

        await using var db = pg.NewContext();
        var returned = await db.Heroes.SingleAsync(h => h.Id == playerHero, TestContext.Current.CancellationToken);
        returned.CampaignId.Should().BeNull();
        returned.PracticeEdition.Should().Be(DndVersion.Edition2014);
        (await db.Bastions.SingleAsync(b => b.Id == bastion, TestContext.Current.CancellationToken)).CampaignId.Should().BeNull();
        (await db.Heroes.AnyAsync(h => h.Id == ownerHero, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await db.BastionHeroes.AnyAsync(l => l.BastionId == bastion, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await db.BastionHeroes.AnyAsync(l => l.BastionId == coDmBastion, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await db.Combatants.AnyAsync(x => x.CombatId == combat, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await db.Bastions.SingleAsync(b => b.Id == coDmBastion, TestContext.Current.CancellationToken)).CampaignId.Should().BeNull();
        (await db.Campaigns.AnyAsync(x => x.Id == c, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await db.CampaignMembers.AnyAsync(m => m.CampaignId == c, TestContext.Current.CancellationToken)).Should().BeFalse();
    }
}