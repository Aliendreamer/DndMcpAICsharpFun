using DndMcpAICsharpFun.Domain;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>A hero's state as stored, read and set past row-level security.</summary>
public static class HeroStateTestData
{
    public static async Task<HeroState> HeroStateAsync(this PostgresFixture pg, long heroId)
    {
        await using var db = pg.NewContext();
        return await db.HeroStates.AsNoTracking()
            .SingleAsync(s => s.HeroId == heroId, TestContext.Current.CancellationToken);
    }

    public static async Task SetHeroHpAsync(this PostgresFixture pg, long heroId, int hp)
    {
        await using var db = pg.NewContext();
        await db.HeroStates.Where(s => s.HeroId == heroId)
            .ExecuteUpdateAsync(u => u.SetProperty(s => s.CurrentHp, hp), TestContext.Current.CancellationToken);
    }
}
