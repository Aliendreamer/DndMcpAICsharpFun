using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Bastions;

/// <summary>Writes play state straight into a Bastion row (the planner save never writes it).</summary>
internal static class BastionSeed
{
    public static async Task PlayStateAsync(
        PostgresFixture pg, long bastionId, IEnumerable<StoreItem>? stores = null, int? gold = null, int? day = null)
    {
        await using var db = pg.NewContext();
        var row = await db.Bastions.SingleAsync(b => b.Id == bastionId, TestContext.Current.CancellationToken);
        if (stores is not null) row.Stores = [.. stores];
        if (gold is { } g) row.StoreGold = g;
        if (day is { } d) row.Day = d;
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
    }
}
