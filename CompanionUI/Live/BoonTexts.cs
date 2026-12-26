using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The words of a hero's Bastion bonuses.</summary>
public static class BoonTexts
{
    public const string Title = "Bonuses";
    public const string CastText = "Cast";
    public const string UseText = "Use";
    public const string DropText = "Take away";
    public const string KeepText = "Keep";
    public const string CancelText = "Cancel";
    public const string SlotQuestion = "Which used slot comes back?";

    /// <summary>What the bonus does, in one sentence.</summary>
    public static string Effect(ActiveBoon boon)
    {
        var effect = boon.Bonus.Effect;
        return effect.Kind switch
        {
            BonusEffectKind.Spell => $"{CastText} {effect.Spell}",
            BonusEffectKind.Saves => $"Advantage on {Listed(boon.Boon.Picks)} saving throws",
            BonusEffectKind.Skill => $"Proficient in {Listed(boon.Boon.Picks)}",
            BonusEffectKind.Slot => $"Get back a used spell slot of level {effect.MaxSlotLevel} or lower",
            BonusEffectKind.TempHp => TempHp(effect, boon.Boon.Level),
            _ => boon.Bonus.Text,
        };
    }

    /// <summary>Null when no day ends it; 0 is its last day.</summary>
    public static string? Days(int? left) => left switch
    {
        null => null,
        0 => "last day",
        1 => "1 day left",
        _ => $"{left} days left",
    };

    public static string? Uses(int? left) => left switch
    {
        null => null,
        1 => "1 use left",
        _ => $"{left} uses left",
    };

    public static string DropQuestion(string name) => $"Take away {name}?";

    public static string SlotButton(BoonSlot slot) => $"Level {slot.Level} {(slot.Pact ? "warlock slot" : "slot")}";

    public static string NoSlot(int? max) => $"No used slot of level {max} or lower.";

    private static string TempHp(BonusEffect effect, int giversLevel)
    {
        var number = effect.GiversLevel
            ? $"{effect.PerLevel * giversLevel} temporary HP"
            : $"{effect.PerLevel} temporary HP per level";
        return $"{number} on a long rest{(effect.OnlyInBastion ? " in the Bastion" : "")}";
    }

    private static string Listed(IReadOnlyList<string> names) => names.Count < 2
        ? string.Concat(names)
        : $"{string.Join(", ", names.Take(names.Count - 1))} and {names[^1]}";
}