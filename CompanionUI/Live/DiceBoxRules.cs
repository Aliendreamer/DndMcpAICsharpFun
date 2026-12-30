using System.Text.Json;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>One die the box draws: its size and the face the server rolled.</summary>
/// <param name="Plot">The sign on a Cosmere plot die, whose <paramref name="Face"/> is what that side adds; null for any other die.</param>
/// <param name="Out">Another face was kept, so this one doesn't count.</param>
public sealed record DrawnDie(int Sides, int Face, PlotKind? Plot = null, bool Out = false)
{
    private const int PlotSides = 6;

    /// <summary>The dice of a Cosmere test. While nobody chose the plot die's face, both may still count.</summary>
    public static IReadOnlyList<DrawnDie> Of(TestRoll test) =>
    [
        .. test.D20.Faces.Select((face, place) => new DrawnDie(DicePool.D20, face, Out: place != test.D20.Kept)),
        .. (test.Plot?.Faces ?? []).Select((face, place) =>
            new DrawnDie(PlotSides, face.Bonus, face.Kind, Out: test.Plot!.Kept is { } kept && place != kept)),
    ];
}

/// <summary>Everything the dice box decides, as pure functions: who may roll, allow or reroll, the texts, and what is drawn.
/// Never logs a purpose, a name or a face.</summary>
public static class DiceBoxRules
{
    public const int MaxDrawn = 40;

    public const string AllowRerollText = "Allow reroll";
    public const string RerollText = "Reroll";
    public const string RollText = "Roll";
    public const string ClearText = "Clear";

    public static string AddDieLabel(int size, int picked) => $"Add a d{size}, {picked} picked";

    public static string PickedText(int size, int count) => $"{count}d{size} ✕";

    public static string TakeOffLabel(int size) => $"Take off one d{size}";

    /// <summary>"Roll 2d6 + 1d8", small dice first; just "Roll" with nothing picked.</summary>
    public static string RollLabel(DicePicker picker) =>
        picker.TotalDice == 0
            ? RollText
            : $"{RollText} {string.Join(" + ", DiceExpression.Dice.Where(s => picker.Count(s) > 0).Select(s => $"{picker.Count(s)}d{s}"))}";
    public const string BonusUnknownText = "bonus unknown";
    public const string RerolledText = "rerolled";
    public const string RollsTitle = "Rolls";
    public const string AnonymousRoller = "A player";
    public const string TimeoutText = "No answer yet. Check the rolls before trying again.";

    private const string NotAllowedText = "You can't roll here.";
    private const string NotYourHeroText = "That hero isn't yours.";
    private const string NoRerollText = "It isn't allowed any more.";
    private const string InvalidText = "Pick at least one die.";
    private const string NotYourTurnText = "A death save is made once, on the hero's own turn.";
    private const string NoDeathSaveText = "That hero has no death save to make.";
    private const string NotCountedText = "Rolled, but the fight did not count it.";
    private const string SaveLostText = "The death save could not be counted. The DM can set the counts by hand.";
    private const string DroppedText = "dropped";
    private const string Separator = " · ";

    public const string OneWeaponText = "One weapon in hand";

    /// <summary>Whether the picked roll is a Dueling hero's damage with a melee weapon that is not two-handed: the box then
    /// asks "One weapon in hand" and the request always carries the answer.</summary>
    public static bool AsksDueling(CharacterSheet? sheet, IReadOnlyList<WeaponInfo> weapons, RollPurpose purpose) =>
        sheet is not null && purpose is { Kind: RollPurposeKind.WeaponDamage, Name: { } name }
        && RollBonuses.AsksDueling(sheet, weapons.FirstOrDefault(w => string.Equals(w.Name, name, StringComparison.OrdinalIgnoreCase)));

    /// <summary>What the picker says before the roll: what the chosen hero's exhaustion will do to it; null when nothing,
    /// and unless the picked dice hold exactly one d20 (with no dice picked there is no roll to speak about).</summary>
    public static string? ExhaustionLine(DndVersion edition, int level, DicePicker picker)
    {
        if (picker.HeroId is null || !picker.CanUseMode) return null;
        return ExhaustionRules.ForRoll(edition, level, picker.Purpose.Kind) is { } effect
            ? ExhaustionRules.RollText(effect.Level, effect.Penalty, picker.Mode == RollMode.Advantage)
            : null;
    }

    /// <summary>What the picker says before the roll when the chosen hero's load will hinder it; null when not, and
    /// unless the picked dice hold exactly one d20. <paramref name="ability"/> is the one the roll uses.</summary>
    public static string? HeavyLine(CarriedLoad? load, Ability? ability, DicePicker picker)
    {
        if (picker.HeroId is null || !picker.CanUseMode) return null;
        return CarryingRules.Hinders(load, ability) ? $"disadvantage: {CarryingRules.HeavyText}" : null;
    }

    /// <summary>What the picker says before the roll about the chosen hero's conditions: what they do to it, and the
    /// rules that depend on what the app does not know. Empty unless the picked dice hold exactly one d20.</summary>
    public static IReadOnlyList<string> ConditionLines(
        DndVersion edition, IReadOnlyList<Condition> marked, int currentHp, int maxHp, DicePicker picker)
    {
        if (picker.HeroId is null || !picker.CanUseMode) return [];

        var on = new HashSet<Condition>(marked);
        if (currentHp == 0 && maxHp > 0) on.Add(Condition.Unconscious);
        var save = picker.Purpose.Kind == RollPurposeKind.Save
                   && Enum.TryParse<Ability>(picker.Purpose.Name, ignoreCase: true, out var ability)
            ? ability
            : (Ability?)null;
        var roll = ConditionRules.ForRoll(edition, on, picker.Purpose.Kind, save);
        var effect = ConditionRules.RollText(roll.Advantage, roll.Disadvantage, roll.Fails, unknown: false);
        var reminders = ConditionRules.RollReminders(edition, on, picker.Purpose.Kind);
        return effect.Length == 0 ? reminders : [effect, .. reminders];
    }

    public static bool CanRoll(CampaignRole? role) => role is CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player;

    public static bool IsDm(CampaignRole? role) => role is CampaignRole.Owner or CampaignRole.CoDm;

    public static string Text(RollRefusal refusal) => refusal switch
    {
        RollRefusal.NotAllowed => NotAllowedText,
        RollRefusal.NotYourHero => NotYourHeroText,
        RollRefusal.NoReroll => NoRerollText,
        RollRefusal.Invalid => InvalidText,
        RollRefusal.LookOnly => LookOnlyException.Text,
        RollRefusal.NotYourTurn => NotYourTurnText,
        RollRefusal.NoDeathSave => NoDeathSaveText,
        RollRefusal.NotCounted => NotCountedText,
        RollRefusal.SaveLost => SaveLostText,
        _ => string.Empty,
    };

    /// <summary>The "For" choice as the picker shows it.</summary>
    public static string PurposeLabel(RollPurpose purpose) => purpose.Kind switch
    {
        RollPurposeKind.Skill => purpose.Name ?? RollService.FreeRollLabel,
        RollPurposeKind.Save => $"{purpose.Name} save",
        RollPurposeKind.Ability => $"{purpose.Name} check",
        RollPurposeKind.Initiative => "Initiative",
        RollPurposeKind.SpellAttack => "Spell attack",
        RollPurposeKind.WeaponAttack => $"{purpose.Name} attack",
        RollPurposeKind.WeaponDamage => $"{purpose.Name} damage",
        RollPurposeKind.Dm => RollService.DmName,
        RollPurposeKind.DeathSave => RollService.DeathSaveLabel,
        _ => RollService.FreeRollLabel,
    };

    public static RollLogPayload? PayloadOf(CampaignLogEntry entry)
    {
        try
        {
            return JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>A roll the DM made: no hero, rolled as "DM". The DM cannot reroll it.</summary>
    public static bool IsDmRoll(CampaignLogEntry entry) =>
        PayloadOf(entry) is { HeroId: null, Roller: RollService.DmName };

    /// <summary>What a pasted story made carries the "From a story" badge.</summary>
    public static bool FromStory(CampaignLogEntry entry) => entry.Kind switch
    {
        CampaignLogKind.Roll => PayloadOf(entry) is { FromStory: true },
        CampaignLogKind.Gift or CampaignLogKind.Reward or CampaignLogKind.Experience or CampaignLogKind.Stash
            or CampaignLogKind.Combat =>
            Marked(entry.PayloadJson),
        _ => false,
    };

    private sealed record StoryMark(bool FromStory);

    private static bool Marked(string payloadJson)
    {
        try
        {
            return JsonSerializer.Deserialize<StoryMark>(payloadJson) is { FromStory: true };
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>The DM may allow a reroll on the entries the table's rolls actor still tracks (<paramref name="allowableIds"/>)
    /// that have no allowance yet; a roll the actor forgot (restart, idle stop) can no longer be allowed.</summary>
    public static bool CanAllow(CampaignRole? role, CampaignLogEntry entry, IReadOnlySet<long> allowableIds, IReadOnlySet<long> allowedIds) =>
        IsDm(role) && allowableIds.Contains(entry.Id) && !allowedIds.Contains(entry.Id);

    public static bool CanReroll(long userId, CampaignLogEntry entry, IReadOnlySet<long> allowedIds) =>
        entry.UserId == userId && allowedIds.Contains(entry.Id);

    /// <summary>The Dice tab shows a badge with the newest total while another tab is open and the roll is not yet seen.</summary>
    public static bool ShowsBadge(string activeTab, long? newestId, long? seenId) =>
        activeTab != CampaignTableModel.DiceTab && newestId is not null && newestId != seenId;

    public static string Who(CampaignLogEntry entry) => PayloadOf(entry)?.Roller ?? AnonymousRoller;

    public static int TotalOf(CampaignLogEntry entry) => PayloadOf(entry)?.Total ?? 0;

    /// <summary>The total to show large (the box, the tab's badge); null for an automatic failure, which has none, and for
    /// a Cosmere test with a face still to be chosen.</summary>
    public static int? TotalShown(CampaignLogEntry entry) =>
        PayloadOf(entry) is { FailsFrom.Count: > 0 } or { Test: { Total: null } } ? null : TotalOf(entry);

    /// <summary>"d20 12 + 5 = 17"; sizes grouped, a dropped die named, the bonus as its own part. An old entry shows its stored breakdown.</summary>
    public static string Summary(CampaignLogEntry entry)
    {
        if (PayloadOf(entry) is not { } payload) return string.Empty;
        // A roll typed into a story may have neither dice nor breakdown: its total is all there is.
        if (payload.Pool is not { Count: > 0 } pool)
            return string.IsNullOrWhiteSpace(payload.Breakdown) ? payload.Total.ToString() : payload.Breakdown;

        var parts = pool.GroupBy(d => d.Size)
            .OrderBy(g => g.Key != DicePool.D20).ThenBy(g => g.Key)
            .Select(g => GroupText(g.Key, g.ToList()));
        var text = string.Join(" + ", parts);
        if (!payload.BonusUnknown && payload.Bonus is { } bonus and not 0)
            text += bonus > 0 ? $" + {bonus}" : $" - {-bonus}";
        if (payload.Buffs is { Count: > 0 } buffs)
            text += string.Concat(buffs.Select(b => $" + {RollBuffs.Text(b.Buff, b.Face)}"));
        text += $" = {payload.Total}";
        if (payload.Exhaustion is { } level)
            text += $", {ExhaustionRules.RollText(level, payload.ExhaustionPenalty, payload.AdvantageCancelled)}";
        var conditions = ConditionRules.RollText(
            payload.AdvantageFrom, payload.DisadvantageFrom, payload.FailsFrom, payload.ConditionsUnknown,
            payload.HeavyLoad, payload.AdvantageFromBoons);
        if (conditions.Length > 0)
            text += $", {conditions}";
        return payload.BonusUnknown ? $"{text}, {BonusUnknownText}" : text;
    }

    private static string GroupText(int size, IReadOnlyList<RolledDieLog> dice)
    {
        var name = dice.Count == 1 ? $"d{size}" : $"{dice.Count}d{size}";
        var kept = string.Join(", ", dice.Where(d => d.Kept).Select(d => d.Face));
        var dropped = string.Join(", ", dice.Where(d => !d.Kept).Select(d => d.Face));
        var text = $"{name} {kept}";
        return dropped.Length == 0 ? text : $"{text} ({dropped} {DroppedText})";
    }

    /// <summary>"Mira · Stealth · d20 12 + 5 = 17, rerolled".</summary>
    public static string HistoryLine(CampaignLogEntry entry)
    {
        var payload = PayloadOf(entry);
        var what = string.IsNullOrWhiteSpace(entry.Label) ? RollService.FreeRollLabel : entry.Label;
        var who = Who(entry);
        // A DM's roll without a text is labelled "DM" as well: said once.
        var line = what == who ? string.Join(Separator, who, Summary(entry)) : string.Join(Separator, who, what, Summary(entry));
        return payload is { Rerolled: true } ? $"{line}, {RerolledText}" : line;
    }

    /// <summary>The dice to draw, at most 40, in the stored order. An old entry has none to draw.</summary>
    public static IReadOnlyList<DrawnDie> DrawnDice(CampaignLogEntry entry) =>
        PayloadOf(entry) switch
        {
            { Test: { } test } => DrawnDie.Of(test),
            { Pool: { } pool } => [.. pool.Take(MaxDrawn).Select(d => new DrawnDie(d.Size, d.Face))],
            _ => [],
        };

    /// <summary>The felt tray is shown before the first roll and for a roll with dice to draw. A roll typed into a story,
    /// an automatic failure and an old entry have none: only their total and line are shown.</summary>
    public static bool ShowsTray(CampaignLogEntry? newest) => newest is null || DrawnDice(newest).Count > 0;

    /// <summary>"+N more" for the dice the box does not draw; null when all are drawn.</summary>
    public static string? MoreText(CampaignLogEntry entry) =>
        PayloadOf(entry)?.Pool is { Count: > MaxDrawn } pool ? $"+{pool.Count - MaxDrawn} more" : null;

    /// <summary>What a page has shown of a roll: its id and faces, so a reroll of the same entry counts as new, and so does
    /// another face kept in a Cosmere test.</summary>
    public static string Signature(CampaignLogEntry entry) =>
        $"{entry.Id}:{string.Join(",", DrawnDice(entry).Select(d => d.Out ? $"({d.Face})" : $"{d.Face}"))}";

    /// <summary>Only a roll that differs from the one on show is played; the first one a page sees is shown landed.</summary>
    public static bool ShouldAnimate(string? shown, string? newest) =>
        shown is not null && newest is not null && shown != newest;
}

/// <summary>The picker's choices. Component state: a live reload never replaces it.</summary>
public sealed class DicePicker
{
    private readonly Dictionary<int, int> _counts = [];
    private string _dmText = string.Empty;

    public RollMode Mode { get; private set; }

    public long? HeroId { get; set; }

    public RollPurpose Purpose { get; set; } = new(RollPurposeKind.Free, null);

    /// <summary>The DM's free text, cut at the longest purpose the server takes.</summary>
    public string DmText
    {
        get => _dmText;
        set => _dmText = value is { Length: > RollService.MaxPurposeLength } ? value[..RollService.MaxPurposeLength] : value ?? string.Empty;
    }

    public int Count(int size) => _counts.GetValueOrDefault(size);

    public int TotalDice => _counts.Values.Sum();

    public bool CanUseMode => Count(DicePool.D20) == 1;

    /// <summary>Adds or removes dice of one size: never below 0, never above 100 of a size or 100 in all.</summary>
    public void Add(int size, int delta)
    {
        if (!DiceExpression.Dice.Contains(size)) return;
        var next = Math.Clamp(Count(size) + delta, 0, DicePool.MaxPerSize);
        if (delta > 0 && TotalDice - Count(size) + next > DicePool.MaxDice)
            next = Math.Max(Count(size), DicePool.MaxDice - (TotalDice - Count(size)));
        _counts[size] = next;
        if (!CanUseMode) Mode = RollMode.Normal;
    }

    public void SetMode(RollMode mode) => Mode = CanUseMode ? mode : RollMode.Normal;

    public void Clear()
    {
        _counts.Clear();
        Mode = RollMode.Normal;
    }

    public bool CanSubmit(bool busy) => !busy && TotalDice > 0;

    /// <summary>A new hero has other skills and weapons: back to a free roll.</summary>
    public void ChooseHero(long? heroId)
    {
        if (HeroId == heroId) return;
        HeroId = heroId;
        Purpose = new RollPurpose(RollPurposeKind.Free, null);
    }

    /// <summary>After the player's heroes were read again: a hero that is gone is dropped, and the first one stands in.</summary>
    public void KeepOnlyHeroes(IReadOnlyList<long> heroIds)
    {
        if (HeroId is { } id && heroIds.Contains(id)) return;
        ChooseHero(heroIds.Count > 0 ? heroIds[0] : null);
    }

    /// <summary>The server rolls; this carries only counts, mode, hero and purpose. The DM has no hero and a free text.</summary>
    public RollRequest ToRequest(bool isDm, bool asksDueling = false)
    {
        var counts = _counts.Where(c => c.Value > 0).ToDictionary(c => c.Key, c => c.Value);
        if (isDm)
        {
            var text = DmText.Trim();
            return new RollRequest(counts, Mode, new RollPurpose(RollPurposeKind.Dm, text.Length == 0 ? null : text), null);
        }
        var purpose = HeroId is null ? new RollPurpose(RollPurposeKind.Free, null) : Purpose;
        // Asked: always true or false, never null (null makes the damage "bonus unknown"). Not asked: null.
        var buffs = Buffable ? RollBuffs.Applicable(TickedBuffs(), purpose.Kind) : [];
        return new RollRequest(counts, Mode, purpose, HeroId, asksDueling && HeroId is not null ? OneWeaponInHand : null,
            buffs.Count > 0 ? buffs.ToHashSet() : null);
    }

    private readonly Dictionary<long, bool> _oneWeapon = [];
    private readonly Dictionary<long, HashSet<RollBuff>> _buffs = [];

    /// <summary>Buffs ride only on a roll for a hero; the DM and free rolls get none.</summary>
    private bool Buffable => HeroId is not null && Purpose.Kind != RollPurposeKind.Dm;

    /// <summary>The buffs the current purpose can take, in a fixed order; empty without a hero.</summary>
    public IReadOnlyList<RollBuff> BuffChoices =>
        Buffable ? Enum.GetValues<RollBuff>().Where(b => RollBuffs.AppliesTo(b, Purpose.Kind)).ToList() : [];

    public bool IsBuffOn(RollBuff buff) => HeroId is { } id && _buffs.TryGetValue(id, out var set) && set.Contains(buff);

    /// <summary>Remembered per hero on this page only, whatever the purpose; only applicable ones are sent.</summary>
    public void SetBuff(RollBuff buff, bool on)
    {
        if (HeroId is not { } id) return;
        if (!_buffs.TryGetValue(id, out var set)) _buffs[id] = set = [];
        if (on) set.Add(buff);
        else set.Remove(buff);
    }

    private IReadOnlySet<RollBuff>? TickedBuffs() => HeroId is { } id && _buffs.TryGetValue(id, out var set) ? set : null;

    /// <summary>The "One weapon in hand" choice for the current hero: ticked until unticked, kept per hero on this page only.</summary>
    public bool OneWeaponInHand
    {
        get => HeroId is { } id ? _oneWeapon.GetValueOrDefault(id, true) : true;
        set
        {
            if (HeroId is { } id) _oneWeapon[id] = value;
        }
    }
}

/// <summary>Where the dice box is: a campaign's table (shared, logged) or off it, on the hero page's Simulate tab (one
/// own hero, nothing saved).</summary>
public enum DiceBoxMode { Table, Scratch }

/// <summary>What the box shows (read as the user) next to the picker. <see cref="ApplyReload"/> replaces the first only.</summary>
public sealed class DiceBoxState
{
    private string? _shown;
    private bool _loaded;

    public DicePicker Picker { get; } = new();

    public IReadOnlyList<CampaignLogEntry> History { get; private set; } = [];

    public IReadOnlySet<long> Allowed { get; private set; } = new HashSet<long>();

    public IReadOnlySet<long> AllowableIds { get; private set; } = new HashSet<long>();

    public CampaignLogEntry? Newest => History.Count > 0 ? History[0] : null;

    /// <summary>The rolls made off the table (newest first), kept only in this page; the same play rule as a table read.</summary>
    public bool ApplyLocal(IReadOnlyList<CampaignLogEntry> history) =>
        ApplyReload(new TableRolls(history, new HashSet<long>(), new HashSet<long>()));

    /// <summary>Takes a fresh read of the rolls (null: no access). Returns true when the newest roll is new to this page and
    /// should be played; the picker is left exactly as it is.</summary>
    public bool ApplyReload(TableRolls? rolls)
    {
        History = rolls?.History ?? [];
        Allowed = rolls?.RerollAllowedFor ?? new HashSet<long>();
        AllowableIds = rolls?.AllowableIds ?? new HashSet<long>();
        var signature = Newest is { } newest ? DiceBoxRules.Signature(newest) : null;
        // The first read of a page shows the newest roll landed; after that a roll that differs from the one on show plays.
        var animate = _loaded && signature is not null && (_shown is null || DiceBoxRules.ShouldAnimate(_shown, signature));
        _loaded = true;
        _shown = signature;
        return animate;
    }
}