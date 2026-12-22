using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>
/// Everything the hero page shows about a hero. <paramref name="Access"/> and <paramref name="CampaignName"/> are null for a
/// practice hero, and for a campaign hero whose campaign the reader can't open.
/// </summary>
public sealed record HeroRead(
    Hero Hero, DndVersion Edition, CampaignAccessInfo? Access, IReadOnlyList<HeroSnapshotMeta> Snapshots,
    HeroBuildStatus? Build, IReadOnlyList<BastionLink> Bastions, string? CampaignName);

/// <summary>What the hero page reads; the real one wraps the repositories and services.</summary>
public interface IHeroPageSource
{
    /// <summary>The hero and what is shown beside it, through the ownership check. Null: not found (or not visible).</summary>
    Task<HeroRead?> ReadAsync(long heroId, long userId, CancellationToken ct);
    Task<CampaignAccessInfo?> AccessAsync(long campaignId, long userId, CancellationToken ct);
    /// <summary>An old sheet, for the hero's owner and whoever runs the campaign. Null: not visible.</summary>
    Task<HeroSnapshot?> SnapshotAsync(long snapshotId, long userId, CancellationToken ct);
    /// <summary>The spell of that name in the edition, or null when the books on file do not have it.</summary>
    Task<SpellInfo?> SpellAsync(string name, DndVersion edition, CancellationToken ct);
    HeroMovePicker MovePicker(long userId, DndVersion edition);
}

public sealed class HeroPageSource(
    HeroRepository heroes, CampaignRepository campaigns, CampaignAccess access, CampaignMemberService members,
    BastionService bastions, BuildFollowService builds, ISpellInfoService spells, ILogger<HeroPageSource> log) : IHeroPageSource
{
    public Task<SpellInfo?> SpellAsync(string name, DndVersion edition, CancellationToken ct) =>
        spells.GetAsync(name, edition, ct);

    public async Task<HeroRead?> ReadAsync(long heroId, long userId, CancellationToken ct)
    {
        var found = await heroes.GetVisibleAsync(heroId, userId);
        if (found is null) return null;
        var (hero, edition) = found.Value;

        string? campaignName = null;
        CampaignAccessInfo? rights = null;
        if (hero.CampaignId is long campaignId)
        {
            campaignName = (await campaigns.GetByIdAsync(campaignId, userId))?.Name;
            if (campaignName is not null) rights = await access.ForAsync(campaignId, userId, ct);
        }

        var snapshots = await heroes.GetVisibleSnapshotsAsync(heroId, userId);
        List<BastionLink> links = [];
        if (edition == DndVersion.Edition2024)
        {
            try
            {
                links = await bastions.ListForHeroAsync(heroId, userId);
            }
            catch (Exception ex)
            {
                // The links are a convenience; the hero page works without them.
                log.LogWarning(ex, "Hero page: reading the Bastions of hero {HeroId} failed", heroId);
            }
        }
        var build = await builds.StatusAsync(heroId, userId, ct);
        return new HeroRead(hero, edition, rights, snapshots, build, links, campaignName);
    }

    public Task<CampaignAccessInfo?> AccessAsync(long campaignId, long userId, CancellationToken ct) =>
        access.ForAsync(campaignId, userId, ct);

    public Task<HeroSnapshot?> SnapshotAsync(long snapshotId, long userId, CancellationToken ct) =>
        heroes.GetSnapshotForUserAsync(snapshotId, userId);

    public HeroMovePicker MovePicker(long userId, DndVersion edition) =>
        new(new CampaignDetailSource(campaigns, heroes, members), userId, edition, log);
}
