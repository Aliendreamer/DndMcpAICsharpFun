namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>A hero's hit points in the running fight.</summary>
public sealed record FightHp(int Current, int Max, int Temp = 0);

/// <summary>
/// The hit points of a campaign's heroes in its running fight, for the pages that show a hero: the hero's own row follows
/// only when the fight ends.
/// </summary>
public interface IFightHeroHp
{
    /// <summary>By hero id, as this user may see them. Never throws: empty without a fight or when it does not answer.</summary>
    Task<IReadOnlyDictionary<long, FightHp>> ReadAsync(long campaignId, long userId);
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
