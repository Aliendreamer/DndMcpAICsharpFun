using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Sessions;

/// <summary>
/// Around a save that can put heroes into the session: the heroes it brought in, and only those, are passed to the
/// running fight. Read as the caller of the save, before and after it.
/// </summary>
internal sealed class LateHeroes(IDbContextFactory<AppDbContext> dbf, IFightLateHeroes? fights)
{
    public async Task<T> TellAsync<T>(long campaignId, Func<Task<T>> save, CancellationToken ct)
    {
        if (fights is null) return await save();

        var before = await ReadAsync(campaignId, ct);
        var result = await save();

        IReadOnlySet<long>? after;
        try
        {
            // The save is committed: the caller going away changes nothing about that.
            after = await ReadAsync(campaignId, CancellationToken.None);
        }
        catch (Exception)
        {
            // The join stands; the DM has "+ Party".
            return result;
        }

        if (after is null) return result;
        var came = after.Where(id => before?.Contains(id) != true).ToList();
        if (came.Count > 0) await fights.AddAsync(campaignId, came);
        return result;
    }

    private async Task<IReadOnlySet<long>?> ReadAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await AttendanceRepository.HeroIdsAsync(db, campaignId, ct);
    }
}