using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class CampaignMemberServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long InviteeId = 7;
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        foreach (var id in new[] { OwnerId, CoDmId, PlayerId, ViewerId, StrangerId, AdminId, InviteeId })
            db.Users.Add(new User(id, $"user{id}")
            {
                KeycloakSubject = $"sub-{id}", Email = $"user{id}@example.com", CreatedAt = DateTimeOffset.UtcNow,
            });
        await db.SaveChangesAsync(Ct);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private CampaignMemberService Service() => new(new TestDb(pg), pg.Gate);

    private async Task SetUserAsync(long id, Func<User, User> change)
    {
        await using var db = pg.NewContext();
        var user = await db.Users.SingleAsync(u => u.Id == id, Ct);
        db.Entry(user).CurrentValues.SetValues(change(user));
        await db.SaveChangesAsync(Ct);
    }

    private async Task<long> HeroInAsync(long campaign, long user)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, "Pip", DateTime.UtcNow) { UserId = user };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<CampaignMember?> RowAsync(long campaign, long user)
    {
        await using var db = pg.NewContext();
        return await db.CampaignMembers.AsNoTracking().SingleOrDefaultAsync(m => m.CampaignId == campaign && m.UserId == user, Ct);
    }

    [Fact]
    public async Task Invite_by_exact_email_case_insensitive()
    {
        var c = await pg.CampaignAsync(OwnerId);
        using (pg.Session.RunAsUser(OwnerId))
            (await Service().InviteAsync(c, OwnerId, "  USER7@Example.COM ", CampaignRole.Player, Ct)).Should().Be(InviteResult.Invited);

        var row = await RowAsync(c, InviteeId);
        row!.Status.Should().Be(MembershipStatus.Invited);
        row.Role.Should().Be(CampaignRole.Player);
    }

    [Fact]
    public async Task Invite_unknown_disabled_deleted_or_service_account_is_NoSuchAccount()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await SetUserAsync(CoDmId, u => u with { Status = UserStatus.Disabled });
        await SetUserAsync(PlayerId, u => u with { Status = UserStatus.Deleted });
        await SetUserAsync(ViewerId, u => u with { KeycloakSubject = null });

        using (pg.Session.RunAsUser(OwnerId))
        {
            var svc = Service();
            foreach (var email in new[] { "nobody@example.com", "user2@example.com", "user3@example.com", "user4@example.com", "user1@example.com" })
                (await svc.InviteAsync(c, OwnerId, email, CampaignRole.Player, Ct)).Should().Be(InviteResult.NoSuchAccount, email);
        }
    }

    [Fact]
    public async Task Invite_pending_again_updates_role()
    {
        var c = await pg.CampaignAsync(OwnerId);
        using (pg.Session.RunAsUser(OwnerId))
        {
            var svc = Service();
            (await svc.InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.Invited);
            (await svc.InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.CoDm, Ct)).Should().Be(InviteResult.RoleUpdated);
        }

        (await RowAsync(c, InviteeId))!.Role.Should().Be(CampaignRole.CoDm);
    }

    [Fact]
    public async Task Only_the_owner_invites_and_never_as_Owner_or_into_an_archived_campaign()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var archived = await pg.CampaignAsync(OwnerId, "Old", archivedAt: DateTime.UtcNow);

        using (pg.Session.RunAsUser(CoDmId))
            (await Service().InviteAsync(c, CoDmId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.NotAllowed);
        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Service().InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Owner, Ct)).Should().Be(InviteResult.NotAllowed);
            (await Service().InviteAsync(archived, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.NotAllowed);
        }

        (await RowAsync(c, InviteeId)).Should().BeNull();
    }

    [Fact]
    public async Task Accept_then_campaign_visible()
    {
        var c = await pg.CampaignAsync(OwnerId, "Secret");
        await pg.MemberAsync(c, InviteeId, CampaignRole.Player, MembershipStatus.Invited);

        using (pg.Session.RunAsUser(InviteeId))
        {
            var svc = Service();
            var pending = await svc.PendingAsync(InviteeId, Ct);
            pending.Should().ContainSingle().Which.Should().BeEquivalentTo(
                new { CampaignId = c, CampaignName = "Secret", OwnerUsername = "user1", Role = CampaignRole.Player, IsPublic = false });

            (await svc.RespondAsync(c, InviteeId, true, Ct)).Should().BeTrue();
            (await svc.PendingAsync(InviteeId, Ct)).Should().BeEmpty();
            (await pg.Gate.ForAsync(c, InviteeId, Ct))!.Role.Should().Be(CampaignRole.Player);
        }

        var row = await RowAsync(c, InviteeId);
        row!.Status.Should().Be(MembershipStatus.Accepted);
        row.RespondedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Decline_removes_row_and_can_reinvite()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, InviteeId, CampaignRole.Player, MembershipStatus.Invited);

        using (pg.Session.RunAsUser(InviteeId))
            (await Service().RespondAsync(c, InviteeId, false, Ct)).Should().BeTrue();
        (await RowAsync(c, InviteeId)).Should().BeNull();

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.Invited);
    }

    [Fact]
    public async Task Invitee_cannot_read_campaign_before_accepting()
    {
        var c = await pg.CampaignAsync(OwnerId, "Secret");
        await pg.MemberAsync(c, InviteeId, CampaignRole.Player, MembershipStatus.Invited);

        using (pg.Session.RunAsUser(InviteeId))
        {
            (await pg.Gate.ForAsync(c, InviteeId, Ct)).Should().BeNull("an invite alone gives no access");
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Campaigns.AnyAsync(x => x.Id == c, Ct)).Should().BeFalse();
        }
    }

    [Fact]
    public async Task Others_cannot_answer_someone_elses_invite()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, InviteeId, CampaignRole.Player, MembershipStatus.Invited);

        using (pg.Session.RunAsUser(StrangerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Database.SqlQuery<bool>($"SELECT app_respond_invite({c}, true) AS \"Value\"").SingleAsync(Ct)).Should().BeFalse();
        }

        (await RowAsync(c, InviteeId))!.Status.Should().Be(MembershipStatus.Invited);
    }

    [Fact]
    public async Task Member_cannot_promote_self()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);

        using (pg.Session.RunAsUser(PlayerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            var rows = await db.Database.ExecuteSqlAsync(
                $"UPDATE \"CampaignMembers\" SET \"Role\" = 'CoDm' WHERE \"CampaignId\" = {c} AND \"UserId\" = {PlayerId}", Ct);
            rows.Should().Be(0);
        }

        (await RowAsync(c, PlayerId))!.Role.Should().Be(CampaignRole.Player);
    }

    [Fact]
    public async Task Owner_cannot_change_rows_directly_only_through_the_functions()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);

        using (pg.Session.RunAsUser(OwnerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Database.ExecuteSqlAsync(
                $"UPDATE \"CampaignMembers\" SET \"Role\" = 'Owner' WHERE \"CampaignId\" = {c} AND \"UserId\" = {PlayerId}", Ct)).Should().Be(0);
            (await db.Database.ExecuteSqlAsync(
                $"DELETE FROM \"CampaignMembers\" WHERE \"CampaignId\" = {c} AND \"UserId\" = {PlayerId}", Ct)).Should().Be(0);
            (await Service().ChangeRoleAsync(c, OwnerId, PlayerId, CampaignRole.Owner, Ct)).Should().BeFalse();
        }

        (await RowAsync(c, PlayerId))!.Role.Should().Be(CampaignRole.Player);
    }

    [Fact]
    public async Task Owner_cannot_leave()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().LeaveAsync(c, OwnerId, Ct)).Should().BeFalse();

        (await RowAsync(c, OwnerId))!.Role.Should().Be(CampaignRole.Owner);
    }

    [Fact]
    public async Task Only_the_owner_removes_or_changes_roles()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);

        using (pg.Session.RunAsUser(CoDmId))
        {
            (await Service().RemoveAsync(c, CoDmId, PlayerId, Ct)).Should().BeFalse();
            (await Service().ChangeRoleAsync(c, CoDmId, PlayerId, CampaignRole.Viewer, Ct)).Should().BeFalse();
        }
        using (pg.Session.RunAsUser(PlayerId))
            (await Service().RemoveAsync(c, PlayerId, CoDmId, Ct)).Should().BeFalse();

        (await RowAsync(c, PlayerId))!.Role.Should().Be(CampaignRole.Player);
        (await RowAsync(c, CoDmId)).Should().NotBeNull();
    }

    [Fact]
    public async Task Remove_returns_hero_and_cleans_combatants_and_links()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroInAsync(c, PlayerId);
        var ownerHero = await HeroInAsync(c, OwnerId);
        long combat, playersBastion, ownersBastion;
        await using (var seed = pg.NewContext())
        {
            var fight = new DndMcpAICsharpFun.Features.Combat.Combat
            {
                CampaignId = c, UserId = OwnerId, Name = "Ambush", Status = CombatStatus.Active, CreatedAt = DateTime.UtcNow,
            };
            seed.Combats.Add(fight);
            var mine = new Bastion { UserId = PlayerId, Name = "Keep", CampaignId = c, CreatedAt = DateTime.UtcNow };
            var theirs = new Bastion { UserId = OwnerId, Name = "Hall", CampaignId = c, CreatedAt = DateTime.UtcNow };
            seed.Bastions.AddRange(mine, theirs);
            await seed.SaveChangesAsync(Ct);
            seed.Combatants.Add(new Combatant { CombatId = fight.Id, HeroId = hero, Name = "Pip", IsPlayer = true });
            // The player's hero in the owner's Bastion; the owner's hero in the player's Bastion.
            seed.BastionHeroes.AddRange(new BastionHero(theirs.Id, hero), new BastionHero(mine.Id, ownerHero));
            await seed.SaveChangesAsync(Ct);
            (combat, playersBastion, ownersBastion) = (fight.Id, mine.Id, theirs.Id);
        }

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().RemoveAsync(c, OwnerId, PlayerId, Ct)).Should().BeTrue();

        await using var db = pg.NewContext();
        (await RowAsync(c, PlayerId)).Should().BeNull();
        var pip = await db.Heroes.AsNoTracking().SingleAsync(h => h.Id == hero, Ct);
        pip.CampaignId.Should().BeNull();
        pip.UserId.Should().Be(PlayerId);
        (await db.Combatants.AnyAsync(x => x.CombatId == combat, Ct)).Should().BeFalse();
        (await db.BastionHeroes.AnyAsync(l => l.BastionId == ownersBastion, Ct)).Should().BeFalse("links from other members' Bastions go");
        (await db.BastionHeroes.AnyAsync(l => l.BastionId == playersBastion, Ct)).Should().BeFalse("links to heroes that are not theirs go");
        (await db.Bastions.AsNoTracking().SingleAsync(b => b.Id == playersBastion, Ct)).CampaignId.Should().BeNull();
        (await db.Bastions.AsNoTracking().SingleAsync(b => b.Id == ownersBastion, Ct)).CampaignId.Should().Be(c);
        (await db.Heroes.AsNoTracking().SingleAsync(h => h.Id == ownerHero, Ct)).CampaignId.Should().Be(c);
    }

    [Fact]
    public async Task A_member_can_leave_and_keeps_their_hero_as_practice()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroInAsync(c, PlayerId);

        using (pg.Session.RunAsUser(PlayerId))
            (await Service().LeaveAsync(c, PlayerId, Ct)).Should().BeTrue();

        (await RowAsync(c, PlayerId)).Should().BeNull();
        await using var db = pg.NewContext();
        (await db.Heroes.AsNoTracking().SingleAsync(h => h.Id == hero, Ct)).CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task Role_change_to_viewer_returns_hero()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroInAsync(c, PlayerId);

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().ChangeRoleAsync(c, OwnerId, PlayerId, CampaignRole.Viewer, Ct)).Should().BeTrue();

        (await RowAsync(c, PlayerId))!.Role.Should().Be(CampaignRole.Viewer);
        await using var db = pg.NewContext();
        (await db.Heroes.AsNoTracking().SingleAsync(h => h.Id == hero, Ct)).CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task Inviting_an_existing_member_is_a_role_change_that_returns_heroes_for_viewer()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroInAsync(c, PlayerId);

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().InviteAsync(c, OwnerId, "user3@example.com", CampaignRole.Viewer, Ct)).Should().Be(InviteResult.RoleUpdated);

        var row = await RowAsync(c, PlayerId);
        row!.Role.Should().Be(CampaignRole.Viewer);
        row.Status.Should().Be(MembershipStatus.Accepted);
        await using var db = pg.NewContext();
        (await db.Heroes.AsNoTracking().SingleAsync(h => h.Id == hero, Ct)).CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task Leave_archived_keeps_hero_inside()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        var hero = await HeroInAsync(c, PlayerId);

        using (pg.Session.RunAsUser(PlayerId))
            (await Service().LeaveAsync(c, PlayerId, Ct)).Should().BeTrue();

        (await RowAsync(c, PlayerId)).Should().BeNull();
        await using var db = pg.NewContext();
        (await db.Heroes.AsNoTracking().SingleAsync(h => h.Id == hero, Ct)).CampaignId.Should().Be(c);
    }

    [Fact]
    public async Task In_an_archived_campaign_the_owner_changes_nothing()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: true);

        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Service().RemoveAsync(c, OwnerId, PlayerId, Ct)).Should().BeFalse();
            (await Service().ChangeRoleAsync(c, OwnerId, PlayerId, CampaignRole.Viewer, Ct)).Should().BeFalse();
        }

        (await RowAsync(c, PlayerId))!.Role.Should().Be(CampaignRole.Player);
    }

    [Fact]
    public async Task List_hides_soft_deleted_members_and_restore_shows_them()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await SetUserAsync(PlayerId, u => u with { Status = UserStatus.Deleted });

        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Service().ListAsync(c, OwnerId, Ct)).Select(m => m.UserId).Should().BeEquivalentTo([OwnerId, CoDmId, ViewerId]);
            await SetUserAsync(PlayerId, u => u with { Status = UserStatus.Active, Username = "renamed" });
            var all = await Service().ListAsync(c, OwnerId, Ct);
            all.Should().HaveCount(4);
            all.Single(m => m.UserId == PlayerId).Username.Should().Be("renamed");
        }
    }

    [Fact]
    public async Task Player_lists_only_own_row()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);

        using (pg.Session.RunAsUser(PlayerId))
            (await Service().ListAsync(c, PlayerId, Ct)).Should().ContainSingle().Which.UserId.Should().Be(PlayerId);
    }

    [Fact]
    public async Task A_different_user_id_than_the_session_is_refused()
    {
        var c = await pg.CampaignAsync(OwnerId);

        using (pg.Session.RunAsUser(StrangerId))
            (await Service().InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.NotAllowed);
    }

    // ---- fix round 1 ----

    private async Task<bool> RawInsertMemberAsync(long asUser, long campaign, long member, string role)
    {
        using var _ = pg.Session.RunAsUser(asUser);
        await using var db = new TestDb(pg).CreateDbContext();
        try
        {
            await db.Database.ExecuteSqlAsync($"""
                INSERT INTO "CampaignMembers" ("CampaignId", "UserId", "Role", "Status", "InvitedAt")
                VALUES ({campaign}, {member}, {role}, 'Accepted', now())
                """, Ct);
            return true;
        }
        catch (Npgsql.PostgresException e) when (e.SqlState == Npgsql.PostgresErrorCodes.InsufficientPrivilege)
        {
            return false;
        }
    }

    [Fact]
    public async Task Raw_member_inserts_are_refused_except_the_creators_own_owner_row()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);

        // A stranger: an Owner row or any row, for themselves or someone else, into another's campaign.
        (await RawInsertMemberAsync(StrangerId, c, StrangerId, "Owner")).Should().BeFalse();
        (await RawInsertMemberAsync(StrangerId, c, StrangerId, "Player")).Should().BeFalse();
        (await RawInsertMemberAsync(StrangerId, c, InviteeId, "Owner")).Should().BeFalse();
        // A Co-DM and a Player into their own campaign.
        (await RawInsertMemberAsync(CoDmId, c, InviteeId, "Player")).Should().BeFalse();
        (await RawInsertMemberAsync(CoDmId, c, CoDmId, "Owner")).Should().BeFalse();
        (await RawInsertMemberAsync(PlayerId, c, InviteeId, "Player")).Should().BeFalse();
        (await RawInsertMemberAsync(PlayerId, c, PlayerId, "Owner")).Should().BeFalse();
        // Even the Owner cannot add members directly.
        (await RawInsertMemberAsync(OwnerId, c, InviteeId, "Player")).Should().BeFalse();

        await using (var check = pg.NewContext())
            (await check.CampaignMembers.CountAsync(m => m.CampaignId == c, Ct)).Should().Be(4);

        // The real creator path: a user creates a campaign, then its Owner row.
        long created;
        using (pg.Session.RunAsUser(InviteeId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            var campaign = new DndMcpAICsharpFun.Domain.Campaign(0, InviteeId, "Mine", "", DateTime.UtcNow, null, DndVersion.Edition2014, []);
            db.Campaigns.Add(campaign);
            await db.SaveChangesAsync(Ct);
            db.CampaignMembers.Add(new CampaignMember
            {
                CampaignId = campaign.Id, UserId = InviteeId, Role = CampaignRole.Owner,
                Status = MembershipStatus.Accepted, InvitedAt = DateTime.UtcNow, RespondedAt = DateTime.UtcNow,
            });
            await db.SaveChangesAsync(Ct);
            created = campaign.Id;
        }

        (await RowAsync(created, InviteeId))!.Role.Should().Be(CampaignRole.Owner);
    }

    [Fact]
    public async Task An_invite_to_an_archived_campaign_is_not_listed()
    {
        var live = await pg.CampaignAsync(OwnerId, "Live");
        var old = await pg.CampaignAsync(OwnerId, "Old", archivedAt: DateTime.UtcNow);
        await pg.MemberAsync(live, InviteeId, CampaignRole.Player, MembershipStatus.Invited);
        await pg.MemberAsync(old, InviteeId, CampaignRole.Player, MembershipStatus.Invited);

        using (pg.Session.RunAsUser(InviteeId))
            (await Service().PendingAsync(InviteeId, Ct)).Should().ContainSingle().Which.CampaignId.Should().Be(live);
    }

    [Fact]
    public async Task Inviting_yourself_is_NoSuchAccount()
    {
        var c = await pg.CampaignAsync(OwnerId);

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().InviteAsync(c, OwnerId, "user1@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.NoSuchAccount);
    }

    [Fact]
    public async Task An_email_shared_by_two_active_accounts_is_NoSuchAccount()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await SetUserAsync(CoDmId, u => u with { Email = "user7@example.com" });

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.NoSuchAccount);
    }

    [Fact]
    public async Task Two_simultaneous_invites_of_the_same_person_do_not_clash()
    {
        var c = await pg.CampaignAsync(OwnerId);

        InviteResult[] results;
        using (pg.Session.RunAsUser(OwnerId))
        {
            var svc = Service();
            results = await Task.WhenAll(
                svc.InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct),
                svc.InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.CoDm, Ct));
        }

        results.Should().BeEquivalentTo([InviteResult.Invited, InviteResult.RoleUpdated]);
        await using var db = pg.NewContext();
        (await db.CampaignMembers.CountAsync(m => m.CampaignId == c && m.UserId == InviteeId, Ct)).Should().Be(1);
    }

    private async Task BackdateAttemptsAsync(long user, int count, TimeSpan age)
    {
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "InviteAttempts" ("UserId", "AttemptedAt")
            SELECT {user}, now() - {age} FROM generate_series(1, {count})
            """, Ct);
    }

    [Fact]
    public async Task The_21st_invite_attempt_in_an_hour_is_refused_even_for_misses()
    {
        var c = await pg.CampaignAsync(OwnerId);

        using (pg.Session.RunAsUser(OwnerId))
        {
            var svc = Service();
            for (var i = 0; i < 20; i++)
                (await svc.InviteAsync(c, OwnerId, $"nobody{i}@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.NoSuchAccount);

            (await svc.InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.TooManyAttempts);
        }

        (await RowAsync(c, InviteeId)).Should().BeNull();
    }

    [Fact]
    public async Task Attempts_older_than_an_hour_do_not_count()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await BackdateAttemptsAsync(OwnerId, 20, TimeSpan.FromMinutes(61));

        using (pg.Session.RunAsUser(OwnerId))
            (await Service().InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.Invited);
    }

    [Fact]
    public async Task Refused_callers_do_not_use_up_attempts_and_the_runtime_role_cannot_read_them()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);

        using (pg.Session.RunAsUser(PlayerId))
            for (var i = 0; i < 25; i++)
                (await Service().InviteAsync(c, PlayerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.NotAllowed);

        using (pg.Session.RunAsUser(OwnerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            var act = async () => await db.Database.SqlQuery<long>($"SELECT count(*) AS \"Value\" FROM \"InviteAttempts\"").SingleAsync(Ct);
            (await act.Should().ThrowAsync<Npgsql.PostgresException>()).Which.SqlState.Should().Be(Npgsql.PostgresErrorCodes.InsufficientPrivilege);
        }

        await using var owner = pg.NewContext();
        (await owner.Database.SqlQuery<long>($"SELECT count(*) AS \"Value\" FROM \"InviteAttempts\"").SingleAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public async Task Deleting_a_user_deletes_their_attempts()
    {
        await BackdateAttemptsAsync(InviteeId, 3, TimeSpan.FromMinutes(5));

        await using var db = pg.NewContext();
        await db.Users.Where(u => u.Id == InviteeId).ExecuteDeleteAsync(Ct);

        (await db.Database.SqlQuery<long>($"SELECT count(*) AS \"Value\" FROM \"InviteAttempts\"").SingleAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public void Every_invite_result_has_a_message_and_the_cap_message_is_the_agreed_text()
    {
        foreach (var result in Enum.GetValues<InviteResult>())
            CampaignMemberService.Describe(result).Should().NotBeNullOrWhiteSpace();
        CampaignMemberService.Describe(InviteResult.TooManyAttempts).Should().Be("Too many invites in the last hour — try again later.");
    }
}