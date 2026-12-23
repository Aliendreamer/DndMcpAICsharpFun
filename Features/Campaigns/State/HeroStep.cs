namespace DndMcpAICsharpFun.Features.Campaigns.State;

/// <summary>One change of a hero's state, such as "spend one level 3 slot".</summary>
public abstract record HeroStep
{
    private HeroStep()
    {
    }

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

    /// <summary>A running fight holds the hit points, so these steps wait for its end.</summary>
    public bool ChangesHp => this is Damage or Heal or GainTempHp;
}

/// <summary>Why a step was not taken; <see cref="None"/> when it was.</summary>
public enum StepRefusal { None, NothingLeft, AlreadyFull, InvalidAmount, InFight, NotAllowed }
