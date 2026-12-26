using DndMcpAICsharpFun.Features.Campaigns.Rests;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

// The choices at the end of a short rest. What is chosen lives here, so a live reload, which replaces Now, leaves it
// alone.
public sealed partial class HeroPageModel
{
    private readonly Dictionary<(string Key, int Level), int> _slotPicks = [];
    private readonly HashSet<string> _pointPicks = [];
    private bool _extraDie;
    private DateTime? _choicesFor; // the open short rest the choices were made in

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
        return new ShortRestOptions(slots, points, UsesExtraDie, RestsThereShort);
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
        ShortInBastion = false;
    }

    private void ForgetChoices()
    {
        _choicesFor = null;
        DropChoices();
    }
}
