using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The fields a player can type in.</summary>
public enum PlayerField { Initiative, Amount, Concentration }

/// <summary>The field being typed in: which one, on which fighter.</summary>
public readonly record struct TypingIn(long FighterId, PlayerField Field);

/// <summary>
/// What the players' fight panel says and shows, and when a live reload has to wait. It works only on
/// <see cref="PlayerFightView"/>: nothing here can reach a value the view does not hold.
/// </summary>
public static class PlayerFightPanelRules
{
    public const string NoFightText = "No fight running. It shows here when the DM starts one.";
    public const string DmIsActingText = "The DM is acting.";
    public const string NotYourTurnText = "It isn't your turn any more.";

    public static string InitiativeText(int? initiative) => initiative?.ToString() ?? "–";

    public static string NameText(PlayerFighter f) => f.IsMine ? $"{f.Name} (you)" : f.Name;

    private static bool HasNumbers(PlayerFighter f) => f.CurrentHp is not null && f.MaxHp is not null;

    /// <summary>"24/31" with numbers, "7 HP" without a maximum, else the state word; empty when the view holds neither.</summary>
    public static string StatusText(PlayerFighter f)
    {
        if (HasNumbers(f)) return f.MaxHp > 0 ? $"{f.CurrentHp}/{f.MaxHp}" : $"{f.CurrentHp} HP";
        return f.State?.ToString() ?? "";
    }

    /// <summary>The bar needs both numbers and a maximum above zero.</summary>
    public static bool ShowsBar(PlayerFighter f) => HasNumbers(f) && f.MaxHp > 0;

    public static int HpPercent(PlayerFighter f) =>
        ShowsBar(f) ? Math.Clamp((int)Math.Round(100.0 * f.CurrentHp!.Value / f.MaxHp!.Value), 0, 100) : 0;

    /// <summary>The same colours as the DM's tracker.</summary>
    public static string HpColor(PlayerFighter f)
    {
        if (!ShowsBar(f)) return "var(--muted)";
        var pct = (double)f.CurrentHp!.Value / f.MaxHp!.Value;
        return pct > 0.5 ? "var(--heal)" : pct > 0.25 ? "var(--ember)" : "var(--hp)";
    }

    public static string? AcText(PlayerFighter f) => f.Ac is > 0 ? $"AC {f.Ac}" : null;

    public static string ConditionText(ConditionTimer t) => t.RoundsRemaining switch
    {
        null or <= 0 => t.Condition.ToString(),
        1 => $"{t.Condition} (1 round)",
        var n => $"{t.Condition} ({n} rounds)",
    };

    /// <summary>Whole numbers of 1 or more; anything else, also a number too big to read, is 1 (as in the tracker).</summary>
    public static int AmountFrom(string? raw) => int.TryParse(raw, out var n) && n > 0 ? n : 1;

    public static int Delta(bool hit, int amount) => hit ? -amount : amount;

    /// <summary>One plain line after a refusal; nothing when it went through or the fight is simply gone (the panel reads again).</summary>
    public static string? RefusalText(FightRefusal refusal) => refusal switch
    {
        FightRefusal.None or FightRefusal.NoFight => null,
        FightRefusal.NotYourTurn => NotYourTurnText,
        FightRefusal.LookOnly => LookOnlyException.Text,
        _ => FightTrackerRules.WriteFailedText,
    };

    /// <summary>A live reload waits while a change is running or a number is half typed.</summary>
    public static bool LiveBlocked(bool busy, bool typing) => busy || typing;

    /// <summary>A half-typed number is over when that very field (of that fighter) is no longer shown.</summary>
    public static bool KeepsTyping(TypingIn? typing, PlayerFightView? view) =>
        typing is { } t && view is not null && view.Fighters.Any(f => f.Id == t.FighterId
            && (t.Field switch { PlayerField.Initiative => f.CanSetInitiative, PlayerField.Concentration => f.IsMine, _ => f.CanChangeHp }));

    /// <summary>The command for "End my turn": the round that was on screen when the row was drawn, not when the press is handled.</summary>
    public static EndMyTurn EndTurn(PlayerFighter f, int drawnRound) => new(f.Id, drawnRound);

    /// <summary>
    /// An empty field clears the initiative; a number sets it; text that is not a valid number (or does not fit) changes
    /// nothing, and the read that follows shows the saved value.
    /// </summary>
    public static SetInitiative? InitiativeCommand(PlayerFighter f, string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return new SetInitiative(f.Id, null);
        return int.TryParse(raw, out var roll) ? new SetInitiative(f.Id, roll) : null;
    }

    /// <summary>"No fight running." only when the panel knows there is none: a first read that failed shows its error alone.</summary>
    public static bool ShowsNoFight(PlayerFightView? view, string? error) =>
        view is null && error != FightTrackerRules.ReadFailedText;

    /// <summary>Typed amounts belong to the fight they were typed in: fighters are new rows in a new fight.</summary>
    public static void ForgetOldFight<T>(Dictionary<long, T> amounts, PlayerFightView? view)
    {
        var ids = view?.Fighters.Select(f => f.Id).ToHashSet() ?? [];
        foreach (var id in amounts.Keys.Where(id => !ids.Contains(id)).ToList()) amounts.Remove(id);
    }

    /// <summary>True when the turn is now with someone else (or a fight just appeared), so the list scrolls to them.</summary>
    public static bool TurnMoved(PlayerFightView? before, PlayerFightView? after)
    {
        var now = after?.Fighters.FirstOrDefault(f => f.IsCurrent)?.Id;
        return now is not null && now != before?.Fighters.FirstOrDefault(f => f.IsCurrent)?.Id;
    }

    public static string RowClass(PlayerFighter f) =>
        "pf-row" + (f.IsCurrent ? " current" : "") + (f.State == HealthState.Down ? " down" : "")
        + (StrikesName(f) ? " struck" : "");

    /// <summary>As the DM's tracker: a hero (it has death save counts) at three failures, anyone else when it is down.</summary>
    public static bool StrikesName(PlayerFighter f) =>
        f.DeathFailures is { } failures ? failures >= FightRules.DeathSaveLimit : f.State == HealthState.Down;

    /// <summary>Said before the name of the fighter whose turn it is: the turn is never shown by colour alone.</summary>
    public static string CurrentWord(PlayerFighter f) => f.IsCurrent ? "Current turn: " : "";
}