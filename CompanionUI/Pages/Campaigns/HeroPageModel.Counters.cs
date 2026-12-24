using System.Globalization;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

// The counters of the "Now" panel and the choices at the end of a short rest. What is typed or chosen lives here, so a
// live reload, which replaces Now, leaves it alone.
public sealed partial class HeroPageModel
{
    private UiAction _counter = new();
    private readonly Dictionary<string, string> _useAmounts = [];
    private readonly Dictionary<(string Key, int Level), int> _slotPicks = [];
    private readonly HashSet<string> _pointPicks = [];
    private bool _extraDie;
    private DateTime? _choicesFor; // the open short rest the choices were made in

    /// <summary>The save button of the own counter form.</summary>
    public UiAction CounterAction => _counter;

    /// <summary>The open own counter form, or null.</summary>
    public OwnCounterForm? CounterForm { get; private set; }

    public bool EditedCounterGone => CounterForm is { Id: { } id } && Now is { Now.Features.Counters: var counters }
        && counters.All(c => c.Key != id);

    /// <summary>The own counter whose removal is asked about.</summary>
    public string? RemoveAsked { get; private set; }

    public string UseAmount(string key) => _useAmounts.GetValueOrDefault(key, "");

    public void TypeUseAmount(string key, string text) => _useAmounts[key] = text;

    public Task SpendUseAsync(HeroCounter counter) => UseAsync(counter, n => new HeroStep.SpendUse(counter.Key, n));

    public Task RestoreUseAsync(HeroCounter counter) => UseAsync(counter, n => new HeroStep.RestoreUse(counter.Key, n));

    private Task UseAsync(HeroCounter counter, Func<int, HeroStep> change)
    {
        var key = counter.Key;
        var typed = HeroCounterTexts.TakesAmount(counter) ? UseAmount(key) : "";
        var amount = 1;
        if (typed.Trim().Length > 0 && !Number(typed, 1, HeroStateRules.MaxAmount, out amount))
        {
            return _now.RunAsync(() => Task.FromResult<string?>(HeroNowPanelRules.InvalidAmountText), NowOptions());
        }

        var open = _opens;
        return TakeAsync(
            change(amount),
            () =>
            {
                if (open == _opens && UseAmount(key) == typed) _useAmounts.Remove(key);
            },
            refusal => refusal == StepRefusal.NothingLeft && amount > 1
                ? HeroCounterTexts.NotEnoughText
                : HeroNowPanelRules.RefusalText(refusal));
    }

    private static bool Number(string text, int least, int most, out int number) =>
        int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out number)
        && number >= least && number <= most;

    public void OpenCounterForm(string name = "")
    {
        if (_counter.Busy) return;
        _counter.Clear();
        RemoveAsked = null;
        CounterForm = new OwnCounterForm { Name = name };
    }

    public void EditCounter(HeroCounter counter)
    {
        if (_counter.Busy) return;
        _counter.Clear();
        RemoveAsked = null;
        CounterForm = new OwnCounterForm
        {
            Id = counter.Key,
            Name = counter.Name,
            Uses = counter.Max?.ToString(CultureInfo.InvariantCulture) ?? "",
            ShortRest = OwnCounterForm.ChoiceOf(counter.ShortRest),
            ShortNumber = OwnCounterForm.NumberOf(counter.ShortRest),
            LongRest = OwnCounterForm.ChoiceOf(counter.LongRest),
            LongNumber = OwnCounterForm.NumberOf(counter.LongRest),
        };
    }

    public void CloseCounterForm()
    {
        if (_counter.Busy) return;
        _counter.Clear();
        CounterForm = null;
    }

    public async Task SaveCounterAsync()
    {
        if (CounterForm is not { } form) return;
        var heroId = _heroId;
        var open = _opens;
        var options = new UiActionOptions(
            HeroNowPanelRules.FailedText, ex => log.LogWarning(ex, "Saving a counter of hero {HeroId} failed", heroId))
        {
            After = () => open == _opens ? ReadNowAsync() : Task.CompletedTask,
        };
        await _counter.RunAsync(async () =>
        {
            var name = form.Name.Trim();
            if (name.Length is 0 or > FeatureUseRules.MaxOwnName)
                return HeroNowPanelRules.RefusalText(StepRefusal.BadName);
            if (!Number(form.Uses, 1, FeatureUseRules.MaxOwnUses, out var max)
                || Back(form.ShortRest, form.ShortNumber) is not { } shortRest
                || Back(form.LongRest, form.LongNumber) is not { } longRest)
            {
                return HeroCounterTexts.UsesText;
            }

            // A counter someone removed is added again: the form says so before the press.
            var id = EditedCounterGone ? null : form.Id;
            HeroStep step = id is null
                ? new HeroStep.AddOwnCounter(name, max, shortRest, longRest)
                : new HeroStep.ChangeOwnCounter(id, name, max, shortRest, longRest);
            var refusal = (await source.StepAsync(heroId, step, CancellationToken.None)).Refusal;
            if (refusal == StepRefusal.None)
            {
                if (ReferenceEquals(CounterForm, form)) CounterForm = null;
                return null;
            }

            return id is not null && refusal == StepRefusal.NothingLeft
                ? HeroCounterTexts.RemovedText
                : HeroNowPanelRules.RefusalText(refusal);
        }, options);
    }

    private static UsesBack? Back(BackChoice choice, string number) => choice switch
    {
        BackChoice.All => new UsesBack(All: true),
        BackChoice.Number => Number(number, 1, FeatureUseRules.MaxOwnUses, out var n) ? new UsesBack(Number: n) : null,
        _ => new UsesBack(),
    };

    public void AskRemoveCounter(string id)
    {
        _now.Clear();
        RemoveAsked = id;
    }

    public void CancelRemoveCounter() => RemoveAsked = null;

    public Task RemoveCounterAsync(string id)
    {
        if (_now.Busy) return Task.CompletedTask;
        RemoveAsked = null;
        return TakeAsync(
            new HeroStep.RemoveOwnCounter(id), null,
            refusal => refusal == StepRefusal.NothingLeft
                ? HeroCounterTexts.GoneText
                : HeroNowPanelRules.RefusalText(refusal));
    }

    // ----- the choices at the end of a short rest ----------------------------------------------------------------

    /// <summary>Used slots of a level, as they are now.</summary>
    public int SlotsUsed(int slotLevel) =>
        Now?.Now.Slots.FirstOrDefault(s => s.SlotLevel == slotLevel) is { } slot ? slot.Total - slot.Left : 0;

    public int SlotPick(SlotChoice choice, int slotLevel) => Picks().GetValueOrDefault((choice.Key, slotLevel));

    public int LevelsLeft(SlotChoice choice) =>
        choice.Levels - Picks().Where(p => p.Key.Key == choice.Key).Sum(p => p.Key.Level * p.Value);

    public bool CanPickSlot(SlotChoice choice, int slotLevel) =>
        slotLevel <= choice.UpTo && slotLevel <= LevelsLeft(choice)
        && SlotsUsed(slotLevel) > Picks().Where(p => p.Key.Level == slotLevel).Sum(p => p.Value);

    public void PickSlot(SlotChoice choice, int slotLevel, int by)
    {
        if (by > 0 && !CanPickSlot(choice, slotLevel)) return;
        _slotPicks[(choice.Key, slotLevel)] = Math.Max(0, SlotPick(choice, slotLevel) + by);
    }

    // What is chosen, cut to what still fits: slots another press gave back and uses that are gone drop out.
    private Dictionary<(string Key, int Level), int> Picks()
    {
        var picks = new Dictionary<(string Key, int Level), int>();
        var taken = new Dictionary<int, int>();
        foreach (var choice in Now?.Rest?.SlotChoices ?? [])
        {
            var left = choice.Levels;
            for (var level = 1; level <= choice.UpTo; level++)
            {
                var number = Math.Min(
                    _slotPicks.GetValueOrDefault((choice.Key, level)),
                    Math.Min(SlotsUsed(level) - taken.GetValueOrDefault(level), left / level));
                if (number <= 0) continue;
                picks[(choice.Key, level)] = number;
                taken[level] = taken.GetValueOrDefault(level) + number;
                left -= number * level;
            }
        }

        return picks;
    }

    public bool PicksPoints(string key) => _pointPicks.Contains(key);

    public void SetPoints(string key, bool on)
    {
        if (on) _pointPicks.Add(key);
        else _pointPicks.Remove(key);
    }

    // Only once a Hit Die was rolled in this rest.
    public bool CanUseExtraDie => Now?.Rest is { ExtraDie: not null, Open.Rolls.Count: > 0 };

    public bool UsesExtraDie => _extraDie && CanUseExtraDie;

    public void SetExtraDie(bool on) => _extraDie = on;

    private ShortRestOptions ShortOptions()
    {
        var slots = Picks().GroupBy(p => p.Key.Key).ToDictionary(
            g => g.Key,
            g => (IReadOnlyDictionary<int, int>)g.ToDictionary(p => p.Key.Level, p => p.Value));
        var points = (Now?.Rest?.PointChoices ?? []).Select(c => c.Key).Where(_pointPicks.Contains).ToList();
        return new ShortRestOptions(slots, points, UsesExtraDie);
    }

    // Another rest (or none) starts with nothing chosen.
    private void ChoicesBelongTo(DateTime? rest)
    {
        if (rest == _choicesFor) return;
        _choicesFor = rest;
        DropChoices();
    }

    private void DropChoices()
    {
        _slotPicks.Clear();
        _pointPicks.Clear();
        _extraDie = false;
    }

    private void ForgetCounters()
    {
        _counter = new();
        _useAmounts.Clear();
        CounterForm = null;
        RemoveAsked = null;
        _choicesFor = null;
        DropChoices();
    }
}

public enum BackChoice { Nothing, All, Number }

/// <summary>The own counter form as typed. By default a long rest gives all back and a short rest nothing.</summary>
public sealed class OwnCounterForm
{
    /// <summary>The counter being edited; null for a new one.</summary>
    public string? Id { get; init; }

    public string Name { get; set; } = "";
    public string Uses { get; set; } = "";
    public BackChoice ShortRest { get; set; } = BackChoice.Nothing;
    public string ShortNumber { get; set; } = "1";
    public BackChoice LongRest { get; set; } = BackChoice.All;
    public string LongNumber { get; set; } = "1";

    public static BackChoice ChoiceOf(UsesBack back) =>
        back.All ? BackChoice.All : back.Number > 0 ? BackChoice.Number : BackChoice.Nothing;

    public static string NumberOf(UsesBack back) =>
        Math.Max(1, back.Number).ToString(CultureInfo.InvariantCulture);
}
