using DndMcpAICsharpFun.Features.Live;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>One live update for a page. <see cref="Part"/> null means "catch up": reload everything.</summary>
public sealed record LiveChange(CampaignPart? Part, long? ItemId)
{
    /// <summary>
    /// The one place a part name from the browser becomes a <see cref="CampaignPart"/>. A name this build does not
    /// know (a newer server, a mangled message) is refused here, not thrown.
    /// </summary>
    public static bool TryParse(string? part, long? itemId, out LiveChange change)
    {
        if (!string.IsNullOrEmpty(part) && Enum.IsDefined(typeof(CampaignPart), part))
        {
            change = new LiveChange(Enum.Parse<CampaignPart>(part), itemId);
            return true;
        }

        change = new LiveChange(null, null);
        return false;
    }
}
