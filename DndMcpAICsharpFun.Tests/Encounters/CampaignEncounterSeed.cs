using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Encounters;

/// <summary>Encounters and fights of them, written on the owner login (no row-level security).</summary>
internal static class CampaignEncounterSeed
{
    public static EncounterMonster Goblins(int count = 4) => new("goblin", "Goblin", count, 0.25, 50, 2, 7, "2d6", 15);

    public static EncounterMonster Ogre(int count = 1) => new("ogre", "Ogre", count, 2, 450, -1, 59, "7d10+21", 11);

    public static async Task<long> EncounterAsync(
        this PostgresFixture pg, long campaignId, string name = "Bridge ambush", params EncounterMonster[] monsters)
    {
        await using var db = pg.NewContext();
        var row = new CampaignEncounter
        {
            CampaignId = campaignId,
            Name = name,
            Edition = DndVersion.Edition2014,
            Monsters = [.. monsters.Length == 0 ? [Goblins(), Ogre()] : monsters],
            PartyLevels = [3, 3, 3],
            AddedAt = TimeProvider.System.GetUtcNow().UtcDateTime,
        };
        db.CampaignEncounters.Add(row);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return row.Id;
    }

    public static async Task<long> FightOfAsync(
        this PostgresFixture pg, long campaignId, long? encounterId, CombatStatus status = CombatStatus.Ended,
        bool defeated = false)
    {
        await using var db = pg.NewContext();
        var now = TimeProvider.System.GetUtcNow().UtcDateTime;
        var row = new global::DndMcpAICsharpFun.Features.Combat.Combat
        {
            CampaignId = campaignId,
            UserId = 1,
            Name = "Fight",
            Edition = DndVersion.Edition2014,
            Status = status,
            CreatedAt = now,
            EndedAt = status == CombatStatus.Ended ? now : null,
            CampaignEncounterId = encounterId,
            Defeated = defeated,
        };
        db.Combats.Add(row);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return row.Id;
    }
}
