using Akka.Actor;
using Akka.Hosting;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>A hero's hit points in the running fight. <paramref name="MaxHalved"/>: the maximum is the one exhaustion
/// halved, not one the DM typed.</summary>
public sealed record FightHp(int Current, int Max, int Temp = 0, bool MaxHalved = false)
{
    /// <summary>The conditions the fighter has now.</summary>
    public IReadOnlyList<Condition> Conditions { get; init; } = [];
}

/// <summary>
/// The hit points of a campaign's heroes in its running fight, for the pages that show a hero: the hero's own row follows
/// only when the fight ends.
/// </summary>
public interface IFightHeroHp
{
    /// <summary>By hero id, as this user may see them. Never throws: empty without a fight or when it does not answer.</summary>
    Task<IReadOnlyDictionary<long, FightHp>> ReadAsync(long campaignId, long userId);
}

/// <summary>Whether exhaustion halves a hero's maximum now. No number: the fight works it out from the maximum the hero
/// joined with. <paramref name="SavedAt"/> gives the order of two steps.</summary>
public sealed record HeroMaxChange(bool Halved, DateTime SavedAt);

/// <summary>Tells the running fight that a hero's exhaustion halves its hit point maximum, or no longer does.</summary>
public interface IFightHeroMax
{
    /// <summary>The hero's fighter follows. Nothing happens without a fight, when the hero is not in it, when the DM typed
    /// its fighter's maximum, or when a later change arrived first. Never throws: what was saved stays saved. False when
    /// the fight did not answer, so it may still hold the old maximum.</summary>
    Task<bool> FollowAsync(long campaignId, long heroId, HeroMaxChange change);
}

/// <summary>Asks the table actors alone, so the state's repository can use it without a cycle.</summary>
public sealed partial class FightHeroMax(
    IRequiredActor<TablesActor> tables, ILogger<FightHeroMax> logger, FightTimings? timings = null) : IFightHeroMax
{
    public async Task<bool> FollowAsync(long campaignId, long heroId, HeroMaxChange change)
    {
        try
        {
            var actor = await tables.GetAsync();
            await actor.Ask<FightReply>(
                new FollowHeroMaxHp(campaignId, heroId, change),
                timings?.RequestTimeout ?? FightService.DefaultTimeout);
            return true;
        }
        catch (Exception)
        {
            // Only ids: the exception behind it can name what the fight holds.
            LogNotFollowed(logger, heroId, campaignId);
            return false;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "The fight of campaign {CampaignId} was not told the new maximum of hero {HeroId}")]
    private static partial void LogNotFollowed(ILogger logger, long heroId, long campaignId);
}

public sealed partial class FightHeroHp(FightService fights, ILogger<FightHeroHp> logger) : IFightHeroHp
{
    public static IReadOnlyDictionary<long, FightHp> None { get; } = new Dictionary<long, FightHp>();

    public async Task<IReadOnlyDictionary<long, FightHp>> ReadAsync(long campaignId, long userId)
    {
        try
        {
            return await fights.HeroHpAsync(campaignId, userId);
        }
        catch (Exception e) when (e is TimeoutException or InvalidOperationException)
        {
            // Only the id: the exception behind it can name what the fight holds.
            LogUnread(logger, campaignId);
            return None;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The hit points in the fight of campaign {CampaignId} could not be read")]
    private static partial void LogUnread(ILogger logger, long campaignId);
}