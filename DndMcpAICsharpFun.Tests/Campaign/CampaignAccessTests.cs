using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class CampaignAccessTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private CampaignAccess Gate() => new(new TestDb(pg), pg.Session, NullLogger<CampaignAccess>.Instance);

    [Fact]
    public async Task Gate_matches_oracle()
    {
        using var scope = new AssertionScope();
        foreach (var isPublic in new[] { false, true })
        foreach (var archived in new[] { false, true })
        {
            var c = await SeedCampaignAsync(pg, isPublic, archived);
            foreach (var who in Enum.GetValues<AccessViewer>())
            {
                var row = $"for {who} public={isPublic} archived={archived}";
                var viewer = ViewerOf(who, isPublic);

                using var _ = pg.Session.RunAsUser(UserOf(who), isAdmin: who == AccessViewer.Admin);
                var info = await Gate().ForAsync(c, UserOf(who), Ct);

                var visible = CampaignPermissions.Allows(viewer, CampaignTable.Campaign, CampaignAction.Read, RowOwner.CampaignOwner, archived);
                if (!visible)
                {
                    info.Should().BeNull($"it is hidden {row}");
                    continue;
                }

                info.Should().NotBeNull($"it is seen {row}");
                if (info is null) continue;
                info.CanSee.Should().BeTrue(row);
                info.Role.Should().Be(viewer.Role, row);
                info.IsAdmin.Should().Be(who == AccessViewer.Admin, row);
                info.IsArchived.Should().Be(archived, row);
                info.IsFrozen.Should().Be(archived, row);
                info.IsPublic.Should().Be(isPublic, row);
                info.OwnerUserId.Should().Be(OwnerId, row);

                foreach (var table in Enum.GetValues<CampaignTable>())
                foreach (var owner in Enum.GetValues<RowOwner>())
                    info.CanEdit(table, owner).Should().Be(
                        CampaignPermissions.Allows(viewer, table, CampaignAction.Change, owner, archived),
                        $"{table} {owner} {row}");

                info.CanUseInChat.Should().Be(viewer.Role is CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player, row);
                info.CanRunSessionPrep.Should().Be(viewer.Role is CampaignRole.Owner or CampaignRole.CoDm, row);
            }
        }
    }

    [Fact]
    public async Task A_missing_campaign_or_snapshot_is_not_found()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Gate().ForAsync(9999, OwnerId, Ct)).Should().BeNull();
        (await Gate().CanUseHeroSnapshotAsync(99999, OwnerId, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task An_invite_gives_nothing_on_private_and_only_a_viewer_on_public()
    {
        var hidden = await pg.CampaignAsync(OwnerId, "Private");
        await pg.MemberAsync(hidden, StrangerId, CampaignRole.Player, MembershipStatus.Invited);
        var open = await pg.CampaignAsync(OwnerId, "Public", isPublic: true);
        await pg.MemberAsync(open, StrangerId, CampaignRole.Player, MembershipStatus.Invited);

        using var _ = pg.Session.RunAsUser(StrangerId);
        (await Gate().ForAsync(hidden, StrangerId, Ct)).Should().BeNull();
        (await Gate().ForAsync(open, StrangerId, Ct))!.Role.Should().Be(CampaignRole.Viewer);
    }

    [Fact]
    public async Task Removed_member_loses_access_immediately()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var gate = Gate();
        using var _ = pg.Session.RunAsUser(PlayerId);
        (await gate.ForAsync(c, PlayerId, Ct)).Should().NotBeNull();

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == PlayerId).ExecuteDeleteAsync(Ct);

        (await gate.ForAsync(c, PlayerId, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task Snapshot_rule()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var playerSnapshot = await SeedSnapshotAsync(c, PlayerId);

        async Task<bool> As(long user)
        {
            using var _ = pg.Session.RunAsUser(user);
            return await Gate().CanUseHeroSnapshotAsync(playerSnapshot, user, Ct);
        }

        (await As(PlayerId)).Should().BeTrue("own snapshot");
        (await As(OwnerId)).Should().BeTrue("Owner");
        (await As(CoDmId)).Should().BeTrue("Co-DM");
        (await As(ViewerId)).Should().BeFalse("Viewer");
        (await As(StrangerId)).Should().BeFalse("stranger");
    }

    [Fact]
    public async Task A_session_asking_about_another_user_gets_not_found_or_false()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var snapshot = await SeedSnapshotAsync(c, PlayerId);
        var ownerSnapshot = await SeedSnapshotAsync(c, OwnerId);

        using (pg.Session.RunAsUser(PlayerId))
            (await Gate().CanUseHeroSnapshotAsync(ownerSnapshot, PlayerId, Ct)).Should().BeFalse("another player's snapshot");

        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            (await Gate().ForAsync(c, PlayerId, Ct)).Should().BeNull();

        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Gate().ForAsync(c, PlayerId, Ct)).Should().BeNull();
        (await Gate().CanUseHeroSnapshotAsync(snapshot, PlayerId, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task No_session_scope_gets_not_found()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var snapshot = await SeedSnapshotAsync(c, PlayerId);
        (await Gate().ForAsync(c, OwnerId, Ct)).Should().BeNull();
        (await Gate().CanUseHeroSnapshotAsync(snapshot, PlayerId, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task Practice_hero_snapshot_is_usable_only_by_its_owner()
    {
        var snapshot = await SeedSnapshotAsync(null, PlayerId);
        using (pg.Session.RunAsUser(PlayerId))
            (await Gate().CanUseHeroSnapshotAsync(snapshot, PlayerId, Ct)).Should().BeTrue();
        using (pg.Session.RunAsUser(OwnerId))
            (await Gate().CanUseHeroSnapshotAsync(snapshot, OwnerId, Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task Admin_who_is_a_member_gets_the_member_role()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var _ = pg.Session.RunAsUser(PlayerId, isAdmin: true);
        var info = await Gate().ForAsync(c, PlayerId, Ct);
        info!.Role.Should().Be(CampaignRole.Player);
        info.IsAdmin.Should().BeTrue();
    }

    private async Task<long> SeedSnapshotAsync(long? campaignId, long userId)
    {
        var now = TimeProvider.System.GetUtcNow().UtcDateTime;
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, $"Hero {userId}", now) { UserId = userId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var snapshot = new HeroSnapshot(0, hero.Id, 0, "Created", 1, now, new CharacterSheet());
        db.HeroSnapshots.Add(snapshot);
        await db.SaveChangesAsync(Ct);
        return snapshot.Id;
    }
}