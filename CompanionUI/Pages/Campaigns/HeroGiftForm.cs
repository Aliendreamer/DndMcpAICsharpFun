using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>What the "Give magic item" form reads: the edition's magic items and the books' guide for the hero's level.</summary>
public sealed record GiftRead(IReadOnlyList<GiftItem> Items, string Guide);

/// <summary>The "Give magic item" form: the list narrowed by name and rarity, and the item picked.</summary>
public sealed class HeroGiftForm(GiftRead read)
{
    public const string OpenText = "Give magic item";
    public const string GuideNote = "This is only a guide: give what fits your story.";
    public const string ListFailedText = "The magic items couldn't be read. Try again.";
    public const string FailedText = "The item couldn't be given. Try again.";
    public const string NoneText = "The books on file have no magic items for this edition.";
    public const string NotLoadedText = "The item list is not loaded.";
    public const string SecretText = "Only for the DM and this hero";
    public const string SecretNote = "Armour class and bonuses still show.";
    public const string RevealText = "Reveal";
    public const string RevealFailedText = "The item couldn't be revealed. Try again.";

    public string Guide => read.Guide;
    public bool Any => read.Items.Count > 0;

    public string Search { get; set; } = "";
    public string Rarity { get; set; } = "";
    /// <summary>Only items whose kind has this word in it, such as "Weapon"; empty for every kind.</summary>
    public string Kind { get; set; } = "";
    public bool Secret { get; set; }
    public string? Item { get; private set; }

    public IReadOnlyList<string> Rarities { get; } =
        [.. read.Items.Select(i => i.Rarity).Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase)];

    public IReadOnlyList<GiftItem> Shown =>
    [
        .. read.Items.Where(i => i.Name.Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase)
            && (Rarity.Length == 0 || i.Rarity == Rarity)
            && i.Kind.Contains(Kind, StringComparison.OrdinalIgnoreCase)),
    ];

    public void Pick(string name) => Item = name;

    public static string DoneText(string item, string hero) => $"{item} is in {hero}'s equipment.";

    /// <summary>Why nothing was revealed; null when it was.</summary>
    public static string? RevealRefusal(GiftResult result) => result switch
    {
        GiftResult.Given => null,
        GiftResult.InFight => HeroNowPanelRules.InFightText,
        GiftResult.Unreadable => UnreadableSheetException.Text,
        _ => "That can't be revealed any more. Reload the page.",
    };

    /// <summary>Why nothing was given; null when it was.</summary>
    public static string? Refusal(GiftResult result) => result switch
    {
        GiftResult.Given => null,
        GiftResult.InFight => HeroNowPanelRules.InFightText,
        GiftResult.Changed => "The hero was changed just now. Try again.",
        GiftResult.Unreadable => UnreadableSheetException.Text,
        GiftResult.NotAnItem => "That item is not in the books on file.",
        GiftResult.NotAllowed => "You can't give this hero anything any more. Reload the page.",
        _ => throw new ArgumentOutOfRangeException(nameof(result), result, "Unknown result."),
    };
}