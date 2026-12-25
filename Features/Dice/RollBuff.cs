namespace DndMcpAICsharpFun.Features.Dice;

/// <summary>A spell effect whose die the roller ticks at roll time; the server rolls the die in the same roll.</summary>
public enum RollBuff { Bless, Bane, Hex, HuntersMark }

/// <summary>One buff's die as rolled: the buff and its face.</summary>
public sealed record BuffRoll(RollBuff Buff, int Face);

/// <summary>Which rolls a buff touches, its die and its names. Pure.</summary>
public static class RollBuffs
{
    private const string Minus = "\u2212";

    public static bool AppliesTo(RollBuff buff, RollPurposeKind kind) => buff switch
    {
        RollBuff.Bless or RollBuff.Bane => kind is RollPurposeKind.WeaponAttack or RollPurposeKind.SpellAttack or RollPurposeKind.Save
            or RollPurposeKind.DeathSave,
        RollBuff.Hex or RollBuff.HuntersMark => kind == RollPurposeKind.WeaponDamage,
        _ => false,
    };

    /// <summary>The die size and whether it adds (1) or subtracts (-1).</summary>
    public static (int Size, int Sign) Die(RollBuff buff) => buff switch
    {
        RollBuff.Bless => (4, 1),
        RollBuff.Bane => (4, -1),
        RollBuff.Hex => (6, 1),
        RollBuff.HuntersMark => (6, 1),
        _ => throw new ArgumentOutOfRangeException(nameof(buff)),
    };

    public static string Label(RollBuff buff) => buff switch
    {
        RollBuff.Bless => "Bless",
        RollBuff.Bane => "Bane",
        RollBuff.Hex => "Hex",
        RollBuff.HuntersMark => "Hunter's Mark",
        _ => throw new ArgumentOutOfRangeException(nameof(buff)),
    };

    /// <summary>"Bless 1d4: 3", "Bane 1d4: −2".</summary>
    public static string Text(RollBuff buff, int face)
    {
        var (size, sign) = Die(buff);
        return $"{Label(buff)} 1d{size}: {(sign < 0 ? Minus : string.Empty)}{face}";
    }

    /// <summary>The buffs that apply to the purpose, each once, in a fixed order; a crafted request cannot add dice.</summary>
    public static IReadOnlyList<RollBuff> Applicable(IReadOnlySet<RollBuff>? asked, RollPurposeKind kind) =>
        asked is null
            ? []
            : Enum.GetValues<RollBuff>().Where(b => asked.Contains(b) && AppliesTo(b, kind)).ToList();
}