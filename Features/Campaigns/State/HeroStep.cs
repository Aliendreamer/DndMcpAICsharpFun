using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>One change of a hero's state, such as "spend one level 3 slot". Closed: a new one does not build until
/// <see cref="HeroStateRules"/> takes it.</summary>
public closed record HeroStep
{
    public sealed record Damage(int Amount) : HeroStep;

    public sealed record Heal(int Amount) : HeroStep;

    public sealed record GainTempHp(int Amount) : HeroStep;

    public sealed record SpendSlot(int SlotLevel) : HeroStep;

    public sealed record RestoreSlot(int SlotLevel) : HeroStep;

    public sealed record SpendPactSlot : HeroStep;

    public sealed record RestorePactSlot : HeroStep;

    public sealed record SpendHitDie(int Size) : HeroStep;

    public sealed record RestoreHitDie(int Size) : HeroStep;

    public sealed record RaiseExhaustion : HeroStep;

    public sealed record LowerExhaustion : HeroStep;

    /// <summary>A level from 0 to 6, picked directly.</summary>
    public sealed record SetExhaustion(int Level) : HeroStep;

    /// <summary><paramref name="Key"/> is a counter's key; of an own counter its id.</summary>
    public sealed record SpendUse(string Key, int Amount = 1) : HeroStep;

    public sealed record RestoreUse(string Key, int Amount = 1) : HeroStep;

    /// <summary>The special use that empties the counter for a while. <paramref name="Rests"/> is what the server rolled
    /// for a wait in long rests; what a caller puts there is replaced.</summary>
    public sealed record StartWait(string Key, int Rests = 0) : HeroStep;

    public sealed record AddOwnCounter(string Name, int Max, UsesBack ShortRest, UsesBack LongRest) : HeroStep;

    public sealed record ChangeOwnCounter(string Id, string Name, int Max, UsesBack ShortRest, UsesBack LongRest) : HeroStep;

    public sealed record RemoveOwnCounter(string Id) : HeroStep;

    /// <summary>One condition on or off; only the campaign's Owner and Co-DMs may (the database refuses anyone else).
    /// Exhaustion is not one of them.</summary>
    public sealed record SetCondition(Condition Condition, bool On) : HeroStep;

    public sealed record AddCoins(Coin Coin, int Amount) : HeroStep;

    public sealed record TakeCoins(Coin Coin, int Amount) : HeroStep;

    /// <summary>Spends charges of one copy (1 is the first) of an item. <paramref name="Face"/> and
    /// <paramref name="Regained"/> are the d20 and the dice of the last charge, rolled by the server: what a caller puts
    /// there is replaced.</summary>
    public sealed record SpendCharge(string Name, bool Secret, int Copy, int Amount = 1, int Face = 0, int Regained = 0)
        : HeroStep
    {
        /// <summary>The charges left the page showed. A copy is named by its number only, so when another one holds
        /// that number by now, nothing is spent. Null asks for no check.</summary>
        public int? Left { get; init; }
    }

    public sealed record RestoreCharge(string Name, bool Secret, int Copy, int Amount = 1) : HeroStep
    {
        /// <inheritdoc cref="SpendCharge.Left"/>
        public int? Left { get; init; }
    }

    /// <summary>One use of a Bastion's boon. A slot bonus also names the slot it gives back: its level, and whether it is
    /// a Pact Magic slot.</summary>
    public sealed record UseBoon(string Key, int SlotLevel = 0, bool Pact = false) : HeroStep;

    /// <summary>Takes a boon away; the campaign's Owner and Co-DMs only.</summary>
    public sealed record DropBoon(string Key) : HeroStep;

    /// <summary>A running fight holds the hit points and the conditions, and nothing it does not use up itself changes
    /// during it, so these steps wait for its end.</summary>
    public bool WaitsForFight => this is Damage or Heal or GainTempHp or SetCondition
        or AddCoins or TakeCoins or AddOwnCounter or ChangeOwnCounter or RemoveOwnCounter;
}

/// <summary>Why a step was not taken; <see cref="None"/> when it was.</summary>
public enum StepRefusal
{
    None, NothingLeft, AlreadyFull, InvalidAmount, InFight, NotAllowed, TooMany, BadName, Dead, NotEnough, Changed,
}