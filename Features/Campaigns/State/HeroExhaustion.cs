using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>The heroes' exhaustion for the fight panels. The level lives on the hero's state alone, never in the fight.</summary>
public interface IHeroExhaustion
{
    /// <summary>By hero id, as the current user may read them; only levels above 0. Never throws: a failed read is empty.</summary>
    Task<IReadOnlyDictionary<long, int>> ReadAsync(IReadOnlyCollection<long> heroIds);
}

public sealed partial class HeroExhaustionReader(IDbContextFactory<AppDbContext> dbf, ILogger<HeroExhaustionReader> logger)
    : IHeroExhaustion
{
    private static readonly IReadOnlyDictionary<long, int> None = new Dictionary<long, int>();

    public async Task<IReadOnlyDictionary<long, int>> ReadAsync(IReadOnlyCollection<long> heroIds)
    {
        if (heroIds.Count == 0) return None;
        try
        {
            await using var db = await dbf.CreateDbContextAsync();
            return await db.HeroStates.AsNoTracking()
                .Where(s => heroIds.Contains(s.HeroId) && s.Exhaustion > 0)
                .ToDictionaryAsync(s => s.HeroId, s => s.Exhaustion);
        }
        catch (Exception e)
        {
            // Only the kind: the panel shows the fight without levels.
            LogUnread(logger, e.GetType().Name);
            return None;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The heroes' exhaustion could not be read ({Kind})")]
    private static partial void LogUnread(ILogger logger, string kind);
}
