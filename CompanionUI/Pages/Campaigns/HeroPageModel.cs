using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.PopularBuilds;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>Where the hero page goes after one of the model's methods; the model itself never navigates.</summary>
public abstract record HeroPageStep
{
    public sealed record Stay : HeroPageStep;
    public sealed record GoTo(string Address, bool ForceLoad = false, bool Replace = false) : HeroPageStep;
}

/// <summary>
/// The hero shown, what is shown beside it and what the reader may do with it. Its methods run only from component
/// callbacks: the database user exists only there.
/// </summary>
public sealed class HeroPageModel(IHeroPageSource source, long userId, ILogger log)
{
    public const string SheetTab = "Sheet";
    public const string SummaryTab = "Summary";
    public const string LevelUpTab = "Level up";
    public const string HistoryTab = "History";

    private static readonly string[] FullTabs = [SheetTab, SummaryTab, LevelUpTab, HistoryTab];
    private static readonly string[] ReadOnlyTabs = [SheetTab, SummaryTab, HistoryTab];
    private static readonly string[] NoSheetTabs = [SheetTab, HistoryTab];

    private readonly LatestRead _heroReads = new();
    private long _heroId = -1;
    private long _opens;
    private long _sheetAsks; // only the latest ask for an old sheet is taken

    public bool NotFound { get; set; }
    public Hero? Hero { get; set; }
    public DndVersion Edition { get; set; } = DndVersion.Edition2014;
    public string CampaignName { get; private set; } = "";
    public IReadOnlyList<HeroSnapshotMeta> Snapshots { get; set; } = [];
    public HeroBuildStatus? BuildStatus { get; set; }
    public IReadOnlyList<BastionLink> Bastions { get; private set; } = [];
    public HeroMovePicker Picker { get; private set; } = source.MovePicker(userId, DndVersion.Edition2014);

    // False for a Viewer, in an archived campaign, or for another member's hero: the page reads only.
    public bool CanEdit { get; private set; }

    // Old sheets and the build review open only for the hero's owner and the campaign's Owner and Co-DMs.
    public bool CanSeeSheets { get; private set; }

    public bool OwnerButtons => Hero is not null && HeroPageRules.ShowOwnerOnlyButtons(Hero.UserId, userId, CanEdit);

    public string[] Tabs => Hero?.LatestSnapshot is null ? NoSheetTabs : CanEdit ? FullTabs : ReadOnlyTabs;

    public string Tab { get; set; } = SheetTab;

    // The old sheet shown instead of the current one, or null.
    public HeroSnapshot? ViewingSnapshot { get; private set; }

    public bool Shows(long heroId) => _heroId == heroId;

    public async Task ViewSnapshotAsync(long snapshotId)
    {
        var ask = ++_sheetAsks;
        var snapshot = await source.SnapshotAsync(snapshotId, userId, CancellationToken.None);
        if (ask != _sheetAsks || !CanSeeSheets) return;
        ViewingSnapshot = snapshot;
        Tab = SheetTab;
    }

    public void ClearSnapshot() => ViewingSnapshot = null;

    public void ShowCurrentSheet()
    {
        ViewingSnapshot = null;
        Tab = SheetTab;
    }

    /// <summary>Takes a hero the page was not showing: everything read for the one before it is dropped.</summary>
    public async Task<HeroPageStep> OpenAsync(long heroId, CancellationToken ct)
    {
        var open = ++_opens;
        _heroId = heroId;
        _heroReads.Supersede(); // a live read of the hero shown before this one is stale
        Hero = null;
        NotFound = false;
        Snapshots = [];
        BuildStatus = null;
        CanEdit = false;
        Picker = source.MovePicker(userId, Edition);
        _sheetAsks++;
        ShowCurrentSheet();

        // After every await a hop to another hero means this load is stale: its results are dropped.
        var read = await source.ReadAsync(heroId, userId, ct);
        if (open != _opens) return new HeroPageStep.Stay();
        if (read is null)
        {
            NotFound = true;
            return new HeroPageStep.Stay();
        }
        var hero = read.Hero;
        if (hero.CampaignId is not null && read.CampaignName is null) return new HeroPageStep.GoTo("/campaigns");

        var picker = source.MovePicker(userId, read.Edition);
        if (hero.CampaignId is null)
        {
            try
            {
                await picker.LoadAsync(ct);
            }
            catch (Exception ex)
            {
                log.LogWarning(ex, "Hero page: listing campaigns to move hero {HeroId} into failed", heroId);
            }
            if (open != _opens) return new HeroPageStep.Stay();
        }

        Hero = hero;
        Edition = read.Edition;
        Picker = picker;
        ApplySide(read);
        if (hero.CampaignId is null)
        {
            CanEdit = true;
            CanSeeSheets = hero.UserId == userId;
        }
        else
        {
            SetRights(read.Access);
        }
        return new HeroPageStep.Stay();
    }

    public Task<HeroRead?> ReadAsync(long heroId) => source.ReadAsync(heroId, userId, CancellationToken.None);

    public Task<CampaignAccessInfo?> AccessAsync(long campaignId) =>
        source.AccessAsync(campaignId, userId, CancellationToken.None);

    /// <summary>A ticket for a read of the hero; ask <see cref="Accept"/> with it once the read has answered.</summary>
    public long BeginRead() => _heroReads.Begin();

    /// <summary>False when a read that started later, or another hero, has already been taken.</summary>
    public bool Accept(long ticket) => _heroReads.Accept(ticket);

    // What is shown beside the sheet: build, links, history, campaign name. Safe while edits are open.
    public void ApplySide(HeroRead read)
    {
        BuildStatus = read.Build;
        Bastions = read.Bastions;
        Snapshots = read.Snapshots;
        if (read.CampaignName is not null) CampaignName = read.CampaignName;
    }

    /// <summary>The role or the campaign's state changed (an archived campaign hides every button).</summary>
    public void ApplyRights(CampaignAccessInfo access)
    {
        SetRights(access);
        if (!CanSeeSheets) ViewingSnapshot = null;
        if (!Tabs.Contains(Tab)) Tab = SheetTab;
    }

    // The hero left its campaign: from now on it is a practice hero of its owner, with campaigns to move into again.
    public async Task BecomePracticeAsync()
    {
        Hero = Hero! with { CampaignId = null };
        CanEdit = true;
        CampaignName = "";
        Picker = source.MovePicker(userId, Edition);
        var picker = Picker;
        await SafeLive.TryAsync(() => picker.LoadAsync(CancellationToken.None), log, "list campaigns to move the hero into");
    }

    private void SetRights(CampaignAccessInfo? access)
    {
        CanEdit = HeroPageRules.CanEditHero(access, Hero!.UserId, userId);
        CanSeeSheets = Hero.UserId == userId || access?.CanRunSessionPrep == true;
    }
}
