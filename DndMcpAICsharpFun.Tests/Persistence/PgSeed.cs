using DndMcpAICsharpFun.Domain;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>Arrange helpers that write as the owner login (row-level security does not apply), for tests that act as other users.</summary>
public static class PgSeed
{
    /// <summary>A campaign with its accepted Owner row.</summary>
    public static async Task<long> CampaignAsync(
        this PostgresFixture pg, long ownerId, string name = "Seeded", DndVersion edition = DndVersion.Edition2014,
        bool isPublic = false, DateTime? archivedAt = null)
    {
        await using var db = pg.NewContext();
        var now = TimeProvider.System.GetUtcNow().UtcDateTime;
        var campaign = new DndMcpAICsharpFun.Domain.Campaign(0, ownerId, name, "", now, null, edition, [])
        {
            IsPublic = isPublic,
            ArchivedAt = archivedAt,
        };
        db.Campaigns.Add(campaign);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.CampaignMembers.Add(new CampaignMember
        {
            CampaignId = campaign.Id,
            UserId = ownerId,
            Role = CampaignRole.Owner,
            Status = MembershipStatus.Accepted,
            InvitedAt = now,
            RespondedAt = now,
        });
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return campaign.Id;
    }

    /// <summary>Adds a member row (accepted unless stated).</summary>
    private static long _extra = 90_000;

    /// <summary>A further active hero of the campaign, of a player of its own, with a blank first version.</summary>
    public static async Task<long> ExtraHeroAsync(
        this PostgresFixture pg, long campaignId, string name, CharacterSheet? sheet = null)
    {
        await using var db = pg.NewContext();
        var ct = TestContext.Current.CancellationToken;
        var owner = await db.Campaigns.Where(c => c.Id == campaignId).Select(c => c.UserId).SingleAsync(ct);
        var hero = new Hero(0, campaignId, name, DateTime.UtcNow) { UserId = await pg.FreePlayerAsync(campaignId, owner) };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", sheet?.Classes.Sum(c => c.Level) ?? 0,
            DateTime.UtcNow, sheet ?? new CharacterSheet()));
        await db.SaveChangesAsync(ct);
        return hero.Id;
    }

    /// <summary>Who a further hero of the campaign goes to: <paramref name="player"/> while they have no active one there,
    /// else a new player member, since a person has one active hero per campaign.</summary>
    public static async Task<long> FreePlayerAsync(this PostgresFixture pg, long campaignId, long player)
    {
        await using var db = pg.NewContext();
        var ct = TestContext.Current.CancellationToken;
        if (!await db.Heroes.AnyAsync(
                h => h.CampaignId == campaignId && h.UserId == player && h.Standing == HeroStanding.Active, ct))
            return player;

        // Far from the ids the tests give their own users.
        var id = Interlocked.Increment(ref _extra);
        var user = new User(id, $"extra{id}") { CreatedAt = DateTimeOffset.UtcNow };
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        await pg.MemberAsync(campaignId, user.Id, CampaignRole.Player);
        return user.Id;
    }

    public static async Task MemberAsync(
        this PostgresFixture pg, long campaignId, long userId, CampaignRole role,
        MembershipStatus status = MembershipStatus.Accepted)
    {
        await using var db = pg.NewContext();
        var now = TimeProvider.System.GetUtcNow().UtcDateTime;
        db.CampaignMembers.Add(new CampaignMember
        {
            CampaignId = campaignId,
            UserId = userId,
            Role = role,
            Status = status,
            InvitedAt = now,
            RespondedAt = status == MembershipStatus.Accepted ? now : null,
        });
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
    }
}