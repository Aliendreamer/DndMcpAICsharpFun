using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>What the Game table's aura switches show and who sees a switch, as pure functions. The database (row-level
/// security) is the real gate; this only hides switches a user could not use.</summary>
public static class AuraPanelRules
{
    public const string AuraOnText = "Aura: on";
    public const string AuraOffText = "Aura: off";
    public const string InAuraText = "In aura";
    public const string PartyTitle = "Aura of Protection";
    public const string RefusedText = "That change was refused.";

    /// <summary>The panel is shown only when a hero of the party has the aura. It asks the same sheets the rows are drawn
    /// from, so showing it tells a player nothing more than its rows do.</summary>
    public static bool ShowsPanel(IEnumerable<CharacterSheet?> party) => party.Any(IsPaladin);

    /// <summary>Owner and Co-DM switch any hero; a Player only their own hero; a Viewer never.</summary>
    public static bool CanSwitch(CampaignRole? role, long heroOwnerId, long userId) => role switch
    {
        CampaignRole.Owner or CampaignRole.CoDm => true,
        CampaignRole.Player => heroOwnerId == userId,
        _ => false,
    };

    /// <summary>"Aura: on (10 ft)" for a paladin whose aura is on, "Aura: off" when off.</summary>
    public static string PaladinText(CharacterSheet sheet, AuraState state) =>
        state.AuraOn ? $"{AuraOnText} ({AuraRules.RangeLabel(sheet)})" : AuraOffText;

    /// <summary>A paladin has the aura switch; every other hero has the "In aura" switch. A sheet that cannot be read is no paladin.</summary>
    public static bool IsPaladin(CharacterSheet? sheet) => sheet is not null && AuraRules.HasAura(sheet);
}
