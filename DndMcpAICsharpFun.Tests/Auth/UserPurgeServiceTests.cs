using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class UserPurgeServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero));
    private readonly IKeycloakAdminClient _kc = Substitute.For<IKeycloakAdminClient>();
    private readonly CapturingLogger<UserPurgeService> _log = new();
    private UserRepository _repo = null!;
    private UserPurgeService _svc = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var dbf = new TestDb(pg);
        _repo = new UserRepository(dbf, _clock);
        var status = new UserStatusCache(_repo, new FusionCache(new FusionCacheOptions()));
        _svc = new UserPurgeService(dbf, _kc, status, _clock, pg.Session, _log);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<long> SeedDeletedUser(string subject, DateTimeOffset purgeAfter)
    {
        var id = await _repo.CreateLinkedAsync(subject, subject, null, Ct);
        await _repo.SetStatusAsync(id, UserStatus.Deleted, _clock.GetUtcNow().AddMonths(-6), purgeAfter, Ct);
        return id;
    }

    /// <summary>Realistic rows for one user: a campaign with everything hanging off it plus campaign-less rows.</summary>
    private async Task SeedRows(long userId)
    {
        await using var db = pg.NewContext();
        var now = DateTime.UtcNow;

        var campaign = db.Campaigns.Add(new global::DndMcpAICsharpFun.Domain.Campaign(0, userId, "Camp", "d", now)).Entity;
        await db.SaveChangesAsync(Ct);
        db.CampaignMembers.Add(new CampaignMember { CampaignId = campaign.Id, UserId = userId, Role = CampaignRole.Owner, Status = MembershipStatus.Accepted, InvitedAt = now, RespondedAt = now });
        await db.SaveChangesAsync(Ct);

        var hero = db.Heroes.Add(new Hero(0, campaign.Id, "Hero", now) { UserId = userId }).Entity;
        var practice = db.Heroes.Add(new Hero(0, null, "Practice", now) { UserId = userId, PracticeEdition = DndVersion.Edition2024 }).Entity;
        await db.SaveChangesAsync(Ct);

        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "s1", 1, now, new CharacterSheet()));
        db.HeroSnapshots.Add(new HeroSnapshot(0, practice.Id, 1, "s1", 1, now, new CharacterSheet()));
        db.Notes.Add(new Note { UserId = userId, CampaignId = campaign.Id, Title = "t", Content = "c", CreatedAt = now, UpdatedAt = now });
        db.CampaignLogEntries.Add(new CampaignLogEntry { UserId = userId, CampaignId = campaign.Id, Kind = CampaignLogKind.Roll, PayloadJson = "{}", CreatedAt = now });
        db.ChatTurns.Add(new ChatTurn { UserId = userId, CampaignId = campaign.Id, HeroId = hero.Id, Role = "user", Content = "hi", CreatedAt = now });
        db.ChatTurns.Add(new ChatTurn { UserId = userId, Role = "user", Content = "campaign-less", CreatedAt = now });
        db.ChatNotes.Add(new ChatNotes { UserId = userId, CampaignId = campaign.Id, Notes = "n", UpdatedAt = now });
        db.ChatNotes.Add(new ChatNotes { UserId = userId, Notes = "n", UpdatedAt = now });
        var combat = db.Combats.Add(new global::DndMcpAICsharpFun.Features.Combat.Combat { UserId = userId, CampaignId = campaign.Id, Name = "Fight", Edition = DndVersion.Edition2014, Status = CombatStatus.Active, CreatedAt = now }).Entity;
        await db.SaveChangesAsync(Ct);
        db.Combatants.Add(new Combatant { CombatId = combat.Id, Name = "Goblin", MaxHp = 7, CurrentHp = 7 });

        var linked = db.Bastions.Add(new Bastion { UserId = userId, Name = "Keep", CampaignId = campaign.Id, CreatedAt = now }).Entity;
        var loose = db.Bastions.Add(new Bastion { UserId = userId, Name = "Loose", CreatedAt = now }).Entity;
        await db.SaveChangesAsync(Ct);
        db.BastionTurns.Add(new BastionTurn { BastionId = linked.Id, Number = 1, CreatedAt = now });
        db.BastionHeroes.Add(new BastionHero(loose.Id, practice.Id));

        db.McpApiKeys.Add(new McpApiKey { UserId = userId, Name = "k", KeyHash = $"hash-{userId}", Prefix = "dndmcp_", CreatedAt = _clock.GetUtcNow() });
        db.BookReadingPositions.Add(new BookReadingPosition { UserId = userId, BookKey = "phb", PdfPage = 3, UpdatedAt = now });
        db.SavedEncounters.Add(new global::DndMcpAICsharpFun.Features.Encounters.SavedEncounter { UserId = userId, Name = "Ambush", CreatedAt = now, UpdatedAt = now });
        db.LibraryMaps.Add(Maps.MapWorld.NewRow(userId));
        await db.SaveChangesAsync(Ct);
    }

    private async Task SeedViews(long adminId, long targetId)
    {
        await using var db = pg.NewContext();
        db.ViewAsSessions.Add(new ViewAsSession { AdminUserId = adminId, TargetUserId = targetId, StartedAt = _clock.GetUtcNow() });
        await db.SaveChangesAsync(Ct);
    }

    private static async Task<int[]> Counts(AppDbContext db, long userId) =>
    [
        await db.Campaigns.CountAsync(x => x.UserId == userId),
        await db.Heroes.CountAsync(x => x.UserId == userId),
        await db.HeroSnapshots.CountAsync(s => db.Heroes.Any(h => h.Id == s.HeroId && h.UserId == userId)),
        await db.Notes.CountAsync(x => x.UserId == userId),
        await db.CampaignLogEntries.CountAsync(x => x.UserId == userId),
        await db.ChatTurns.CountAsync(x => x.UserId == userId),
        await db.ChatNotes.CountAsync(x => x.UserId == userId),
        await db.Combats.CountAsync(x => x.UserId == userId),
        await db.Combatants.CountAsync(x => db.Combats.Any(c => c.Id == x.CombatId && c.UserId == userId)),
        await db.Bastions.CountAsync(x => x.UserId == userId),
        await db.BastionTurns.CountAsync(t => db.Bastions.Any(b => b.Id == t.BastionId && b.UserId == userId)),
        await db.BastionHeroes.CountAsync(l => db.Bastions.Any(b => b.Id == l.BastionId && b.UserId == userId)),
        await db.McpApiKeys.CountAsync(x => x.UserId == userId),
        await db.BookReadingPositions.CountAsync(x => x.UserId == userId),
        await db.CampaignMembers.CountAsync(x => x.UserId == userId),
        await db.SavedEncounters.CountAsync(x => x.UserId == userId),
        await db.LibraryMaps.CountAsync(x => x.UserId == userId),
    ];

    [Fact]
    public async Task Purge_removes_view_records_on_either_side()
    {
        var a = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var b = await _repo.CreateLinkedAsync("kc-b", "bob", null, Ct);
        var c = await _repo.CreateLinkedAsync("kc-c", "carol", null, Ct);
        await SeedViews(a, b);
        await SeedViews(b, a);
        await SeedViews(b, c);

        (await _svc.PurgeAsync(a, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        var left = await db.ViewAsSessions.ToListAsync(Ct);
        left.Should().ContainSingle().Which.Should().Match<ViewAsSession>(v => v.AdminUserId == b && v.TargetUserId == c);
    }

    [Fact]
    public async Task Purge_removes_all_owned_rows_and_keycloak_account()
    {
        var a = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var b = await _repo.CreateLinkedAsync("kc-b", "bob", null, Ct);
        await SeedRows(a);
        await SeedRows(b);
        await using var db = pg.NewContext();
        var bBefore = await Counts(db, b);
        bBefore.Should().OnlyContain(c => c > 0, "every kind of row is seeded for B");
        var aBefore = await Counts(db, a);
        aBefore.Should().OnlyContain(c => c > 0, "every kind of row is seeded for A");
        (aBefore.Length + 2).Should().Be(UserPurgeService.CoveredEntityTypes.Count,
            "Counts covers every covered type except the user row itself and the view records (own test: both sides)");

        var purged = await _svc.PurgeAsync(a, Ct);

        purged.Should().BeTrue();
        (await Counts(db, a)).Should().OnlyContain(c => c == 0);
        (await db.Users.AnyAsync(u => u.Id == a, Ct)).Should().BeFalse();
        (await Counts(db, b)).Should().Equal(bBefore);
        (await db.Users.AnyAsync(u => u.Id == b, Ct)).Should().BeTrue();
        await _kc.Received(1).DeleteUserAsync("kc-a", Arg.Any<CancellationToken>());
        await _kc.DidNotReceive().DeleteUserAsync("kc-b", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Purge_keeps_a_fight_in_someone_elses_campaign_and_hands_it_to_the_campaign_owner()
    {
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var owner = await _repo.CreateLinkedAsync("kc-owner", "olga", null, Ct);
        var now = DateTime.UtcNow;
        long campaignId, fightId;
        await using (var seed = pg.NewContext())
        {
            var campaign = seed.Campaigns.Add(new global::DndMcpAICsharpFun.Domain.Campaign(0, owner, "Theirs", "", now)).Entity;
            await seed.SaveChangesAsync(Ct);
            campaignId = campaign.Id;
            seed.CampaignMembers.Add(new CampaignMember { CampaignId = campaignId, UserId = owner, Role = CampaignRole.Owner, Status = MembershipStatus.Accepted, InvitedAt = now, RespondedAt = now });
            seed.CampaignMembers.Add(new CampaignMember { CampaignId = campaignId, UserId = purged, Role = CampaignRole.CoDm, Status = MembershipStatus.Accepted, InvitedAt = now, RespondedAt = now });
            var fight = seed.Combats.Add(new global::DndMcpAICsharpFun.Features.Combat.Combat { UserId = purged, CampaignId = campaignId, Name = "Fight", Edition = DndVersion.Edition2014, Status = CombatStatus.Active, CreatedAt = now }).Entity;
            await seed.SaveChangesAsync(Ct);
            fightId = fight.Id;
            seed.Combatants.Add(new Combatant { CombatId = fightId, Name = "Goblin", MaxHp = 7, CurrentHp = 7 });
            await seed.SaveChangesAsync(Ct);
        }

        (await _svc.PurgeAsync(purged, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        (await db.Combats.SingleAsync(c => c.Id == fightId, Ct)).UserId.Should().Be(owner);
        (await db.Combatants.CountAsync(x => x.CombatId == fightId, Ct)).Should().Be(1);
    }

    [Fact]
    public async Task Purge_removes_memberships_in_other_users_campaigns_and_keeps_those_campaigns()
    {
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var owner = await _repo.CreateLinkedAsync("kc-owner", "olga", null, Ct);
        var now = DateTime.UtcNow;
        long campaignId;
        await using (var seed = pg.NewContext())
        {
            var campaign = seed.Campaigns.Add(new global::DndMcpAICsharpFun.Domain.Campaign(0, owner, "Theirs", "", now)).Entity;
            await seed.SaveChangesAsync(Ct);
            campaignId = campaign.Id;
            seed.CampaignMembers.Add(new CampaignMember { CampaignId = campaignId, UserId = owner, Role = CampaignRole.Owner, Status = MembershipStatus.Accepted, InvitedAt = now, RespondedAt = now });
            seed.CampaignMembers.Add(new CampaignMember { CampaignId = campaignId, UserId = purged, Role = CampaignRole.Player, Status = MembershipStatus.Accepted, InvitedAt = now, RespondedAt = now });
            await seed.SaveChangesAsync(Ct);
        }

        (await _svc.PurgeAsync(purged, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        (await db.CampaignMembers.Where(m => m.UserId == purged).CountAsync(Ct)).Should().Be(0);
        (await db.Campaigns.AnyAsync(c => c.Id == campaignId, Ct)).Should().BeTrue();
        (await db.CampaignMembers.SingleAsync(m => m.CampaignId == campaignId, Ct)).UserId.Should().Be(owner);
    }

    /// <summary>A campaign owned by <paramref name="owner"/> with the given accepted members; returns its id.</summary>
    private async Task<long> SeedCampaign(long owner, params (long UserId, CampaignRole Role)[] members)
    {
        var now = DateTime.UtcNow;
        await using var db = pg.NewContext();
        var campaign = db.Campaigns.Add(new global::DndMcpAICsharpFun.Domain.Campaign(0, owner, "Shared", "", now)).Entity;
        await db.SaveChangesAsync(Ct);
        db.CampaignMembers.Add(new CampaignMember { CampaignId = campaign.Id, UserId = owner, Role = CampaignRole.Owner, Status = MembershipStatus.Accepted, InvitedAt = now, RespondedAt = now });
        foreach (var (userId, role) in members)
            db.CampaignMembers.Add(new CampaignMember { CampaignId = campaign.Id, UserId = userId, Role = role, Status = MembershipStatus.Accepted, InvitedAt = now, RespondedAt = now });
        await db.SaveChangesAsync(Ct);
        return campaign.Id;
    }

    private async Task<long> SeedHero(long userId, long? campaignId)
    {
        await using var db = pg.NewContext();
        var hero = db.Heroes.Add(new Hero(0, campaignId, "H" + userId, DateTime.UtcNow) { UserId = userId, PracticeEdition = campaignId is null ? DndVersion.Edition2014 : null }).Entity;
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "s", 1, DateTime.UtcNow, new CharacterSheet()));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    [Fact]
    public async Task Purge_without_ambient_scope_still_removes_heroes_and_memberships()
    {
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var owner = await _repo.CreateLinkedAsync("kc-owner", "olga", null, Ct);
        var campaign = await SeedCampaign(owner, (purged, CampaignRole.Player));
        var hero = await SeedHero(purged, campaign);

        pg.Session.Current.Should().BeNull("the purge runs with no signed-in user");
        (await _svc.PurgeAsync(purged, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        (await db.Heroes.AnyAsync(h => h.Id == hero, Ct)).Should().BeFalse();
        (await db.HeroSnapshots.AnyAsync(s => s.HeroId == hero, Ct)).Should().BeFalse();
        (await db.CampaignMembers.AnyAsync(m => m.UserId == purged, Ct)).Should().BeFalse();
        (await db.Campaigns.AnyAsync(c => c.Id == campaign, Ct)).Should().BeTrue();
    }

    [Fact]
    public async Task Purge_archives_owned_campaign_keeps_members_heroes()
    {
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var player = await _repo.CreateLinkedAsync("kc-p", "pip", null, Ct);
        var campaign = await SeedCampaign(purged, (player, CampaignRole.Player));
        var playerHero = await SeedHero(player, campaign);
        var ownerHero = await SeedHero(purged, campaign);

        (await _svc.PurgeAsync(purged, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        var row = await db.Campaigns.SingleAsync(c => c.Id == campaign, Ct);
        row.ArchivedAt.Should().NotBeNull();
        (await db.Heroes.SingleAsync(h => h.Id == playerHero, Ct)).CampaignId.Should().Be(campaign);
        (await db.Heroes.AnyAsync(h => h.Id == ownerHero, Ct)).Should().BeFalse();
        var members = await db.CampaignMembers.Where(m => m.CampaignId == campaign).Select(m => new { m.UserId, m.Role }).ToListAsync(Ct);
        members.Should().BeEquivalentTo([new { UserId = purged, Role = CampaignRole.Owner }, new { UserId = player, Role = CampaignRole.Player }]);
    }

    [Fact]
    public async Task Purge_deletes_all_the_purged_users_notes_and_keeps_other_users_notes()
    {
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var player = await _repo.CreateLinkedAsync("kc-p", "pip", null, Ct);
        var campaign = await SeedCampaign(purged, (player, CampaignRole.Player));
        var now = DateTime.UtcNow;
        await using (var seed = pg.NewContext())
        {
            foreach (var title in new[] { "one", "two", "three" })
                seed.Notes.Add(new Note { UserId = purged, CampaignId = campaign, Title = title, Content = "c", CreatedAt = now, UpdatedAt = now });
            seed.Notes.Add(new Note { UserId = player, CampaignId = campaign, Title = "mine", Content = "c", CreatedAt = now, UpdatedAt = now });
            seed.CampaignLogEntries.Add(new CampaignLogEntry { UserId = purged, CampaignId = campaign, Kind = CampaignLogKind.Roll, PayloadJson = "{}", CreatedAt = now });
            seed.CampaignHistoryEntries.Add(new CampaignHistoryEntry { CampaignId = campaign, Title = "Session 1", Body = "b", SessionDate = DateOnly.FromDateTime(now), CreatedByUserId = purged, CreatedAt = now, UpdatedAt = now });
            await seed.SaveChangesAsync(Ct);
        }

        (await _svc.PurgeAsync(purged, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        (await db.Notes.Where(n => n.CampaignId == campaign).Select(n => n.Title).ToListAsync(Ct))
            .Should().BeEquivalentTo(["mine"]);
        (await db.CampaignHistoryEntries.Where(x => x.CampaignId == campaign).Select(x => x.CreatedByUserId).ToListAsync(Ct))
            .Should().Equal([(long?)null]);
        (await db.CampaignLogEntries.CountAsync(x => x.CampaignId == campaign, Ct)).Should().Be(1);
    }

    [Fact]
    public async Task Purge_member_heroes_leave_other_campaigns()
    {
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var owner = await _repo.CreateLinkedAsync("kc-owner", "olga", null, Ct);
        var campaign = await SeedCampaign(owner, (purged, CampaignRole.Player));
        var hero = await SeedHero(purged, campaign);
        long bastion;
        await using (var seed = pg.NewContext())
        {
            var b = seed.Bastions.Add(new Bastion { UserId = purged, Name = "Keep", CampaignId = campaign, CreatedAt = DateTime.UtcNow }).Entity;
            await seed.SaveChangesAsync(Ct);
            bastion = b.Id;
        }

        (await _svc.PurgeAsync(purged, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        (await db.Heroes.AnyAsync(h => h.Id == hero, Ct)).Should().BeFalse();
        (await db.Bastions.AnyAsync(b => b.Id == bastion, Ct)).Should().BeFalse();
        (await db.CampaignMembers.AnyAsync(m => m.CampaignId == campaign && m.UserId == purged, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task Cleanup_deletes_archived_campaign_without_members()
    {
        var owner = await _repo.CreateLinkedAsync("kc-owner", "olga", null, Ct);
        var archived = await SeedCampaign(owner);
        var live = await SeedCampaign(owner);
        await using (var seed = pg.NewContext())
            await seed.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" = {archived}""", Ct);
        var worker = new UserPurgeWorker(_repo, _svc, _clock, NullLogger<UserPurgeWorker>.Instance);

        await worker.RunOnceAsync(Ct);

        await using var db = pg.NewContext();
        (await db.Campaigns.AnyAsync(c => c.Id == archived, Ct)).Should().BeFalse();
        (await db.CampaignMembers.AnyAsync(m => m.CampaignId == archived, Ct)).Should().BeFalse();
        (await db.Campaigns.AnyAsync(c => c.Id == live, Ct)).Should().BeTrue();
    }

    [Fact]
    public async Task Cleanup_keeps_archived_campaign_with_a_member()
    {
        var owner = await _repo.CreateLinkedAsync("kc-owner", "olga", null, Ct);
        var viewer = await _repo.CreateLinkedAsync("kc-v", "vic", null, Ct);
        var archived = await SeedCampaign(owner, (viewer, CampaignRole.Viewer));
        await using (var seed = pg.NewContext())
            await seed.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" = {archived}""", Ct);

        (await _svc.CleanupArchivedCampaignsAsync(Ct)).Should().Be(0);

        await using var db = pg.NewContext();
        (await db.Campaigns.AnyAsync(c => c.Id == archived, Ct)).Should().BeTrue();
    }

    [Fact]
    public async Task Purge_deletes_campaign_with_only_a_pending_invitee()
    {
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var invitee = await _repo.CreateLinkedAsync("kc-i", "ian", null, Ct);
        var campaign = await SeedCampaign(purged);
        await using (var seed = pg.NewContext())
        {
            seed.CampaignMembers.Add(new CampaignMember { CampaignId = campaign, UserId = invitee, Role = CampaignRole.Player, Status = MembershipStatus.Invited, InvitedAt = DateTime.UtcNow });
            await seed.SaveChangesAsync(Ct);
        }

        (await _svc.PurgeAsync(purged, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        (await db.Campaigns.AnyAsync(c => c.Id == campaign, Ct)).Should().BeFalse();
        (await db.CampaignMembers.AnyAsync(m => m.CampaignId == campaign, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task Purge_archives_campaign_with_one_accepted_viewer()
    {
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var viewer = await _repo.CreateLinkedAsync("kc-v", "vic", null, Ct);
        var campaign = await SeedCampaign(purged, (viewer, CampaignRole.Viewer));

        (await _svc.PurgeAsync(purged, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        (await db.Campaigns.SingleAsync(c => c.Id == campaign, Ct)).ArchivedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Purge_release_function_refuses_outside_system_mode()
    {
        // Call it as the runtime role (no session scope, so not system mode).
        await using var runtime = new TestDb(pg).CreateDbContext();
        var refused = () => runtime.Database.ExecuteSqlAsync($"SELECT app_purge_release_heroes(1)", Ct);
        (await refused.Should().ThrowAsync<Exception>()).Which.ToString().Should().Contain("42501");
    }

    [Fact]
    public async Task Second_cleanup_run_deletes_nothing_and_throws_nothing()
    {
        var owner = await _repo.CreateLinkedAsync("kc-owner", "olga", null, Ct);
        var archived = await SeedCampaign(owner);
        await using (var seed = pg.NewContext())
            await seed.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" = {archived}""", Ct);

        (await _svc.CleanupArchivedCampaignsAsync(Ct)).Should().Be(1);
        (await _svc.CleanupArchivedCampaignsAsync(Ct)).Should().Be(0);
    }

    private (UserPurgeService Service, RecordingAnnouncer Live) ServiceWithLive(IDbContextFactory<AppDbContext>? factory = null)
    {
        var live = new RecordingAnnouncer();
        var status = new UserStatusCache(_repo, new FusionCache(new FusionCacheOptions()));
        return (new UserPurgeService(factory ?? new TestDb(pg), _kc, status, _clock, pg.Session, _log, live), live);
    }

    private async Task<long> PendingInviteeAsync(long campaign, string subject)
    {
        var id = await _repo.CreateLinkedAsync(subject, subject, null, Ct);
        await pg.MemberAsync(campaign, id, CampaignRole.Player, MembershipStatus.Invited);
        return id;
    }

    [Fact]
    public async Task Purge_tells_the_pending_invitees_of_a_deleted_campaign_and_not_those_of_an_archived_one()
    {
        var (service, live) = ServiceWithLive();
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var viewer = await _repo.CreateLinkedAsync("kc-v", "vic", null, Ct);
        var deleted = await SeedCampaign(purged);
        var archived = await SeedCampaign(purged, (viewer, CampaignRole.Viewer));
        var first = await PendingInviteeAsync(deleted, "kc-i1");
        var second = await PendingInviteeAsync(deleted, "kc-i2");
        await PendingInviteeAsync(archived, "kc-i3");

        (await service.PurgeAsync(purged, Ct)).Should().BeTrue();

        live.Invites.Should().BeEquivalentTo([first, second]);
        live.Campaigns.Should().Contain(Msg(deleted, CampaignPart.Deleted)).And.NotContain(Msg(archived, CampaignPart.Deleted));
    }

    [Fact]
    public async Task Cleanup_tells_the_pending_invitees_of_each_campaign_it_deletes()
    {
        var (service, live) = ServiceWithLive();
        var owner = await _repo.CreateLinkedAsync("kc-owner", "olga", null, Ct);
        var first = await SeedCampaign(owner);
        var second = await SeedCampaign(owner);
        await using (var seed = pg.NewContext())
            await seed.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" IN ({first}, {second})""", Ct);
        var a = await PendingInviteeAsync(first, "kc-i1");
        var b = await PendingInviteeAsync(first, "kc-i2");
        var c = await PendingInviteeAsync(second, "kc-i3");

        (await service.CleanupArchivedCampaignsAsync(Ct)).Should().Be(2);

        live.Invites.Should().BeEquivalentTo([a, b, c]);
        live.Campaigns.Should().BeEquivalentTo([Msg(first, CampaignPart.Deleted), Msg(second, CampaignPart.Deleted)]);
    }

    [Fact]
    public async Task A_purge_that_is_not_due_reads_no_campaigns()
    {
        var factory = new HookedDbFactory(new TestDb(pg), _ => { });
        var (service, live) = ServiceWithLive(factory);
        var notDue = await SeedDeletedUser("kc-late", _clock.GetUtcNow().AddDays(1));
        await SeedCampaign(notDue);
        var before = factory.Calls;

        (await service.PurgeAsync(notDue, Ct)).Should().BeFalse();

        (factory.Calls - before).Should().Be(1, "only the locked-row check opens a context");
        live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_failed_campaign_read_is_logged_and_the_purge_still_completes()
    {
        // Context 1 is the purge's own; context 2 is the campaign read inside it.
        var factory = new HookedDbFactory(new TestDb(pg), n => { if (n == 2) throw new InvalidOperationException("boom"); });
        var (service, live) = ServiceWithLive(factory);
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        await SeedCampaign(purged);

        (await service.PurgeAsync(purged, Ct)).Should().BeTrue();

        live.LookupFailures.Should().ContainSingle();
        live.Campaigns.Should().Contain(m => m.Part == CampaignPart.Deleted, "what the purge itself did is still told");
    }

    private static (long, CampaignPart, long?) Msg(long campaign, CampaignPart part) => (campaign, part, null);

    [Fact]
    public async Task Purge_announces_each_campaign_the_user_belonged_to_after_the_commit()
    {
        var (service, live) = ServiceWithLive();
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var other = await _repo.CreateLinkedAsync("kc-o", "olga", null, Ct);
        var viewer = await _repo.CreateLinkedAsync("kc-v", "vic", null, Ct);
        var played = await SeedCampaign(other, (purged, CampaignRole.Player));
        var archived = await SeedCampaign(purged, (viewer, CampaignRole.Viewer));
        var deleted = await SeedCampaign(purged);

        (await service.PurgeAsync(purged, Ct)).Should().BeTrue();

        live.Campaigns.Should().BeEquivalentTo([
            Msg(played, CampaignPart.Members), Msg(played, CampaignPart.Party), Msg(played, CampaignPart.Bastions),
            Msg(archived, CampaignPart.Members), Msg(archived, CampaignPart.Party), Msg(archived, CampaignPart.Bastions),
            Msg(archived, CampaignPart.Settings),
            Msg(deleted, CampaignPart.Members), Msg(deleted, CampaignPart.Party), Msg(deleted, CampaignPart.Bastions),
            Msg(deleted, CampaignPart.Deleted),
        ]);
        live.Invites.Should().BeEmpty();
    }

    [Fact]
    public async Task Purge_removes_the_users_maps_from_other_campaigns_and_tells_them()
    {
        var (service, live) = ServiceWithLive();
        var purged = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        var other = await _repo.CreateLinkedAsync("kc-o", "olga", null, Ct);
        // The user left this campaign while it was archived, or was never in it: only the map ties them to it.
        var uses = await SeedCampaign(other);
        var without = await SeedCampaign(other);
        await using (var db = pg.NewContext())
        {
            var theirs = db.LibraryMaps.Add(Maps.MapWorld.NewRow(purged)).Entity;
            var kept = db.LibraryMaps.Add(Maps.MapWorld.NewRow(other)).Entity;
            await db.SaveChangesAsync(Ct);
            await Maps.MapWorld.LinkAsync(pg, uses, theirs.Id, addedBy: purged);
            await Maps.MapWorld.LinkAsync(pg, without, kept.Id, addedBy: other);
        }

        (await service.PurgeAsync(purged, Ct)).Should().BeTrue();

        await using var after = pg.NewContext();
        (await after.LibraryMaps.Select(m => m.UserId).ToListAsync(Ct)).Should().Equal(other);
        (await after.CampaignMaps.Select(l => l.CampaignId).ToListAsync(Ct)).Should().Equal(without);
        live.Campaigns.Should().Equal(Msg(uses, CampaignPart.Maps));
    }

    [Fact]
    public async Task A_refused_or_failed_purge_announces_nothing()
    {
        var (service, live) = ServiceWithLive();
        var notDue = await SeedDeletedUser("kc-late", _clock.GetUtcNow().AddDays(1));
        var failing = await SeedDeletedUser("kc-fail", _clock.GetUtcNow().AddDays(-1));
        var active = await _repo.CreateLinkedAsync("kc-act", "act", null, Ct);
        await SeedCampaign(notDue);
        await SeedCampaign(failing);
        await SeedCampaign(active);
        _kc.DeleteUserAsync("kc-fail", Arg.Any<CancellationToken>()).ThrowsAsync(new KeycloakAdminException("down"));

        (await service.PurgeAsync(notDue, Ct)).Should().BeFalse();
        (await service.PurgeAsync(failing, Ct)).Should().BeFalse();
        (await service.PurgeAsync(active, Ct)).Should().BeFalse();

        live.Campaigns.Should().BeEmpty();
        live.Invites.Should().BeEmpty();
    }

    [Fact]
    public async Task Cleanup_announces_Deleted_for_each_campaign_it_deleted_only()
    {
        var (service, live) = ServiceWithLive();
        var owner = await _repo.CreateLinkedAsync("kc-owner", "olga", null, Ct);
        var viewer = await _repo.CreateLinkedAsync("kc-v", "vic", null, Ct);
        var empty1 = await SeedCampaign(owner);
        var empty2 = await SeedCampaign(owner);
        var kept = await SeedCampaign(owner, (viewer, CampaignRole.Viewer));
        var liveCampaign = await SeedCampaign(owner);
        await using (var seed = pg.NewContext())
            await seed.Database.ExecuteSqlAsync(
                $"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" IN ({empty1}, {empty2}, {kept})""", Ct);

        (await service.CleanupArchivedCampaignsAsync(Ct)).Should().Be(2);

        live.Campaigns.Should().BeEquivalentTo([Msg(empty1, CampaignPart.Deleted), Msg(empty2, CampaignPart.Deleted)]);
        (await service.CleanupArchivedCampaignsAsync(Ct)).Should().Be(0);
        live.Campaigns.Should().HaveCount(2, "a second run deletes and announces nothing");
        await using var db = pg.NewContext();
        (await db.Campaigns.AnyAsync(x => x.Id == liveCampaign, Ct)).Should().BeTrue("a live campaign is never cleaned up");
        (await db.Campaigns.AnyAsync(x => x.Id == kept, Ct)).Should().BeTrue("it still has a member");
    }

    [Fact]
    public async Task Purge_refuses_a_user_that_is_not_deleted()
    {
        var active = await _repo.CreateLinkedAsync("kc-x", "xena", null, Ct);

        (await _svc.PurgeAsync(active, Ct)).Should().BeFalse();

        (await _repo.GetAsync(active, Ct)).Should().NotBeNull();
        await _kc.DidNotReceiveWithAnyArgs().DeleteUserAsync(default!, Ct);
    }

    [Fact]
    public async Task Purge_skips_user_restored_before_purge()
    {
        var a = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        await SeedRows(a);
        await using var db = pg.NewContext();
        await db.Users.Where(u => u.Id == a).ExecuteUpdateAsync(s => s.SetProperty(u => u.Status, UserStatus.Active), Ct);
        var before = await Counts(db, a);

        (await _svc.PurgeAsync(a, Ct)).Should().BeFalse();

        (await Counts(db, a)).Should().Equal(before);
        before.Should().OnlyContain(c => c > 0);
        await _kc.DidNotReceiveWithAnyArgs().DeleteUserAsync(default!, Ct);
    }

    [Fact]
    public async Task Purge_skips_user_whose_purge_date_is_in_the_future()
    {
        var a = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(1));
        await SeedRows(a);
        await using var db = pg.NewContext();
        var before = await Counts(db, a);

        (await _svc.PurgeAsync(a, Ct)).Should().BeFalse();

        (await Counts(db, a)).Should().Equal(before);
        (await _repo.GetAsync(a, Ct)).Should().NotBeNull();
        await _kc.DidNotReceiveWithAnyArgs().DeleteUserAsync(default!, Ct);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Keycloak_failure_keeps_all_local_rows_and_user_stays_deleted(bool adminException)
    {
        var a = await SeedDeletedUser("kc-a", _clock.GetUtcNow().AddDays(-1));
        await SeedRows(a);
        await using var db = pg.NewContext();
        var before = await Counts(db, a);
        Exception failure = adminException ? new KeycloakAdminException("down") : new InvalidOperationException("boom");
        _kc.DeleteUserAsync("kc-a", Arg.Any<CancellationToken>()).ThrowsAsync(failure);

        (await _svc.PurgeAsync(a, Ct)).Should().BeFalse();

        (await Counts(db, a)).Should().Equal(before);
        (await _repo.GetAsync(a, Ct))!.Status.Should().Be(UserStatus.Deleted);
        _log.Messages.Should().Contain(m => m.Contains("kc-a") && m.Contains(a.ToString()));
    }

    [Fact]
    public void Purge_covers_every_entity_with_UserId()
    {
        using var db = pg.NewContext();

        var all = db.Model.GetEntityTypes().Select(t => t.ClrType).ToList();
        var withUserId = db.Model.GetEntityTypes()
            .Where(t => t.FindProperty("UserId") is not null)
            .Select(t => t.ClrType)
            .ToList();

        withUserId.Should().NotBeEmpty();
        withUserId.Should().OnlyContain(t => UserPurgeService.CoveredEntityTypes.Contains(t),
            "a per-user table missing from the purge would leak data after the account is deleted");
        all.Should().OnlyContain(
            t => UserPurgeService.CoveredEntityTypes.Contains(t) || UserPurgeService.GlobalEntityTypes.Contains(t),
            "every entity must be classified as purged (CoveredEntityTypes) or holding no user data (GlobalEntityTypes)");
        UserPurgeService.CoveredEntityTypes.Overlaps(UserPurgeService.GlobalEntityTypes).Should().BeFalse();
    }

    [Fact]
    public async Task Worker_purges_only_due_users()
    {
        var due = await SeedDeletedUser("kc-due", _clock.GetUtcNow().AddDays(-1));
        var later = await SeedDeletedUser("kc-later", _clock.GetUtcNow().AddDays(30));
        var active = await _repo.CreateLinkedAsync("kc-active", "amy", null, Ct);
        var worker = new UserPurgeWorker(_repo, _svc, _clock, NullLogger<UserPurgeWorker>.Instance, TimeSpan.Zero);

        await worker.StartAsync(Ct);
        await WaitUntil(async () => await _repo.GetAsync(due, Ct) is null);
        await worker.StopAsync(Ct);

        (await _repo.GetAsync(later, Ct)).Should().NotBeNull();
        (await _repo.GetAsync(active, Ct)).Should().NotBeNull();
        await _kc.Received(1).DeleteUserAsync("kc-due", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Worker_runs_again_after_a_day()
    {
        var worker = new UserPurgeWorker(_repo, _svc, _clock, NullLogger<UserPurgeWorker>.Instance, TimeSpan.Zero);
        await worker.StartAsync(Ct);
        await WaitUntil(() => Task.FromResult(worker.Passes >= 1));
        var next = await SeedDeletedUser("kc-next", _clock.GetUtcNow().AddHours(1));

        _clock.Advance(TimeSpan.FromHours(24));
        await WaitUntil(async () => await _repo.GetAsync(next, Ct) is null);
        await worker.StopAsync(Ct);

        (await _repo.GetAsync(next, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task One_failure_does_not_stop_the_others()
    {
        var first = await SeedDeletedUser("kc-1", _clock.GetUtcNow().AddDays(-2));
        var second = await SeedDeletedUser("kc-2", _clock.GetUtcNow().AddDays(-1));
        _kc.DeleteUserAsync("kc-1", Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("boom"));
        var worker = new UserPurgeWorker(_repo, _svc, _clock, NullLogger<UserPurgeWorker>.Instance, TimeSpan.Zero);

        await worker.RunOnceAsync(Ct);

        (await _repo.GetAsync(first, Ct))!.Status.Should().Be(UserStatus.Deleted, "Keycloak failed, so it is retried next run");
        (await _repo.GetAsync(second, Ct)).Should().BeNull();
        await _kc.Received(1).DeleteUserAsync("kc-2", Arg.Any<CancellationToken>());
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        private readonly List<string> _messages = [];

        public IReadOnlyList<string> Messages
        {
            get { lock (_messages) return [.. _messages]; }
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            lock (_messages) _messages.Add(formatter(state, exception));
        }
    }

    private static async Task WaitUntil(Func<Task<bool>> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (!await condition())
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException("condition not met");
            await Task.Delay(50, TestContext.Current.CancellationToken);
        }
    }
}