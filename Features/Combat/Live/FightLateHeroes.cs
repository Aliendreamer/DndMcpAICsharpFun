using Akka.Actor;
using Akka.Hosting;

using DndMcpAICsharpFun.Features.Cosmere.Fights;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>Tells the running fight that heroes came into the session.</summary>
public interface IFightLateHeroes
{
    /// <summary>They join the campaign's running fight. Nothing happens without one, or for a hero already in it or no
    /// longer in the session. Never throws: what was saved stays saved.</summary>
    Task AddAsync(long campaignId, IReadOnlyCollection<long> heroIds);
}

/// <summary>Asks the table actors alone, so the attendance and session repositories can use it without a cycle.</summary>
public sealed partial class FightLateHeroes(
    IRequiredActor<TablesActor> tables, ILogger<FightLateHeroes> logger, FightTimings? timings = null,
    CosmereLateHeroes? cosmere = null) : IFightLateHeroes
{
    public async Task AddAsync(long campaignId, IReadOnlyCollection<long> heroIds)
    {
        if (heroIds.Count == 0) return;
        // A campaign has one game, so only one of the two has a fight to add to.
        if (cosmere is not null) await cosmere.AddAsync(campaignId, heroIds);
        try
        {
            var actor = await tables.GetAsync();
            await actor.Ask<FightReply>(
                new AddSessionHeroes(campaignId, [.. heroIds]),
                timings?.RequestTimeout ?? FightService.DefaultTimeout);
        }
        catch (Exception)
        {
            // Only the id: the exception behind it can name what the fight holds.
            LogNotAdded(logger, campaignId);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "The fight of campaign {CampaignId} was not told who came into the session")]
    private static partial void LogNotAdded(ILogger logger, long campaignId);
}