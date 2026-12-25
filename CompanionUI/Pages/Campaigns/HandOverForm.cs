using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>A hero of the campaign something may be given to.</summary>
public sealed record HandOverTaker(long Id, string Name);

/// <summary>The "Give to…" form: what is given (an equipment line, or coins when there is none), to whom and how much.
/// </summary>
public sealed class HandOverForm(EquipmentLine? line, IReadOnlyList<HandOverTaker> takers)
{
    public const string OpenText = "Give to…";
    public const string GiveText = "Give";
    public const string ChooseText = "Choose a hero";
    public const string SecretNote = "It stays secret. You won't see it on the other hero.";
    public const string GoneText = "This item is not here any more.";
    public const string NumberText = "Type a whole number, 1 or more.";
    public const string NotEnoughText = "There isn't that much.";
    public const string ListFailedText = "The heroes couldn't be read. Try again.";
    public const string FailedText = "It couldn't be given. Try again.";

    public EquipmentLine? Line { get; set; } = line;
    public IReadOnlyList<HandOverTaker> Takers { get; set; } = takers;

    /// <summary>The picked hero; 0 while none is. The only other hero is picked already.</summary>
    public long TakerId { get; set; } = takers.Count == 1 ? takers[0].Id : 0;

    public HandOverTaker? Taker => Takers.FirstOrDefault(t => t.Id == TakerId);

    /// <summary>What is typed as the number.</summary>
    public string Quantity { get; set; } = "1";

    public Coin Coin { get; set; } = Coin.Gold;

    public bool Shows(EquipmentLine other) => Line is { } given
        && string.Equals(given.Name.Trim(), other.Name.Trim(), StringComparison.OrdinalIgnoreCase)
        && given.Carried == other.Carried && given.Weight == other.Weight && given.Secret == other.Secret;

    public static string ItemDoneText(string item, int quantity, string taker) =>
        quantity == 1 ? $"{item} went to {taker}." : $"{quantity} × {item} went to {taker}.";

    public static string CoinDoneText(Coin coin, int amount, string taker)
    {
        var unit = coin switch
        {
            Coin.Copper => "cp",
            Coin.Silver => "sp",
            Coin.Electrum => "ep",
            Coin.Gold => "gp",
            Coin.Platinum => "pp",
            _ => throw new ArgumentOutOfRangeException(nameof(coin), coin, "Unknown coin."),
        };
        return $"{amount} {unit} went to {taker}.";
    }

    /// <summary>Why nothing was given; null when it was.</summary>
    public static string? Refusal(HandOverResult result, string taker) => result switch
    {
        HandOverResult.Given => null,
        HandOverResult.Worn => "It is worn. Take it off first (Edit).",
        HandOverResult.Attuned => "The hero is attuned to it. End the attunement first (Edit).",
        HandOverResult.CannotTake => $"{taker} can't take that now.",
        HandOverResult.NotEnough => NotEnoughText,
        HandOverResult.Changed => "The hero was changed. Look again and give it once more.",
        HandOverResult.InFight => HeroNowPanelRules.InFightText,
        HandOverResult.Unreadable => UnreadableSheetException.Text,
        HandOverResult.NotAllowed => "You can't give that any more. Reload the page.",
        _ => throw new ArgumentOutOfRangeException(nameof(result), result, "Unknown result."),
    };
}