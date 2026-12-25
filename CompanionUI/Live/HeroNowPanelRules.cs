using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The words of the hero page's "Now" panel.</summary>
public static class HeroNowPanelRules
{
    // The Game table's "Hero" tab.
    public const string PickerLabel = "Hero";
    public const string OpenPageText = "Open hero page";
    public const string NoOwnHeroText = "You have no hero in this campaign.";
    public const string NoHeroText = "No heroes in this campaign yet.";
    public const string UnreadHeroesText = "The heroes couldn't be read.";
    public const string ShortRestOpenText = "A short rest is open.";
    public const string FinishOnPageText = "Finish it on the hero page";

    public const string Title = "Now";
    public const string InFightText = "In a fight: this hero changes only on the Game table.";
    /// <summary>When the fight's own numbers can't be had: it did not answer, or the DM hid the hero.</summary>
    public const string InFightOldHpText = "In a fight: this is the HP from before it. The hero changes only on the Game table.";
    /// <summary>In place of the buttons above the tabs.</summary>
    public const string LockedText = "In a fight: the sheet can be changed when the fight is over.";
    public const string GameTableText = "Open the Game table";
    public const string ConditionsInFightText = "In a fight: conditions change on the Game table.";
    public const string AddConditionText = "+ Condition";
    public const string NoConditionsText = "None";
    public const string UnreadText = "The hit points and slots couldn't be read.";
    public const string FailedText = "That couldn't be saved. Try again.";
    public const string FightNotToldText =
        "Saved, but the running fight did not answer. The DM can set the hero's maximum HP there.";
    public const string InvalidAmountText = "Enter a number from 1 to 9999.";
    public const string DeathText = "dies at exhaustion 6";
    public const string InvalidCoinAmountText =
        "Enter a number from 1 to 1000000; a hero holds at most 1000000 of a kind.";
    public const string NotEnoughCoinsText = "Not enough coins.";
    public const string CoinsLabel = "Coins";
    public const string AddCoinsText = "Add";
    public const string TakeCoinsText = "Take";

    /// <summary>Named beside a number that exhaustion changed.</summary>
    public static string ExhaustionNote(int level) => ExhaustionRules.Note(level);
    public const string AmountLabel = "Amount";
    public const string DamageText = "Damage";
    public const string HealText = "Heal";
    public const string TempText = "Temp HP";

    public const string DeadText = "This hero is dead. The DM can mark it alive.";

    /// <summary>The sentence for a step not taken; null when it was.</summary>
    public static string? RefusalText(StepRefusal refusal) => refusal switch
    {
        StepRefusal.None => null,
        StepRefusal.NothingLeft => "None left.",
        StepRefusal.AlreadyFull => "Nothing to give back.",
        StepRefusal.InvalidAmount => InvalidAmountText,
        StepRefusal.NotEnough => NotEnoughCoinsText,
        StepRefusal.InFight => InFightText,
        StepRefusal.Changed => RestTexts.Refusal(RestRefusal.Changed),
        StepRefusal.Dead => DeadText,
        StepRefusal.NotAllowed => "You can't change this hero.",
        StepRefusal.TooMany => $"At most {FeatureUseRules.MaxOwnCounters} own counters.",
        StepRefusal.BadName => $"Give a name of 1 to {FeatureUseRules.MaxOwnName} characters.",
        _ => FailedText,
    };

    /// <summary>The speed the sheet shows: a condition that stops the hero sets 0 and is named, else exhaustion and the
    /// carried weight are each named when they took something off. 0 hit points count as Unconscious. The sheet's own
    /// number never changes.</summary>
    public static (int Speed, string? Reason) Speed(
        DndVersion edition, int sheetSpeed, int exhaustion, IEnumerable<Condition> marked, bool atZeroHp,
        CarriedLoad? load = null)
    {
        if (ConditionRules.SpeedStopper(ConditionRules.With(marked, atZeroHp), edition) is { } stopper)
            return (0, stopper.ToString());
        var (speed, slowed) = CarryingRules.Speed(edition, sheetSpeed, exhaustion, load);
        List<string> reasons = [];
        if (ExhaustionRules.Speed(edition, exhaustion, sheetSpeed) != sheetSpeed) reasons.Add(ExhaustionNote(exhaustion));
        if (slowed && CarriedRules.BandName(load!.Band) is { } weight) reasons.Add(weight);
        return (speed, reasons.Count == 0 ? null : string.Join(", ", reasons));
    }

    /// <summary>The muted lines under a hero's conditions: what attackers get, and speed 0 with the condition that
    /// sets it. 0 hit points count as Unconscious.</summary>
    public static IReadOnlyList<string> ConditionLines(
        DndVersion edition, IReadOnlyList<Condition> marked, int currentHp, int maxHp)
    {
        var on = ConditionRules.With(marked, atZeroHp: currentHp == 0 && maxHp > 0);
        var lines = new List<string>(ConditionRules.AgainstReminders(edition, on));
        if (ConditionRules.SpeedStopper(on, edition) is { } stopper) lines.Add($"Speed 0: {stopper}");
        return lines;
    }
}