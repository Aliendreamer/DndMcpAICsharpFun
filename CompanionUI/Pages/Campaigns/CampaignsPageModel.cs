using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Members;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>What the Campaigns page reads and answers; the real one wraps the repository and the member service.</summary>
public interface ICampaignsPageSource
{
    Task<IReadOnlyList<MyCampaign>> MineAsync(long userId, CancellationToken ct);
    Task<IReadOnlyList<PendingInvite>> PendingAsync(long userId, CancellationToken ct);
    Task<IReadOnlyList<PublicCampaign>> PublicAsync(long userId, int skip, int take, CancellationToken ct);
    Task<bool> RespondAsync(long campaignId, long userId, bool accept, CancellationToken ct);
    Task<bool> DeleteAsync(long campaignId, long userId, CancellationToken ct);
}

/// <summary>The campaigns and invites of one game: every game has its own page.</summary>
public sealed class CampaignsPageSource(CampaignRepository campaigns, CampaignMemberService members, GameSystem game)
    : ICampaignsPageSource
{
    public async Task<IReadOnlyList<MyCampaign>> MineAsync(long userId, CancellationToken ct) =>
        await campaigns.GetMineWithRoleAsync(userId, game);

    public async Task<IReadOnlyList<PendingInvite>> PendingAsync(long userId, CancellationToken ct) =>
        [.. (await members.PendingAsync(userId, ct)).Where(i => i.Game == game)];

    public async Task<IReadOnlyList<PublicCampaign>> PublicAsync(long userId, int skip, int take, CancellationToken ct) =>
        await campaigns.GetPublicAsync(userId, game, skip, take);

    public Task<bool> DeleteAsync(long campaignId, long userId, CancellationToken ct) =>
        campaigns.DeleteAsync(campaignId, userId);

    public Task<bool> RespondAsync(long campaignId, long userId, bool accept, CancellationToken ct) =>
        members.RespondAsync(campaignId, userId, accept, ct);
}

/// <summary>The decisions of the Campaigns page (tabs, invite cards, role chips, paging), kept out of the markup so they can be unit-tested.</summary>
public sealed class CampaignsPageModel(ICampaignsPageSource source, long userId, ILogger? logger = null)
{
    public const string FailureNotice = "Something went wrong — try again.";
    public const string DeleteRefusedNotice = "That campaign can't be deleted.";
    public const string InviteGoneNotice = "That invite is no longer available.";

    /// <summary>The user's own campaigns, then the public ones of other people; a chip says which are public.</summary>
    public const string ListTab = "Campaigns";
    public const string InvitesTab = "Invites";
    public const int PageSize = 15;
    public const string PublicWarning = $"This campaign is public: everyone signed in can see its {CampaignDetailModel.PublicShows}.";

    public static readonly string[] Tabs = [ListTab, InvitesTab];

    public string ActiveTab { get; private set; } = ListTab;
    public IReadOnlyList<MyCampaign> Mine { get; private set; } = [];
    public IReadOnlyList<PendingInvite> Invites { get; private set; } = [];
    public IReadOnlyList<PublicCampaign> Public { get; private set; } = [];
    /// <summary>The campaign whose Delete button was pressed and now waits for Confirm; cleared on a tab change.</summary>
    public long? DeleteConfirmId { get; private set; }
    public int PublicPage { get; private set; }
    public bool HasNextPublicPage { get; private set; }
    public bool HasPreviousPublicPage => PublicPage > 0;
    public string? Notice { get; private set; }
    /// <summary>False until every list has been read once: an empty list means nothing before that.</summary>
    public bool Loaded { get; private set; }
    private bool _paging;
    private readonly UiAction _answer = new();
    /// <summary>An invite is being answered or a campaign deleted.</summary>
    public bool Busy => _answer.Busy;

    /// <summary>Tab name to the number shown in its badge (only the Invites tab has one, and only when there is something to answer).</summary>
    public IReadOnlyDictionary<string, int> Counts =>
        Invites.Count > 0 ? new Dictionary<string, int> { [InvitesTab] = Invites.Count } : new Dictionary<string, int>();

    public const string ClosedNotice = "You can no longer see that campaign.";
    public const string DeletedNotice = "That campaign was deleted.";

    /// <summary>Shows the sentence for a <c>?notice=</c> address value; any other value shows nothing.</summary>
    public void ApplyNotice(string? key)
    {
        Notice = key switch
        {
            "closed" => ClosedNotice,
            "deleted" => DeletedNotice,
            _ => null,
        };
    }

    public async Task LoadAsync(CancellationToken ct)
    {
        Mine = await source.MineAsync(userId, ct);
        Invites = await source.PendingAsync(userId, ct);
        await LoadPublicAsync(ct);
        Loaded = true;
    }

    public void SetTab(string tab)
    {
        if (!Tabs.Contains(tab)) return;
        ActiveTab = tab;
        DeleteConfirmId = null;
    }

    public void AskDelete(long campaignId) => DeleteConfirmId = campaignId;

    public void CancelDelete() => DeleteConfirmId = null;

    public Task DeleteAsync(long campaignId, CancellationToken ct) => AnswerAsync(campaignId, "delete", async () =>
    {
        DeleteConfirmId = null;
        var deleted = await source.DeleteAsync(campaignId, userId, ct);
        Notice = deleted ? null : DeleteRefusedNotice;
        if (deleted) await LoadAsync(ct);
    });

    public static string RoleChip(CampaignRole role) => role switch
    {
        CampaignRole.Owner => "Owner",
        CampaignRole.CoDm => "Co-DM",
        CampaignRole.Player => "Player",
        CampaignRole.Viewer => "Viewer",
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };

    public static string VisibilityChip(bool isPublic) => isPublic ? "Public" : "Private";

    public static string InviteText(PendingInvite invite) =>
        $"{invite.OwnerUsername} invites you to {invite.CampaignName} as {RoleChip(invite.Role)}";

    /// <summary>The line shown on an invite to a public campaign; null for a private one.</summary>
    public static string? InviteWarning(PendingInvite invite) => invite.IsPublic ? PublicWarning : null;

    public Task AcceptAsync(long campaignId, CancellationToken ct) => RespondAsync(campaignId, true, ct);

    public Task DeclineAsync(long campaignId, CancellationToken ct) => RespondAsync(campaignId, false, ct);

    public Task NextPublicPageAsync(CancellationToken ct) => HasNextPublicPage ? TurnAsync(1, ct) : Task.CompletedTask;

    public Task PreviousPublicPageAsync(CancellationToken ct) => HasPreviousPublicPage ? TurnAsync(-1, ct) : Task.CompletedTask;

    // A click while a page is still being read is dropped: two Nexts would pass the last page.
    private async Task TurnAsync(int step, CancellationToken ct)
    {
        if (_paging) return;
        _paging = true;
        try
        {
            PublicPage += step;
            await LoadPublicAsync(ct);
        }
        finally
        {
            _paging = false;
        }
    }

    private Task RespondAsync(long campaignId, bool accept, CancellationToken ct) =>
        AnswerAsync(campaignId, accept ? "accept" : "decline", async () =>
        {
            var answered = await source.RespondAsync(campaignId, userId, accept, ct);
            Notice = answered ? null : InviteGoneNotice;
            Invites = await source.PendingAsync(userId, ct);
            if (answered && accept)
            {
                Mine = await source.MineAsync(userId, ct);
                await LoadPublicAsync(ct);
            }
        });

    // Accept, Decline and Delete share one lock: a press while one runs does nothing. The work sets the notice itself;
    // the action only supplies the line of a failure.
    private async Task AnswerAsync(long campaignId, string action, Func<Task> work)
    {
        if (_answer.Busy) return;
        var done = await _answer.RunAsync(async () =>
        {
            await work();
            return null;
        }, new UiActionOptions(FailureNotice,
            e => logger?.LogWarning(e, "Campaigns page: {Action} failed for campaign {CampaignId}", action, campaignId)));
        if (!done) Notice = _answer.Message;
    }

    /// <summary>One page from the database; one extra row is asked for to know whether a next page exists.</summary>
    private async Task LoadPublicAsync(CancellationToken ct)
    {
        var rows = await source.PublicAsync(userId, PublicPage * PageSize, PageSize + 1, ct);
        HasNextPublicPage = rows.Count > PageSize;
        Public = rows.Take(PageSize).ToList();
    }
}