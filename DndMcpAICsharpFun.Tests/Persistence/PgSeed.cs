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