using System.Globalization;

using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The words of short and long rests.</summary>
public static class RestTexts
{
    public const string ShortTitle = "Short rest";
    public const string LongTitle = "Long rest";
    public const string StartShortText = "Start the short rest";
    public const string TakeLongText = "Take the long rest";
    public const string FinishText = "Finish rest";
    public const string CancelRestText = "Cancel rest";
    public const string CancelText = "Cancel";
    public const string RolledStaysText = "Rolled HP stays.";
    public const string AteText = "Ate and drank";
    public const string NothingText = "Nothing to give back.";
    public const string ComesBackText = "Comes back when you finish:";
    public const string FailedText = "That couldn't be saved. Try again.";
    public const string PartyTitle = "Party rest";
    public const string OpenOnCard = "Short rest open";
    public const string FinishAllText = "Finish for everyone";
    public const string NobodyText = "Nobody rested.";
    public const string NothingFinishedText = "No short rest was finished.";

    /// <summary>The sentence for a rest step not taken; null when it was.</summary>
    public static string? Refusal(RestRefusal refusal) => refusal switch
    {
        RestRefusal.None => null,
        RestRefusal.NoHitPoints => "No rest at 0 HP.",
        RestRefusal.Dead => "A hero with exhaustion 6 is dead.",
        RestRefusal.MarkedDead => HeroNowPanelRules.DeadText,
        RestRefusal.InFight => "No rest during a fight.",
        RestRefusal.NotOpen => "The short rest is no longer open.",
        RestRefusal.AlreadyOpen => "A short rest is open already.",
        RestRefusal.NoDiceLeft => "No Hit Die of that size is left.",
        RestRefusal.FullHp => "Already at full HP.",
        // The page only sends a choice that adds up, so the dice are no longer what it showed.
        RestRefusal.WrongDice => "The Hit Dice changed meanwhile. Look again.",
        RestRefusal.Changed => "This hero changed meanwhile. Look again.",
        RestRefusal.WrongSlots => "That choice no longer fits. Look again.",
        RestRefusal.NotAllowed => "You can't rest this hero.",
        _ => FailedText,
    };

    // A sentence names this many feature uses at most (four still stand whole); the dialog's lists name all.
    private const int UsesNamed = 3;

    /// <summary>What a rest gives, one line each; empty when it gives nothing.
    /// <paramref name="withHitDice"/> is false when the player is choosing the dice; <paramref name="inSentence"/> counts
    /// many feature uses instead of naming them.</summary>
    public static IReadOnlyList<string> Gains(RestGains gains, bool withHitDice = true, bool inSentence = false)
    {
        var lines = new List<string>();
        if (gains.Hp > 0) lines.Add($"+{gains.Hp} HP");
        if (gains.ExtraHp > 0) lines.Add($"+{gains.ExtraHp} HP (extra die)");
        lines.AddRange(gains.Slots.Select(s => Count(s.Left, $"level {s.SlotLevel} slot")));
        if (gains.PactSlots > 0) lines.Add(Count(gains.PactSlots, "warlock slot"));
        var named = inSentence && gains.Uses.Count > UsesNamed + 1 ? UsesNamed : gains.Uses.Count;
        lines.AddRange(gains.Uses.Take(named).Select(u => $"{u.Name} +{u.Back}"));
        if (named < gains.Uses.Count) lines.Add($"{gains.Uses.Count - named} more");
        var items = gains.Items;
        var shown = inSentence && items.Count > UsesNamed + 1 ? UsesNamed : items.Count;
        lines.AddRange(items.Take(shown).Select(item => ItemChargeTexts.Back(
            item, item.Copy > 1 || items.Count(o => o.Secret == item.Secret && o.Name == item.Name) > 1)));
        if (shown < items.Count) lines.Add($"{items.Count - shown} more items");
        if (withHitDice)
            lines.AddRange(gains.HitDice.Where(d => d.Value > 0).OrderByDescending(d => d.Key)
                .Select(d => $"{d.Value} {(d.Value == 1 ? "Hit Die" : "Hit Dice")} (d{d.Key})"));
        if (gains.Exhaustion > 0) lines.Add(Count(gains.Exhaustion, "level") + " of exhaustion");
        if (gains.TempHp > 0) lines.Add($"{gains.TempHp} temporary HP");
        else if (gains.TempHpLost > 0) lines.Add("temporary HP end");
        lines.AddRange(gains.Boons);
        return lines;
    }

    /// <summary>The line after a finished rest.</summary>
    public static string Done(RestKind kind, RestGains gains)
    {
        var start = kind == RestKind.Long ? "Long rest taken" : "Short rest finished";
        var lines = Gains(gains, inSentence: true);
        return lines.Count == 0 ? $"{start}." : $"{start}: {string.Join(", ", lines)}.";
    }

    /// <summary>"4 of 5 (d10), 2 of 2 (d6)".</summary>
    public static string DiceLeft(IEnumerable<HitDiceLeft> dice) =>
        "Hit Dice left: " + string.Join(", ", dice.Select(d => $"{d.Left} of {d.Total} (d{d.Size})"));

    public static string RollButton(int size, int modifier) =>
        modifier == 0 ? $"Roll a d{size}" : $"Roll a d{size} {(modifier > 0 ? "+" : "")}{modifier}";

    public static string Rolled(int face, int gained) => $"rolled {face}, +{gained} HP";

    public static string UnknownDie(string className) => $"{className}: Hit Die unknown";

    public static string Choose(int number) =>
        number == 1 ? "Choose which Hit Die comes back" : $"Choose which {number} Hit Dice come back";

    /// <summary>One hero under the party's long rest question.</summary>
    public static string PartyPreview(string name, HeroRestRead rest, bool inBastion = false)
    {
        if (rest.LongRefusal != RestRefusal.None) return $"{name}: {Reason(rest.LongRefusal)}, no rest";
        var lines = Gains((inBastion ? rest.LongThere : null) ?? rest.LongPreview, inSentence: true);
        return $"{name}: {(lines.Count == 0 ? "nothing to give back" : string.Join(", ", lines))}";
    }

    /// <summary>One hero with an open short rest, and what finishing gives; the hit points came with the rolls.</summary>
    public static string PartyOpen(string name, HeroRestRead? rest, bool inBastion = false)
    {
        var comes = (inBastion ? rest?.ShortThere : null) ?? rest?.ShortPreview;
        var lines = comes is null ? [] : Gains(comes with { Hp = 0 }, inSentence: true);
        return lines.Count == 0 ? name : $"{name}: {string.Join(", ", lines)} when finished";
    }

    public static string UnknownDice(IEnumerable<(string Name, IReadOnlyList<string> Classes)> heroes) =>
        $"Hit Dice unknown: {string.Join(", ", heroes.Select(h => $"{h.Name} ({string.Join(", ", h.Classes)})"))}.";

    public static string LastLongRest(DateTime at) =>
        $"Last long rest: {at.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";

    public const string RollFirstText = "Roll a Hit Die first.";

    public static string LevelsLeft(string name, int levels) => $"{name}: levels left: {levels}";

    public static string SlotPick(int level, int picked, int used) => $"Level {level} slot: {picked} of {used}";

    public static string PointsBack(PointChoice choice) => $"{choice.Name}: {choice.Back} {choice.Of} back";

    public static string ExtraDie(ExtraDieChoice die) => $"{die.Name}: add a d{die.Size}";

    public static string PartyLongQuestion(int heroes) =>
        $"Take a long rest with {(heroes == 1 ? "1 hero" : $"{heroes} heroes")}?";

    public const string NobodyTickedText = "Tick the heroes who rest.";
    public const string ShortOpenTitle = "Short rest open:";
    public const string InBastionText = "Rested in the Bastion";
    /// <summary>The party card's tick of one hero.</summary>
    public static string PartyInBastion(string name) => $"{name}: {InBastionText}";

    public const string FedText = "They count as having eaten and drunk.";
    public const string ShortClosedByLongText = "A short rest is open. A long rest closes it.";
    public const string UnreadText = "The rests couldn't be read. Try again.";

    public static string Rested(IEnumerable<string> names) => $"Rested: {string.Join(", ", names)}.";

    public static string NotRested(IEnumerable<(string Name, RestRefusal Reason)> heroes) =>
        $"Not rested: {string.Join(", ", heroes.Select(h => $"{h.Name} ({Reason(h.Reason)})"))}.";

    /// <summary>The few words after a hero's name when a party rest left it out.</summary>
    private static string Reason(RestRefusal refusal) => refusal switch
    {
        RestRefusal.NoHitPoints => "0 HP",
        RestRefusal.Dead => "exhaustion 6",
        RestRefusal.MarkedDead => "dead",
        RestRefusal.InFight => "in a fight",
        RestRefusal.NotOpen => "no rest open",
        RestRefusal.NotAllowed => "not allowed",
        RestRefusal.Changed => "changed meanwhile",
        _ => "not now",
    };

    private static string Count(int number, string what) => $"{number} {what}{(number == 1 ? "" : "s")}";
}