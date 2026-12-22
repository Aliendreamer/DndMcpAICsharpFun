using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.Chat.Tools;

public sealed class ToolEditions(CampaignRepository? campaigns = null)
{
    /// <summary>The edition a campaign tool works in: a campaign the caller may use in chat, else the chat's.</summary>
    public async Task<DndVersion> ForAsync(CompanionToolContext ctx, long? campaignId)
    {
        // An MCP caller's explicit edition wins over an owned campaign's; the chat never sets it, so its
        // "campaign edition wins" rule is unchanged.
        if (ctx.ExplicitEdition || campaigns is null || campaignId is not { } id) return ctx.Edition;
        return (await campaigns.GetForChatAsync(id, ctx.UserId))?.Edition ?? ctx.Edition;
    }
}
