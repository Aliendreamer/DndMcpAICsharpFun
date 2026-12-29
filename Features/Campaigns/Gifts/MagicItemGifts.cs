using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Features.Campaigns.Gifts;

/// <summary>A magic item the DM can give.</summary>
public sealed record GiftItem(string Name, string Kind, string Rarity);

/// <summary>What a gift leaves in the campaign's log; who gave it is the entry's user.</summary>
/// <param name="Encounter">The encounter whose reward it came from; null for a gift of the DM's own.</param>
/// <param name="Item">The name alone: revealing a secret one matches the sheet by it.</param>
public sealed record GiftLogPayload(
    long HeroId, string Hero, string Item, string? Encounter = null, int Quantity = 1, bool FromStory = false, bool Cosmere = false);

/// <summary>Which items are gifts, and the books' guide in words. Pure.</summary>
public static class MagicItemGifts
{
    private const string Mundane = "Mundane";

    /// <summary>The named magic items, and every ordinary weapon, armour and shield with each +N the books offer for it (the
    /// books list those as one entry, "Weapon, +1, +2, or +3").</summary>
    public static IReadOnlyList<GiftItem> Of(IReadOnlyList<CatalogItem> catalog)
    {
        var named = catalog.Where(i => i.Magic && i.Bonuses is null && i.Rarity != Mundane)
            .Select(i => new GiftItem(i.Name, i.Category, i.Rarity));
        var generic = catalog.Where(i => i.PlusKind is not null).GroupBy(i => i.PlusKind!).SelectMany(kind =>
        {
            var bonuses = EquipmentCatalog.BonusesFor(catalog, kind.Key);
            return from item in kind
                   from bonus in bonuses
                   select new GiftItem(MagicVariantName.Compose(item.Name, bonus), item.Category, $"+{bonus}");
        });
        return [.. named.Concat(generic).DistinctBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
            .OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>How many items the books suggest for a hero who starts at this level.</summary>
    /// <param name="rows">The rows for the level: none, one, or one for each kind of campaign that has any.</param>
    public static string GuideText(bool booksHaveGuide, int level, IReadOnlyList<MagicItemGuideRow> rows)
    {
        if (!booksHaveGuide) return "The books on file have no guide for magic items by level.";
        if (rows.Count == 0) return $"The books suggest no magic items at level {level}.";
        var lead = $"The books suggest at level {level}: ";
        if (rows.FirstOrDefault(r => r.Campaign is null) is { } all) return $"{lead}{Counts(all)}.";
        return lead + string.Join("; ", Enum.GetValues<MagicCampaign>().Select(kind =>
            $"{Name(kind)} campaign {(rows.FirstOrDefault(r => r.Campaign == kind) is { } row ? Counts(row) : "none")}")) + ".";
    }

    private static string Name(MagicCampaign kind) => kind switch
    {
        MagicCampaign.Low => "low magic",
        MagicCampaign.Standard => "standard",
        MagicCampaign.High => "high magic",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown kind of campaign."),
    };

    private static string Counts(MagicItemGuideRow row)
    {
        (int Count, string Rarity)[] counts =
            [(row.Common, "common"), (row.Uncommon, "uncommon"), (row.Rare, "rare"), (row.VeryRare, "very rare")];
        var some = counts.Where(c => c.Count > 0).Select(c => $"{c.Count} {c.Rarity}").ToList();
        return some.Count == 0 ? "none" : string.Join(", ", some);
    }

    /// <summary>The log's words; null when the entry can't be read.</summary>
    public static LogText? Read(string payloadJson)
    {
        if (JsonSerializer.Deserialize<GiftLogPayload>(payloadJson) is not { Item: { } item, Hero: { } hero } gift)
            return null;
        var what = gift.Quantity > 1 ? $"{item} ×{gift.Quantity}" : item;
        // A story, and the DM of a Cosmere campaign, also hand out things that are not magic.
        return new LogText(
            gift.FromStory || gift.Cosmere ? "Item" : "Magic item",
            gift.Encounter is { } from ? $"{what} for {hero} from {from}" : $"{what} for {hero}");
    }
}