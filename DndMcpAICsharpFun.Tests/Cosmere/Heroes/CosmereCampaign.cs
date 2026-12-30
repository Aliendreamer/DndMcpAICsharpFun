using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

internal static class CosmereCampaign
{
    /// <summary>A Cosmere campaign with an Owner, Co-DM, Player and Viewer member.</summary>
    public static async Task<long> SeedAsync(PostgresFixture pg, CosmereWorld world, int? era)
    {
        long id;
        using (pg.Session.RunAsUser(OwnerId))
        {
            id = await new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate)
                .CreateCosmereAsync(OwnerId, "Roads", "", new CosmereRules(world, era, []));
        }

        await pg.MemberAsync(id, CoDmId, CampaignRole.CoDm);
        await pg.MemberAsync(id, PlayerId, CampaignRole.Player);
        await pg.MemberAsync(id, ViewerId, CampaignRole.Viewer);
        return id;
    }
}