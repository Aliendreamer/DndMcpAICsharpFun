using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.BrowserTests;

/// <summary>What a path needs to exist before it starts, made through the app's own services.</summary>
public static class Seed
{
    public const string Dm = "browser-dm";
    public const string Player = "browser-player";

    /// <summary>
    /// A campaign of <see cref="Dm"/> with <see cref="Player"/> as a player. Both get their user by signing in once, as
    /// anyone does.
    /// </summary>
    public static async Task<(long CampaignId, long DmId, long PlayerId)> CampaignAsync(
        BrowserApp app, Func<string, Task<BrowserSession>> open, string name)
    {
        foreach (var user in new[] { Dm, Player })
        {
            await using var db = app.NewOwnerContext();
            if (await db.Users.AnyAsync(u => u.Username == user)) continue;
            await (await open(user)).SignInAsync("/campaigns");
        }

        long dm, player;
        await using (var db = app.NewOwnerContext())
        {
            dm = (await db.Users.SingleAsync(u => u.Username == Dm)).Id;
            player = (await db.Users.SingleAsync(u => u.Username == Player)).Id;
        }

        var campaign = await app.AsUserAsync(dm, s => s.GetRequiredService<CampaignRepository>().CreateAsync(dm, name, ""));
        var invited = await app.AsUserAsync(dm, s => s.GetRequiredService<CampaignMemberService>()
            .InviteAsync(campaign, dm, $"{Player}@example.test", CampaignRole.Player, CancellationToken.None));
        var joined = await app.AsUserAsync(player, s => s.GetRequiredService<CampaignMemberService>()
            .RespondAsync(campaign, player, accept: true, CancellationToken.None));
        if (invited != InviteResult.Invited || !joined)
            throw new InvalidOperationException($"The player did not get into the campaign: {invited}, {joined}.");
        return (campaign, dm, player);
    }
}