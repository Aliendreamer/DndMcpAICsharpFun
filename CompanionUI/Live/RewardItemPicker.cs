using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The item list opened for one line of a reward, or to add one.</summary>
public sealed class RewardItemPicker(ITreasureSource treasure, IEquipmentCatalog catalog, ILogger log)
{
    // Bumped by every opening and closing: a list that arrives for an older one is dropped.
    private int _opening;

    public HeroGiftForm? Form { get; private set; }
    /// <summary>The line the pick replaces; null to add one.</summary>
    public int? At { get; private set; }
    /// <summary>The name on that line.</summary>
    public string? Replaces { get; private set; }

    /// <summary>Opens the list, on the kind and bonus when the line is an open item ("+1 Weapon").</summary>
    /// <returns>Why the list couldn't be read; null when it was, or when a newer opening or closing came first.</returns>
    public async Task<string?> OpenAsync(int? at, string? line, DndVersion edition, CancellationToken ct)
    {
        var mine = ++_opening;
        try
        {
            var items = await catalog.GetAsync(edition, ct);
            var form = new HeroGiftForm(new GiftRead(MagicItemGifts.Of(items), ""));
            if (line is not null
                && TreasureRules.Open(line, ItemNames.Of(items, await treasure.GetAsync(ct), edition)) is { } open)
            {
                form.Kind = open.Kind;
                form.Rarity = $"+{open.Bonus}";
            }

            if (mine != _opening) return null;
            (Form, At, Replaces) = (form, at, line);
            return null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            log.LogWarning(ex, "Reading the magic items for a reward failed");
            return mine == _opening ? HeroGiftForm.ListFailedText : null;
        }
    }

    public void Close()
    {
        _opening++;
        (Form, At, Replaces) = (null, null, null);
    }
}