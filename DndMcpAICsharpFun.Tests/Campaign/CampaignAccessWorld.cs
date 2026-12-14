using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Campaign;

public enum AccessViewer { Owner, CoDm, Player, ViewerMember, NonMember, Admin }

/// <summary>The viewers, their user ids and the oracle viewer each one is, shared by the gate tests.</summary>
public static class CampaignAccessWorld
{
    public const long OwnerId = 1, CoDmId = 2, PlayerId = 3, ViewerId = 4, StrangerId = 5, AdminId = 6;

    public static long UserOf(AccessViewer w) => w switch
    {
        AccessViewer.Owner => OwnerId,
        AccessViewer.CoDm => CoDmId,
        AccessViewer.Player => PlayerId,
        AccessViewer.ViewerMember => ViewerId,
        AccessViewer.NonMember => StrangerId,
        _ => AdminId,
    };

    /// <summary>The viewer the oracle should be asked about: a non-member of a public campaign is a Viewer.</summary>
    public static CampaignViewer ViewerOf(AccessViewer w, bool isPublic) => w switch
    {
        AccessViewer.Owner => new(CampaignRole.Owner, false),
        AccessViewer.CoDm => new(CampaignRole.CoDm, false),
        AccessViewer.Player => new(CampaignRole.Player, false),
        AccessViewer.ViewerMember => new(CampaignRole.Viewer, false),
        AccessViewer.NonMember => new(isPublic ? CampaignRole.Viewer : null, false),
        _ => new(isPublic ? CampaignRole.Viewer : null, true),
    };

    public static TheoryData<AccessViewer, bool, bool> Coordinates()
    {
        var data = new TheoryData<AccessViewer, bool, bool>();
        foreach (var who in Enum.GetValues<AccessViewer>())
            foreach (var isPublic in new[] { false, true })
                foreach (var archived in new[] { false, true })
                    data.Add(who, isPublic, archived);
        return data;
    }

    /// <summary>One campaign with an Owner, Co-DM, Player and Viewer member.</summary>
    public static async Task<long> SeedCampaignAsync(PostgresFixture pg, bool isPublic, bool archived)
    {
        var now = TimeProvider.System.GetUtcNow().UtcDateTime;
        var c = await pg.CampaignAsync(OwnerId, "World", isPublic: isPublic, archivedAt: archived ? now : null);
        await pg.MemberAsync(c, CoDmId, CampaignRole.CoDm);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        await pg.MemberAsync(c, ViewerId, CampaignRole.Viewer);
        return c;
    }
}