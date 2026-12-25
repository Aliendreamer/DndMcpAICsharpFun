using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>
/// Whether a page still listens and may navigate. "Leaving": the user chose to go (Leave, Delete, Move), so the echo of
/// their own action shows nothing. "Disposed": the page was left, so a read that finishes late must not move the user
/// off the page they opened since.
/// </summary>
public sealed class PageLifetime
{
    public bool Leaving { get; private set; }

    public bool Disposed { get; private set; }

    public bool IgnoresLive => Leaving || Disposed;

    public bool MayNavigate => !Disposed;

    public void BeginLeaving() => Leaving = true;

    /// <summary>The action failed or a new item loaded: the page listens again. A disposed page stays dead.</summary>
    public void StopLeaving() => Leaving = false;

    public void MarkDisposed() => Disposed = true;
}

/// <summary>Words every panel shares.</summary>
public static class PanelText
{
    /// <summary>Shown until a panel's first read, so it never says there is nothing before it knows.</summary>
    public const string Loading = "Loading...";
}

/// <summary>Runs something a button or a live read starts outside the live queue: a failure is logged and never reaches the circuit.</summary>
public static class SafeLive
{
    public const string LoadNewFailedText = "The new version couldn't be loaded. Your edits are still here. Try again.";
    public const string SaveFailedText = "The hero couldn't be saved. Your edits are still here. Try again.";
    public const string ReviewFailedText = "The review couldn't be made. Try again.";

    /// <summary>True when the action ran to the end. The exception text goes to the log only.</summary>
    public static async Task<bool> TryAsync(Func<Task> action, ILogger logger, string what)
    {
        try
        {
            await action();
            return true;
        }
        catch (Exception e)
        {
            if (e is not OperationCanceledException) logger.LogWarning(e, "Live page: could not {What}", what);
            return false;
        }
    }
}

public enum HeroAccessAction { Stay, GoTo, StayAsPractice }

public readonly record struct HeroAccessDecision(HeroAccessAction Action, string? Target = null, bool ForceLoad = false);

/// <summary>
/// What a hero page does when the campaign's access changed. An own hero that went back to practice (the owner lost the
/// campaign or became a Viewer) is still the owner's to edit: with an editor open it stays and says so, otherwise it goes to
/// its practice page. A hero that did not go back follows the normal rules.
/// </summary>
public static class HeroLiveAccess
{
    public const string LeftCampaignText = "This hero left the campaign and is a practice hero again. Your edits are still here.";

    public static HeroAccessDecision Decide(
        CampaignAccessInfo? access, LiveChange change, bool own, bool returnedToPractice, bool editorOpen, string practiceHref)
    {
        if (own && returnedToPractice)
            return editorOpen
                ? new HeroAccessDecision(HeroAccessAction.StayAsPractice)
                : new HeroAccessDecision(HeroAccessAction.GoTo, practiceHref, ForceLoad: true);
        return LiveAccess.LeaveTargetForRow(access, change, own, practiceHref) is { } target
            ? new HeroAccessDecision(HeroAccessAction.GoTo, target, ForceLoad: own)
            : new HeroAccessDecision(HeroAccessAction.Stay);
    }
}

/// <summary>What the level-up planner holds that a reload must not replace, and what locks its buttons.</summary>
public sealed record WizardProgress
{
    public bool PlanOpen { get; init; }
    public bool AnswersGiven { get; init; }
    public bool Planning { get; init; }
    public bool Loading { get; init; }
    public bool Busy { get; init; }
    public bool ClassChosen { get; init; }
    public bool TargetChanged { get; init; }
    public int EditedClasses { get; init; }
    public bool Other { get; init; }

    public bool Locked => Planning || Loading || Busy;

    public bool InProgress => PlanOpen || AnswersGiven || Other || Locked || ClassChosen || TargetChanged || EditedClasses > 0;
}

/// <summary>Plain sentences and the one rule of the fight tracker's live reloads.</summary>
public static class FightTrackerRules
{
    public const string ReadFailedText = "The fight couldn't be read just now. What you see may be out of date.";
    public const string WriteFailedText = "That didn't work. Try again.";
    public const string NoAnswerText = "No answer yet. Check the fight before trying again.";
    public const string AlreadyRunningText = "A fight is already running for this campaign.";
    public const string EncounterGoneText = "That encounter is no longer in this campaign.";
    public const string HpChangedSinceText = "Someone changed these hit points since. Nothing was undone.";
    public const string HpChangedDuringReviewText =
        "Someone changed HP or conditions while you were reviewing. Check them and approve again.";
    public const string StaysAliveText = "stable, stays alive";
    public const string KeepConditionsText = "Keep conditions";
    public const string ConcentrationPlaceholder = "Concentrating on…";
    public const string ConcentrationLabel = "Concentration";
    public const string ReviewHpText = "End fight: review player HP";
    public const string ApproveAndEndText = "Approve & end";
    /// <summary>Asked instead of the review when no hero is in the fight: there is no HP to approve.</summary>
    public const string EndQuestionText = "End this fight?";
    public const string EndText = "End fight";
    public const string HitText = "Hit";
    public const string HealText = "Heal";
    public const string TempHpText = "Temporary HP";
    public const string UndoButtonText = "Undo";
    public const string DefeatedText = "Encounter defeated";
    public const string ConfirmYes = "Yes";
    public const string ConfirmNo = "No";

    /// <summary>The question before a second spell replaces the first.</summary>
    public static string ReplaceConcentrationText(string newSpell, string oldSpell) =>
        $"Casting {newSpell} ends concentration on {oldSpell}";

    /// <summary>The notice after damage to a fighter who kept concentrating.</summary>
    public static string ConcentrationDcText(int dc) => $"Concentration save DC {dc}";

    /// <summary>What was typed, trimmed; null when blank (blank clears).</summary>
    public static string? ConcentrationFrom(string? raw) => string.IsNullOrWhiteSpace(raw) ? null : raw.Trim();

    /// <summary>True when the new name replaces a different one: that asks first. Clearing, a first spell or the same name never asks.</summary>
    public static bool AsksBeforeReplacing(string? current, string? typed) =>
        ConcentrationFrom(typed) is { } t && ConcentrationFrom(current) is { } c && t != c;

    /// <summary>
    /// The save DC to show after damage: the fighter held concentration before the change and still holds it after (a drop
    /// to 0 HP ended it, so nothing is shown). Null otherwise.
    /// </summary>
    public static int? ConcentrationSaveDc(string? before, string? after, int hpChange, DndVersion edition) =>
        hpChange < 0 && before is not null && after is not null ? FightRules.ConcentrationSaveDc(-hpChange, edition) : null;

    /// <summary>
    /// A live reload waits only while a write runs, the end-of-fight review is open, or
    /// a number in a row is half typed (moving the row would take the focus, and the browser would save it unfinished), or a
    /// "Name for players" is half typed (a reload would replace the text).
    /// Open row panels and the add form survive a reload (their values live in the component).
    /// </summary>
    public static bool LiveBlocked(bool busy, bool ending, bool typingNumber, bool typingText) =>
        busy || ending || typingNumber || typingText;

    /// <summary>What the DM is told about a refused change: nothing when the fight is simply gone (the page reads again).</summary>
    public static string? RefusalText(FightRefusal refusal) => refusal switch
    {
        FightRefusal.None or FightRefusal.NoFight => null,
        FightRefusal.AlreadyRunning => AlreadyRunningText,
        FightRefusal.LookOnly => LookOnlyException.Text,
        FightRefusal.EncounterGone => EncounterGoneText,
        FightRefusal.HpChanged => HpChangedSinceText,
        _ => WriteFailedText,
    };

    /// <summary>The line under the end of a fight naming the players whose HP could not be saved; null when all were saved.</summary>
    public static string? NotSavedText(IReadOnlyList<string> names) =>
        names.Count == 0 ? null : $"HP not saved: {string.Join(", ", names)}";

    /// <summary>
    /// The end review belongs to the fight it was opened on. A read that shows no fight, or another one, closes it (the end
    /// went through although its answer timed out, or someone ended and started a fight); the same fight keeps it open.
    /// </summary>
    public static bool ClosesReview(bool ending, long? reviewedFightId, long? readFightId) =>
        ending && readFightId != reviewedFightId;

    /// <summary>The one fighter shown open: the one being typed in, else the one pressed, else the one whose turn it is.</summary>
    public static long? OpenRow(long? pressed, long? current, long? typingIn) => typingIn ?? pressed ?? current;

    /// <summary>At 0 of a maximum that is known; a fighter whose HP was never set is not down.</summary>
    public static bool IsDown(Combatant fighter) => fighter.MaxHp > 0 && fighter.CurrentHp == 0;

    /// <summary>Every fighter that is no player is down (or gone): how "Encounter defeated" starts.</summary>
    public static bool LooksDefeated(IEnumerable<Combatant> fighters) => fighters.Where(f => !f.IsPlayer).All(IsDown);

    // ----- death saves ------------------------------------------------------------------------------------------------

    public const string DeathSaveText = "Death save";
    public const string PlusFailureText = "+1 failure";
    public const string StableText = "Stable";
    public const string DeadAtEndText = "3 failures: dead at the end of the fight";

    /// <summary>A hero at 0 hit points of a known maximum: its marks are shown.</summary>
    public static bool ShowsDeathSaves(Combatant c) => c is { HeroId: not null, MaxHp: > 0, CurrentHp: 0 };

    /// <summary>This turn's save of the fighter is still to be made (the fight checks it again).</summary>
    public static bool MayRollDeathSave(Combatant c, long? currentTurnId, int round) =>
        ShowsDeathSaves(c)
        && c.DeathSuccesses < FightRules.DeathSaveLimit && c.DeathFailures < FightRules.DeathSaveLimit
        && c.Id == currentTurnId && c.DeathSaveRound != round;

    /// <summary>One failure more, as a hit gives it; null when there are three already.</summary>
    public static SetDeathSaves? PlusFailure(Combatant c)
    {
        if (c.DeathFailures >= FightRules.DeathSaveLimit) return null;
        return WithFailures(c, (c.DeathSuccesses >= FightRules.DeathSaveLimit ? 0 : c.DeathFailures) + 1);
    }

    /// <summary>The DM's corrected successes: three make the hero stable, which has no failures.</summary>
    public static SetDeathSaves WithSuccesses(Combatant c, int successes) =>
        new(c.Id, successes, successes >= FightRules.DeathSaveLimit ? 0 : c.DeathFailures);

    /// <summary>The DM's corrected failures: a stable hero that gets one is not stable any more.</summary>
    public static SetDeathSaves WithFailures(Combatant c, int failures) =>
        new(c.Id, failures > 0 && c.DeathSuccesses >= FightRules.DeathSaveLimit ? 0 : c.DeathSuccesses, failures);

    /// <summary>"Successes 2 of 3".</summary>
    public static string SuccessesText(int count) => $"Successes {count} of {FightRules.DeathSaveLimit}";

    public static string FailuresText(int count) => $"Failures {count} of {FightRules.DeathSaveLimit}";

    /// <summary>The line above Undo. A hit that found temporary hit points also says how many are left.</summary>
    public static string UndoText(string name, int delta, int after, int tempBefore = 0, int tempAfter = 0) =>
        $"{name}: {(delta < 0 ? HitText : HealText)} {Math.Abs((long)delta)}, now {after} HP"
        + (delta < 0 && tempBefore > 0 ? $", {tempAfter} temporary" : "");

    /// <summary>Beside a fighter's hit points while it has temporary ones.</summary>
    public static string TempText(int temp) => $"+{temp} temp";

    /// <summary>What a fighter has now, in the end review.</summary>
    public static string NowText(Combatant fighter) =>
        fighter.TempHp > 0 ? $"now {fighter.CurrentHp}, {fighter.TempHp} temporary" : $"now {fighter.CurrentHp}";

    /// <summary>What a screen reader says for a fighter's line: the name first, then what the line shows.</summary>
    public static string LineLabel(Combatant fighter, int exhaustion = 0)
    {
        List<string> parts = [fighter.Name];
        if (fighter.Hidden) parts.Add("hidden");
        if (exhaustion > 0) parts.Add(ExhaustionRules.Note(exhaustion));
        if (exhaustion >= HeroStateRules.MaxExhaustion) parts.Add(HeroNowPanelRules.DeathText);
        parts.AddRange(fighter.Conditions.Select(PlayerFightPanelRules.ConditionText));
        if (fighter.Concentration is not null) parts.Add("concentrating");
        parts.Add(fighter.MaxHp > 0 ? $"{fighter.CurrentHp} of {fighter.MaxHp} HP" : $"{fighter.CurrentHp} HP");
        if (fighter.TempHp > 0) parts.Add($"{fighter.TempHp} temporary HP");
        if (ShowsDeathSaves(fighter))
        {
            // The line's button hides what is inside it, so the marks are said here.
            parts.Add(SuccessesText(fighter.DeathSuccesses));
            parts.Add(FailuresText(fighter.DeathFailures));
            if (fighter.DeathSuccesses >= FightRules.DeathSaveLimit) parts.Add(StableText);
        }
        return string.Join(", ", parts);
    }

    /// <summary>Open rows, the condition picker and typed amounts belong to the fight they were made on.</summary>
    public static bool ResetsRowState(long? shownFightId, long? readFightId) => shownFightId != readFightId;

    /// <summary>"That didn't work" must not stay when the review closed because the fight is gone: it did work.</summary>
    public static string? ErrorAfterReviewClosed(string? error) => error is WriteFailedText or NoAnswerText ? null : error;

    /// <summary>
    /// What a failed change says. A timeout is not a failure: a change decided before the time ran out may still
    /// land, so the DM is told to look first. Any other failure keeps the plain text.
    /// </summary>
    public static string WriteFailureText(Exception failure) => failure is TimeoutException ? NoAnswerText : LookOnlyText.For(failure, WriteFailedText);

    /// <summary>The read-failed sentence goes away with the next good read; a message about a write stays until the next write.</summary>
    public static bool ClearedByGoodRead(string? error) => error == ReadFailedText;
}

/// <summary>The HP the DM approves at the end of a fight, per fighter. A fighter who joined after the review opened shows the current HP.</summary>
public sealed class FightEndReview
{
    private readonly Dictionary<long, int> _approved = new();
    // What each player had when the review opened (or was last refreshed), and the numbers the DM typed themselves.
    private readonly Dictionary<long, Seen> _opened = new();
    private readonly HashSet<long> _typed = new();
    // Only the ticks the DM set themselves; every other follows the condition's round count.
    private readonly Dictionary<(long Fighter, Condition Condition), bool> _ticks = new();

    private sealed record Seen(int Hp, int Temp, bool Stable, string Conditions);

    private static Seen See(Combatant c) =>
        new(c.CurrentHp, c.TempHp, IsStable(c), string.Join(",", ConditionsOf(c).Select(t => t.Condition).Order()));

    private static bool IsStable(Combatant c) => c.DeathSuccesses >= FightRules.DeathSaveLimit;

    public IReadOnlyDictionary<long, int> Approved => _approved;

    // Follows the monsters until the DM ticks or unticks it themselves.
    private bool _defeatedTouched;

    public bool Defeated { get; private set; }

    public void SetDefeated(bool defeated)
    {
        Defeated = defeated;
        _defeatedTouched = true;
    }

    /// <summary>Forgets every value: the fight the review belonged to is gone.</summary>
    public void Clear()
    {
        _approved.Clear();
        _opened.Clear();
        _typed.Clear();
        _ticks.Clear();
        Defeated = false;
        _defeatedTouched = false;
    }

    public void Begin(IEnumerable<Combatant> combatants)
    {
        var fighters = combatants.ToList();
        Clear();
        Defeated = FightTrackerRules.LooksDefeated(fighters);
        foreach (var c in fighters.Where(c => c is { IsPlayer: true, HeroId: not null }))
        {
            _approved[c.Id] = c.CurrentHp;
            _opened[c.Id] = See(c);
        }
    }

    /// <summary>True when the monsters no longer fit a "defeated" box the DM has not touched.</summary>
    public bool DefeatedIsStale(IEnumerable<Combatant> now) =>
        !_defeatedTouched && Defeated != FightTrackerRules.LooksDefeated(now);

    /// <summary>True when a player's HP, stability or conditions differ from what the review opened with, or a player
    /// joined or left the fight.</summary>
    public bool ChangedSinceOpened(IEnumerable<Combatant> now)
    {
        var players = now.Where(c => c is { IsPlayer: true, HeroId: not null }).ToList();
        return players.Count != _opened.Count
            || players.Any(c => !_opened.TryGetValue(c.Id, out var seen) || seen != See(c));
    }

    /// <summary>
    /// Starts from the fight as it is now: numbers the DM typed stay, every other player is set to the new HP, a player
    /// who left is dropped, and the new HP becomes the value to compare with next time.
    /// </summary>
    public void Refresh(IEnumerable<Combatant> now)
    {
        var fighters = now.ToList();
        if (!_defeatedTouched) Defeated = FightTrackerRules.LooksDefeated(fighters);
        var players = fighters.Where(c => c is { IsPlayer: true, HeroId: not null }).ToList();
        var ids = players.Select(c => c.Id).ToHashSet();
        foreach (var gone in _approved.Keys.Where(id => !ids.Contains(id)).ToList()) _approved.Remove(gone);
        _typed.IntersectWith(ids);
        _opened.Clear();
        foreach (var c in players)
        {
            _opened[c.Id] = See(c);
            if (!_typed.Contains(c.Id)) _approved[c.Id] = c.CurrentHp;
        }
    }

    /// <summary>What is saved when the fight ends: every player with a hero that the review shows, late joiners at their current HP.</summary>
    public Dictionary<long, int> ApprovedFor(IEnumerable<Combatant> combatants) =>
        combatants.Where(c => c is { IsPlayer: true, HeroId: not null }).ToDictionary(c => c.Id, HpFor);

    /// <summary>Approving marks this hero dead; a stable one stays alive, and one whose hit points were never set does
    /// not die.</summary>
    public bool WillDie(Combatant c) => c.MaxHp > 0 && HpFor(c) <= 0 && !IsStable(c);

    /// <summary>At 0 hit points and stable: said instead of the death note.</summary>
    public bool StaysAlive(Combatant c) => c.MaxHp > 0 && HpFor(c) <= 0 && IsStable(c);

    /// <summary>The conditions left on a fighter, each once; exhaustion is a level on the hero, not one of them.</summary>
    public static IReadOnlyList<ConditionTimer> ConditionsOf(Combatant c) =>
        [.. c.Conditions.Where(t => t.Condition != Condition.Exhaustion).DistinctBy(t => t.Condition)];

    /// <summary>The DM's tick; untouched, a condition without a round count is kept.</summary>
    public bool IsKept(Combatant c, ConditionTimer timer) =>
        _ticks.TryGetValue((c.Id, timer.Condition), out var kept) ? kept : timer.RoundsRemaining is null or <= 0;

    public void SetKept(long combatantId, Condition condition, bool kept) => _ticks[(combatantId, condition)] = kept;

    /// <summary>The conditions each hero keeps, by fighter id; a hero that will be marked dead has no ticks and keeps
    /// none.</summary>
    public Dictionary<long, IReadOnlyList<Condition>> KeptFor(IEnumerable<Combatant> combatants) =>
        combatants.Where(c => c is { IsPlayer: true, HeroId: not null }).ToDictionary(
            c => c.Id,
            c => (IReadOnlyList<Condition>)(WillDie(c)
                ? []
                : [.. ConditionsOf(c).Where(t => IsKept(c, t)).Select(t => t.Condition)]));

    public int HpFor(Combatant c) => _approved.TryGetValue(c.Id, out var hp) ? hp : c.CurrentHp;

    public void Set(long combatantId, int hp)
    {
        _approved[combatantId] = hp;
        _typed.Add(combatantId);
    }
}