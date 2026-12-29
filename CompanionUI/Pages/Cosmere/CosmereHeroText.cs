using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;

/// <summary>The words and addresses the Cosmere hero pages share.</summary>
public static class CosmereHeroText
{
    public const string NewHref = "/heroes/new/cosmere";
    public const string GameQuery = "game";

    /// <summary>The Heroes page with its Cosmere part open.</summary>
    public const string ListHref = "/heroes?" + GameQuery + "=" + GameSystems.CosmereName;

    public const string CampaignIgnored = "That campaign can't take a new hero from you, so this hero will be in no campaign.";
    public const string JoinFailed = "Your hero is saved, but it couldn't join the campaign.";

    public static string Href(long heroId) => $"/heroes/cosmere/{heroId}";

    public static string Of(CosmereNumber number) => number switch
    {
        CosmereNumber.PhysicalDefense => "Physical defense",
        CosmereNumber.CognitiveDefense => "Cognitive defense",
        CosmereNumber.SpiritualDefense => "Spiritual defense",
        CosmereNumber.RecoveryDie => "Recovery die",
        _ => number.ToString(),
    };

    /// <summary>World and era as one line.</summary>
    public static string Place(CosmereWorld world, int? era) => era is null ? world.Title() : $"{world.Title()}, era {era}";
}