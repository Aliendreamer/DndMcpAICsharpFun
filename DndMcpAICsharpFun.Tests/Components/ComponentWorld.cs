using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>Heroes and sheets for the component tests, written on the owner login (row-level security does not apply).</summary>
public static class ComponentWorld
{
    public static CharacterSheet PlainSheet()
    {
        var sheet = new CharacterSheet { Strength = 10, Dexterity = 10, Constitution = 10, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        sheet.SetSingleClass("Rogue", "", 5);
        return sheet;
    }

    public static CharacterSheet PaladinSheet()
    {
        var sheet = PlainSheet();
        sheet.Charisma = 16;
        sheet.Features.Add(new CharacterFeature { Name = "Aura of Protection" });
        return sheet;
    }

    /// <summary>A hero of the user in the campaign; with a sheet it gets a first snapshot, without one it has none.</summary>
    public static async Task<long> HeroAsync(PostgresFixture pg, long campaignId, long userId, string name, CharacterSheet? sheet)
    {
        var ct = TestContext.Current.CancellationToken;
        var owner = await pg.FreePlayerAsync(campaignId, userId);
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, name, DateTime.UtcNow) { UserId = owner };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(ct);
        if (sheet is not null)
        {
            db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 1, DateTime.UtcNow, sheet));
            await db.SaveChangesAsync(ct);
        }
        return hero.Id;
    }
}
