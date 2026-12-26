using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>A hero's current state, read and changed; what the hero page and the Game table share.</summary>
public interface IHeroNowSource
{
    /// <summary>The hero's hit points (the fight's own while it is in one), slots, Hit Dice and exhaustion. Null: hidden or gone.</summary>
    Task<HeroNowRead?> NowAsync(long heroId, long userId, CancellationToken ct);
    Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct);
    /// <summary>A spell's book entry; null when the books have none.</summary>
    Task<SpellInfo?> SpellAsync(string name, DndVersion edition, CancellationToken ct);
    /// <summary>A fight of the campaign is running with heroes in it: nobody is marked then.</summary>
    Task<bool> FightRunsAsync(long campaignId, long userId);
    /// <summary>For the Owner and Co-DMs: marks a hero of the campaign dead or alive.</summary>
    Task<HeroChangeResult> MarkAsync(long campaignId, long heroId, bool alive, CancellationToken ct);
}

public class HeroNowSource(
    HeroStateRepository states, IFightHeroHp fightHp, HeroPlaceRepository places, ISpellInfoService spells)
    : IHeroNowSource
{
    public Task<SpellInfo?> SpellAsync(string name, DndVersion edition, CancellationToken ct) =>
        spells.GetAsync(name, edition, ct);

    // The base's own copies: a derived source passes the same objects on.
    private readonly IFightHeroHp _fightHp = fightHp;

    public async Task<bool> FightRunsAsync(long campaignId, long userId) =>
        (await _fightHp.ReadAsync(campaignId, userId)).Count > 0;

    public Task<HeroChangeResult> MarkAsync(long campaignId, long heroId, bool alive, CancellationToken ct) =>
        places.MarkAsync(campaignId, heroId, alive, ct);

    public async Task<HeroNowRead?> NowAsync(long heroId, long userId, CancellationToken ct)
    {
        var read = await states.ReadAsync(heroId, ct);
        if (read is not { InFight: true, CampaignId: { } campaignId }) return read;

        return (await _fightHp.ReadAsync(campaignId, userId)).TryGetValue(heroId, out var hp)
            ? read with
            {
                Now = read.Now with
                {
                    CurrentHp = hp.Current,
                    MaxHp = hp.Max,
                    TempHp = hp.Temp,
                    Conditions = hp.Conditions,
                },
                HpFromFight = true,
                FightMaxHalved = hp.MaxHalved,
            }
            : read;
    }

    public Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct) =>
        states.StepAsync(heroId, step, ct);
}