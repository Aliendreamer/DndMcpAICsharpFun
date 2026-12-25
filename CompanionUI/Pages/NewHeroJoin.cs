using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.CompanionUI.Pages;

/// <summary>Where a hero just created for a campaign goes: into it, to the DM as a request, or to its practice page.</summary>
public static class NewHeroJoin
{
    public static async Task<string> DestinationAsync(
        long campaignId, long heroId, Func<Task<HeroPlace>> place, Func<Task<MoveResult>> move,
        Func<Task<HeroChangeResult>> ask)
    {
        if (await place() == HeroPlace.Free)
        {
            var moved = await move();
            if (moved == MoveResult.Moved) return $"/campaigns/{campaignId}/heroes/{heroId}";
            // taken meanwhile: the DM is asked, as below
            if (moved != MoveResult.PlaceTaken) return Practice(heroId, HeroNotices.JoinFailedKey);
        }

        return await ask() switch
        {
            HeroChangeResult.Asked or HeroChangeResult.Changed =>
                CampaignDetailModel.TabHref(campaignId, CampaignDetailModel.PartyTab),
            HeroChangeResult.InFight => Practice(heroId, HeroNotices.PlaceInFightKey),
            _ => Practice(heroId, HeroNotices.JoinFailedKey),
        };
    }

    public static string Practice(long heroId, string notice) => $"/heroes/{heroId}?notice={notice}";
}