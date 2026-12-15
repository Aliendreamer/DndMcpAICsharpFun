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
}