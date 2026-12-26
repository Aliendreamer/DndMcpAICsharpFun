using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>
/// The choices of the hero page's Simulate tab and the line about the picked roll. It is one hero's: another hero gets
/// another model. Nothing is saved; <paramref name="preview"/> asks what a roll would be without rolling it.
/// </summary>
public sealed class SimulateModel(Func<RollRequest, SimulatedHero, Task<RollPreview?>> preview, Action<Exception> failed)
{
    public const string FailedText = "What the roll would be couldn't be worked out.";

    /// <summary>The conditions to tick; exhaustion has its level instead.</summary>
    public static IReadOnlyList<Condition> Toggles { get; } =
        [.. Enum.GetValues<Condition>().Where(c => c != Condition.Exhaustion)];

    private readonly LatestRead _previews = new();
    private HeroNow? _now; // the newest read of the hero; the choices follow it only on asking
    private bool _opened;
    private RollRequest? _request;

    public SimulatedHero Simulated { get; private set; } = new(new HashSet<Condition>(), 0);

    public IReadOnlySet<Condition> Conditions => Simulated.Conditions;

    public int Exhaustion => Simulated.Exhaustion;

    /// <summary>What the picked roll would be, then the rules the app cannot apply; empty with nothing to say.</summary>
    public IReadOnlyList<string> Lines { get; private set; } = [];

    /// <summary>The hero was read. The first read gives the choices; a later one only waits for
    /// <see cref="AsNowAsync"/>.</summary>
    public void Follow(HeroNow? now)
    {
        if (now is null) return;
        _now = now;
        if (_opened) return;
        TakeNow();
    }

    public Task AsNowAsync()
    {
        TakeNow();
        return RefreshAsync();
    }

    public Task ToggleAsync(Condition condition)
    {
        var on = new HashSet<Condition>(Conditions);
        if (!on.Remove(condition)) on.Add(condition);
        return ChooseAsync(on, Exhaustion);
    }

    public Task SetExhaustionAsync(int level) =>
        ChooseAsync(Conditions, Math.Clamp(level, 0, HeroStateRules.MaxExhaustion));

    public Task PickedAsync(RollRequest request)
    {
        _request = request;
        return RefreshAsync();
    }

    /// <summary>Asks again; an answer to an earlier question that arrives later is dropped.</summary>
    public async Task RefreshAsync()
    {
        var ticket = _previews.Begin();
        if (_request is not { } request)
        {
            _previews.Accept(ticket);
            Lines = [];
            return;
        }
        IReadOnlyList<string> lines;
        try
        {
            lines = await preview(request, Simulated) is { } answer ? Describe(request, answer) : [];
        }
        catch (Exception ex)
        {
            failed(ex);
            lines = [FailedText];
        }
        if (_previews.Accept(ticket)) Lines = lines;
    }

    /// <summary>"d20 + 5 with disadvantage: Poisoned", "fails: Paralyzed", "d20, bonus unknown", then the
    /// reminders. Empty while neither dice nor a roll to make are picked.</summary>
    public static IReadOnlyList<string> Describe(RollRequest request, RollPreview preview)
    {
        var dice = DiceText(request);
        if (dice is null) return [];
        var conditions = preview.Conditions;
        if (conditions.Fails.Count > 0)
            return [ConditionRules.RollText(null, null, conditions.Fails, unknown: false), .. preview.Reminders];

        var line = dice;
        if (preview.Bonus is { } bonus and not 0) line += bonus > 0 ? $" + {bonus}" : $" - {-bonus}";
        var exhaustion = preview.Exhaustion;
        if (exhaustion is { Penalty: > 0 }) line += $" - {exhaustion.Penalty}";
        foreach (var buff in RollBuffs.Applicable(request.Buffs, request.Purpose.Kind))
        {
            var (size, sign) = RollBuffs.Die(buff);
            line += $" {(sign < 0 ? '-' : '+')} d{size} ({RollBuffs.Label(buff)})";
        }

        List<string> advantage = [.. conditions.Advantage.Select(c => c.ToString()), .. preview.BoonAdvantage];
        List<string> disadvantage = [.. conditions.Disadvantage.Select(c => c.ToString())];
        if (exhaustion is { Disadvantage: true }) disadvantage.Add(ExhaustionRules.Note(exhaustion.Level));
        if (preview.HeavyLoad) disadvantage.Add(CarryingRules.HeavyText);
        List<string> reasons = [];
        if (preview.Mode == RollMode.Advantage)
        {
            line += " with advantage";
            reasons = advantage;
        }
        else if (preview.Mode == RollMode.Disadvantage)
        {
            line += " with disadvantage";
            reasons = disadvantage;
        }
        var cancel = preview.Mode == RollMode.Normal && advantage.Count + disadvantage.Count > 0;
        if (cancel) reasons = [.. advantage, .. disadvantage];
        if (exhaustion is { Penalty: > 0 }) reasons.Add(ExhaustionRules.Note(exhaustion.Level));
        if (preview.Bonus is null) line += $", {DiceBoxRules.BonusUnknownText}";
        if (cancel) line += ", advantage and disadvantage cancel";
        if (reasons.Count > 0) line += $": {string.Join(" and ", reasons)}";
        return [line, .. preview.Reminders];
    }

    private static string? DiceText(RollRequest request)
    {
        var picked = request.Counts.Where(c => c.Value > 0)
            .OrderBy(c => c.Key != DicePool.D20).ThenBy(c => c.Key)
            .Select(c => c.Value == 1 ? $"d{c.Key}" : $"{c.Value}d{c.Key}")
            .ToList();
        if (picked.Count > 0) return string.Join(" + ", picked);
        return request.Purpose.Kind switch
        {
            RollPurposeKind.Free => null,
            RollPurposeKind.WeaponDamage => "damage",
            _ => "d20",
        };
    }

    private void TakeNow()
    {
        if (_now is not { } now) return;
        _opened = true;
        var on = new HashSet<Condition>(now.Conditions);
        if (now.CurrentHp == 0 && now.MaxHp > 0) on.Add(Condition.Unconscious);
        Simulated = new SimulatedHero(on, now.Exhaustion);
    }

    private Task ChooseAsync(IReadOnlySet<Condition> conditions, int exhaustion)
    {
        _opened = true; // a choice made is not replaced by a first read that comes late
        Simulated = new SimulatedHero(conditions, exhaustion);
        return RefreshAsync();
    }
}