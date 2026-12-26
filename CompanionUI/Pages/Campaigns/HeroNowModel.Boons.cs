using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>A used slot a bonus can give back: its level, and whether it is a Pact Magic slot.</summary>
public sealed record BoonSlot(int Level, bool Pact = false);

// The Bastion's bonuses and the spell a bonus casts.
public abstract partial class HeroNowModel
{
    private long _spellAsks; // only the latest ask for a spell's text is taken

    public IReadOnlyList<ActiveBoon> Boons => Now?.Now.Boons ?? [];

    /// <summary>Who changes the hero uses its bonuses; in a running fight that is at the table only.</summary>
    public bool CanUseBoon(ActiveBoon boon) => CanChangeNow && boon.Boon.UsesLeft > 0;

    // The Owner and Co-DMs; the server checks the role again.
    public bool CanDropBoons =>
        CanChangeNow && Shown?.CampaignId is not null && _rights is { CanRunSessionPrep: true };

    /// <summary>The slot bonus that waits for the slot to give back.</summary>
    public string? SlotAsked { get; private set; }

    /// <summary>The bonus whose taking away waits for the yes.</summary>
    public string? DropAsked { get; private set; }

    /// <summary>The used slots the bonus reaches.</summary>
    public IReadOnlyList<BoonSlot> BoonSlots(ActiveBoon boon)
    {
        if (Now is not { Now: var now } || boon.Bonus.Effect.MaxSlotLevel is not { } max) return [];
        List<BoonSlot> slots =
            [.. now.Slots.Where(s => s.Left < s.Total && s.SlotLevel <= max).Select(s => new BoonSlot(s.SlotLevel))];
        if (now.Pact is { } pact && pact.Left < pact.Total && pact.SlotLevel <= max)
            slots.Add(new BoonSlot(pact.SlotLevel, Pact: true));
        return slots;
    }

    /// <summary>One use; a slot bonus asks for the slot first.</summary>
    public Task UseBoonAsync(ActiveBoon boon)
    {
        if (!CanUseBoon(boon) || _now.Busy) return Task.CompletedTask;
        CancelBoon();
        if (boon.Bonus.Effect.Kind != BonusEffectKind.Slot) return StepAsync(new HeroStep.UseBoon(boon.Boon.Key));
        _now.Clear();
        SlotAsked = boon.Boon.Key;
        return Task.CompletedTask;
    }

    public Task UseBoonSlotAsync(BoonSlot slot)
    {
        if (SlotAsked is not { } key || _now.Busy) return Task.CompletedTask;
        CancelBoon();
        return StepAsync(new HeroStep.UseBoon(key, slot.Level, slot.Pact));
    }

    public void AskDropBoon(string key)
    {
        if (!CanDropBoons || _now.Busy) return;
        _now.Clear();
        CancelBoon();
        DropAsked = key;
    }

    public Task DropBoonAsync()
    {
        if (DropAsked is not { } key || !CanDropBoons || _now.Busy) return Task.CompletedTask;
        CancelBoon();
        return StepAsync(new HeroStep.DropBoon(key));
    }

    public void CancelBoon() => (SlotAsked, DropAsked) = (null, null);

    // ----- the spell popup ------------------------------------------------------------------------------------------

    /// <summary>The books the hero's spells are read from.</summary>
    protected abstract DndVersion SpellEdition { get; }

    // The spell whose book entry the popup shows, or null when it is closed.
    public string? SpellOpen { get; private set; }
    public SpellInfo? SpellInfo { get; private set; }
    public bool SpellLoading { get; private set; }

    public async Task OpenSpellAsync(string name)
    {
        var ask = ++_spellAsks;
        SpellOpen = name;
        SpellInfo = null;
        SpellLoading = true;
        SpellInfo? info = null;
        try
        {
            info = await source.SpellAsync(name, SpellEdition, CancellationToken.None);
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Hero page: looking up the spell {Spell} for hero {HeroId} failed", name, _heroId);
        }

        if (ask != _spellAsks) return; // another spell was opened, or the popup closed, while this one was looked up
        SpellInfo = info;
        SpellLoading = false;
    }

    public void CloseSpell()
    {
        _spellAsks++;
        SpellOpen = null;
        SpellInfo = null;
        SpellLoading = false;
    }
}