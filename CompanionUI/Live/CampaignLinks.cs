using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>Where a game's campaigns are.</summary>
public static class CampaignLinks
{
    public static string List(GameSystem game) => game switch
    {
        GameSystem.Dnd => "/campaigns",
        GameSystem.Cosmere => "/cosmere/campaigns",
        _ => throw new ArgumentOutOfRangeException(nameof(game), game, "Unknown game."),
    };

    public static string Of(GameSystem game, long campaignId) => $"{List(game)}/{campaignId}";

    public static string Table(GameSystem game, long campaignId) => $"{Of(game, campaignId)}/table";

    /// <summary>The heading of the list and its menu entry.</summary>
    public static string Title(GameSystem game) => $"{game.Title()} Campaigns";
}