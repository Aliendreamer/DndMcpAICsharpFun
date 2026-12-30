namespace DndMcpAICsharpFun.Domain;

/// <summary>One version of a Cosmere hero's sheet. The newest counts; the older ones stay in its history.</summary>
public sealed record CosmereHeroVersion(long Id, long HeroId, string Label, int Level, DateTime CreatedAt, CosmereSheet Sheet);

/// <summary>What a Cosmere hero has now, kept apart from the versions of its sheet: the sheet and the books say how much
/// there can be. One row per hero.</summary>
public sealed record CosmereHeroState(long HeroId, int Health, int Focus, int Investiture, decimal Money, DateTime UpdatedAt)
{
    public HeroPlay Play { get; init; } = HeroPlay.None;
}

/// <summary>What play has done to a hero: its conditions, its injuries and a short rest that isn't finished.</summary>
public sealed record HeroPlay(IReadOnlyList<HeroCondition> Conditions, IReadOnlyList<HeroInjury> Injuries, OpenRest? Rest = null)
{
    public static readonly HeroPlay None = new([], []);
}

/// <param name="Id">The condition's record.</param>
/// <param name="Amount">For the one condition that is counted; what injuries add to it is not in here.</param>
/// <param name="Note">What stands in brackets after its name, in the player's words.</param>
public sealed record HeroCondition(string Id, int Amount = 0, string? Note = null);

/// <summary>An injury. Whether it has healed follows from the campaign's day and is never stored.</summary>
/// <param name="Row">Its row in the handbook's rules list, which says what ends it.</param>
/// <param name="Day">The campaign's day it happened; null in no campaign.</param>
/// <param name="Days">How long it lasts, where days end it.</param>
/// <param name="Effect">Null until the player has chosen it.</param>
/// <param name="Condition">The condition's record the effect gives.</param>
public sealed record HeroInjury(
    Guid Id, string Row, int? Day, int? Days = null, string? Effect = null, string? Condition = null, int Amount = 0);

/// <summary>A short rest whose die is rolled and not yet given out.</summary>
/// <param name="Bonus">What a helping hero adds.</param>
/// <param name="HelperId">The helping hero, who can't roll for itself while this rest is open.</param>
public sealed record OpenRest(int Size, int Face, int Bonus = 0, string? Helper = null, long? HelperId = null);