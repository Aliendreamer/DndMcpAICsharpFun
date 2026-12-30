using System.Globalization;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Members;

using TableKind = DndMcpAICsharpFun.Features.Campaigns.Access.CampaignTable;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>What the campaign page, the hero move-in list and the Party tab read and change; the real one wraps the repositories and the member service.</summary>
public interface ICampaignDetailSource
{
    Task<IReadOnlyList<MemberView>> MembersAsync(long campaignId, long userId, CancellationToken ct);
    Task<InviteResult> InviteAsync(long campaignId, long ownerId, string email, CampaignRole role, CancellationToken ct);
    Task<bool> ChangeRoleAsync(long campaignId, long ownerId, long memberId, CampaignRole role, CancellationToken ct);
    Task<bool> RemoveAsync(long campaignId, long ownerId, long memberId, CancellationToken ct);
    Task<bool> LeaveAsync(long campaignId, long userId, CancellationToken ct);
    Task<IReadOnlyList<Hero>> PracticeHeroesAsync(long userId, DndVersion edition, CancellationToken ct);
    Task<MoveResult> MoveHeroInAsync(long heroId, long campaignId, long userId, CancellationToken ct);
    Task<HeroCopyResult> CopyHeroInAsync(long snapshotId, long campaignId, string name, long userId, CancellationToken ct);
    Task<bool> SetPublicAsync(long campaignId, long ownerId, bool isPublic, CancellationToken ct);
    Task<OwnerEditResult> SetBooksAsync(long campaignId, long ownerId, DndVersion edition, IReadOnlyList<string> bookKeys, CancellationToken ct);
    Task<OwnerEditResult> SetUsesBastionsAsync(long campaignId, long ownerId, bool uses, CancellationToken ct);
    Task<OwnerEditResult> SetUsesEncumbranceAsync(long campaignId, long ownerId, bool uses, CancellationToken ct);
    Task<bool> AdminDeleteArchivedAsync(long campaignId, long adminUserId, CancellationToken ct);
    Task<IReadOnlyList<CampaignSummary>> MovableTargetsAsync(long userId, DndVersion edition, CancellationToken ct);

    // ----- which hero a person plays (HeroPlaceRepository)

    Task<HeroPlace> PlaceAsync(long campaignId, CancellationToken ct);
    Task<HeroChangeResult> ChangeHeroAsync(long campaignId, long heroId, CancellationToken ct);
    Task<bool> CancelRequestAsync(long campaignId, CancellationToken ct);
    Task<HeroChangeResult> AnswerRequestAsync(long campaignId, long userId, long heroId, bool allow, CancellationToken ct);
    Task<IReadOnlyList<HeroRequestView>> RequestsAsync(long campaignId, CancellationToken ct);
    Task<OwnHeroRequest?> OwnRequestAsync(long campaignId, long userId, CancellationToken ct);
    Task<HeroChangeResult> ActivateHeroAsync(long campaignId, long heroId, CancellationToken ct);
}

public sealed class CampaignDetailSource(
    CampaignRepository campaigns, HeroRepository heroes, CampaignMemberService members, HeroPlaceRepository places)
    : ICampaignDetailSource
{
    public Task<HeroPlace> PlaceAsync(long campaignId, CancellationToken ct) => places.PlaceAsync(campaignId, ct);

    public Task<HeroChangeResult> ChangeHeroAsync(long campaignId, long heroId, CancellationToken ct) =>
        places.ChangeAsync(campaignId, heroId, ct);

    public Task<bool> CancelRequestAsync(long campaignId, CancellationToken ct) => places.CancelAsync(campaignId, ct);

    public Task<HeroChangeResult> AnswerRequestAsync(
        long campaignId, long userId, long heroId, bool allow, CancellationToken ct) =>
        places.AnswerAsync(campaignId, userId, heroId, allow, ct);

    public Task<IReadOnlyList<HeroRequestView>> RequestsAsync(long campaignId, CancellationToken ct) =>
        places.RequestsAsync(campaignId, ct);

    public Task<OwnHeroRequest?> OwnRequestAsync(long campaignId, long userId, CancellationToken ct) =>
        places.OwnRequestAsync(campaignId, userId, ct);

    public Task<HeroChangeResult> ActivateHeroAsync(long campaignId, long heroId, CancellationToken ct) =>
        places.ActivateAsync(campaignId, heroId, ct);

    public Task<IReadOnlyList<MemberView>> MembersAsync(long campaignId, long userId, CancellationToken ct) =>
        members.ListAsync(campaignId, userId, ct);

    public Task<InviteResult> InviteAsync(long campaignId, long ownerId, string email, CampaignRole role, CancellationToken ct) =>
        members.InviteAsync(campaignId, ownerId, email, role, ct);

    public Task<bool> ChangeRoleAsync(long campaignId, long ownerId, long memberId, CampaignRole role, CancellationToken ct) =>
        members.ChangeRoleAsync(campaignId, ownerId, memberId, role, ct);

    public Task<bool> RemoveAsync(long campaignId, long ownerId, long memberId, CancellationToken ct) =>
        members.RemoveAsync(campaignId, ownerId, memberId, ct);

    public Task<bool> LeaveAsync(long campaignId, long userId, CancellationToken ct) =>
        members.LeaveAsync(campaignId, userId, ct);

    public async Task<IReadOnlyList<Hero>> PracticeHeroesAsync(long userId, DndVersion edition, CancellationToken ct) =>
        await heroes.GetPracticeHeroesAsync(userId, edition);

    public Task<MoveResult> MoveHeroInAsync(long heroId, long campaignId, long userId, CancellationToken ct) =>
        heroes.MoveToCampaignAsync(heroId, campaignId, userId);

    public Task<HeroCopyResult> CopyHeroInAsync(long snapshotId, long campaignId, string name, long userId, CancellationToken ct) =>
        heroes.CopyToCampaignAsync(snapshotId, campaignId, name, userId);

    public Task<bool> SetPublicAsync(long campaignId, long ownerId, bool isPublic, CancellationToken ct) =>
        campaigns.SetPublicAsync(campaignId, ownerId, isPublic);

    public Task<OwnerEditResult> SetBooksAsync(long campaignId, long ownerId, DndVersion edition, IReadOnlyList<string> bookKeys, CancellationToken ct) =>
        campaigns.TrySetBooksAsync(campaignId, ownerId, edition, bookKeys);

    public Task<OwnerEditResult> SetUsesBastionsAsync(long campaignId, long ownerId, bool uses, CancellationToken ct) =>
        campaigns.TrySetUsesBastionsAsync(campaignId, ownerId, uses);

    public Task<OwnerEditResult> SetUsesEncumbranceAsync(long campaignId, long ownerId, bool uses, CancellationToken ct) =>
        campaigns.TrySetUsesEncumbranceAsync(campaignId, ownerId, uses);

    public Task<bool> AdminDeleteArchivedAsync(long campaignId, long adminUserId, CancellationToken ct) =>
        campaigns.AdminDeleteArchivedAsync(campaignId, adminUserId);

    public async Task<IReadOnlyList<CampaignSummary>> MovableTargetsAsync(long userId, DndVersion edition, CancellationToken ct) =>
        await campaigns.GetMovableTargetsAsync(userId, edition);
}

/// <summary>
/// The decisions of the campaign page (tabs per role, which write controls show, archived and public lines, note
/// visibility, members, leave), kept out of the markup so they can be unit-tested.
/// </summary>
public sealed class CampaignDetailModel(CampaignAccessInfo access, ICampaignDetailSource source, long userId, ILogger? logger = null)
{
    public const string ArchivedBanner = "Archived — its DM's account was removed.";
    public const string PublicLine = "This campaign is public.";
    public const string PublicShows = "party, history and the maps shown to players";
    public const string PublicConfirmText = $"Everyone signed in will be able to see this campaign's {PublicShows}.";
    public const string FailureNotice = "Something went wrong — try again.";

    public const string PartyTab = "Party";
    public const string SessionsTab = "Sessions";
    public const string HistoryTab = "History";
    public const string NotesTab = "Notes";
    public const string MapsTab = "Maps";
    public const string EncountersTab = "Encounters";
    public const string BastionsTab = "Bastions";
    public const string MembersTab = "Players";
    public const string SettingsTab = "Settings & books";

    private CampaignAccessInfo _access = access;

    public static readonly CampaignRole[] InviteRoles = [CampaignRole.CoDm, CampaignRole.Player, CampaignRole.Viewer];

    public IReadOnlyList<MemberView> Members { get; private set; } = [];
    private string? _notice;

    public string? Notice
    {
        get => _notice;
        private set
        {
            _notice = value;
            NoticeIsInfo = false;
        }
    }

    /// <summary>True for a success line such as "Invite sent."; the page shows it in the neutral style, not as an error.</summary>
    public bool NoticeIsInfo { get; private set; }

    /// <summary>Bumped whenever the visibility switch must be redrawn from the model (a cancelled confirm).</summary>
    public int PublicRevision { get; private set; }

    public long? RemoveConfirmId { get; private set; }
    public bool LeaveConfirming { get; private set; }
    public bool PublicConfirming { get; private set; }

    public CampaignAccessInfo Access => _access;
    public CampaignRole? Role => _access.Role;
    public bool IsArchived => _access.IsArchived;
    public bool IsPublic => _access.IsPublic;
    public DndVersion? Edition => _access.Edition;

    /// <summary>Heroes, encounters and Bastions follow D&amp;D's rules; a campaign of another game has none of them.</summary>
    private bool IsDnd => _access.Game == GameSystem.Dnd;

    private readonly LatestRead _accessReads = new();
    private readonly LatestRead _memberReads = new();

    /// <summary>Swaps in a freshly read access answer (after the visibility switch, say).</summary>
    public void Update(CampaignAccessInfo access)
    {
        _accessReads.Supersede();
        Apply(access);
    }

    /// <summary>Take this before reading access again; <see cref="TryUpdate"/> drops the answer when a newer one came first.</summary>
    public long BeginAccessRead() => _accessReads.Begin();

    /// <summary>Swaps in an access answer read after <see cref="BeginAccessRead"/>; false (nothing changed) when it is stale.</summary>
    public bool TryUpdate(CampaignAccessInfo access, long ticket)
    {
        if (!_accessReads.Accept(ticket)) return false;
        Apply(access);
        return true;
    }

    // What the role no longer allows closes: an open question or list must not outlive the right to use it.
    private void Apply(CampaignAccessInfo access)
    {
        _access = access;
        if (!CanLeave) LeaveConfirming = false;
        if (!CanManageMembers) RemoveConfirmId = null;
        if (!CanEditSettings && PublicConfirming)
        {
            PublicConfirming = false;
            PublicRevision++;
        }
        if (!_access.IsAdmin || !_access.IsArchived) AdminDeleteConfirming = false;
        if (!CanSeeMembers) Members = [];
    }

    public const string DeleteNoteConfirmText = "Delete this note for good?";
    public const string NoteGoneText = "That note was removed or changed, so it couldn't be saved.";

    public const string AddHistoryText = "+ Add entry";
    public const string ShowOlderText = "Show older";
    public const string HistoryEmptyText = "No history yet.";
    public const string DeleteHistoryConfirmText = "Delete this entry for good?";
    public const string HistoryGoneText = "That entry was removed or changed, so it couldn't be saved.";
    public const string NotesHintText = "Only you see your notes. An admin looking at your account can see them too.";

    /// <summary>
    /// The notes read again, plus the note being edited when it is no longer there (deleted in another tab): the open form
    /// stays, and saving it says the note is gone.
    /// </summary>
    public static List<Note> KeepEditedNote(IReadOnlyList<Note> fresh, Note? editing)
    {
        var list = fresh.ToList();
        if (editing is not null && list.All(n => n.Id != editing.Id)) list.Add(editing);
        return list;
    }

    /// <summary>When a note was written, and when it was last edited if that was later (to the minute).</summary>
    public static string NoteTime(DateTime written, DateTime changed)
    {
        const string format = "yyyy-MM-dd HH:mm";
        var first = written.ToString(format, CultureInfo.InvariantCulture);
        var last = changed.ToString(format, CultureInfo.InvariantCulture);
        return first == last ? first : $"{first} · edited {last}";
    }

    public bool ShowArchivedBanner => _access.IsArchived;

    /// <summary>The line members see while the campaign is public (R11); a public watcher is not a member and sees none.</summary>
    public string? PublicNotice => _access.IsPublic && _access.IsMember ? PublicLine : null;

    public bool BastionsAvailable => _access.Edition == DndVersion.Edition2024;

    public bool CanSeeMembers => _access.Role is CampaignRole.Owner or CampaignRole.CoDm || _access.IsAdmin;

    /// <summary>Invite, change roles, remove: the Owner of a live campaign. A Co-DM reads the list only.</summary>
    public bool CanManageMembers => _access.Role == CampaignRole.Owner && !_access.IsArchived;

    /// <summary>Settings, books, edition and the visibility switch.</summary>
    public bool CanEditSettings => _access.Role == CampaignRole.Owner && !_access.IsArchived;

    public bool CanAddBastion =>
        CampaignPermissions.Allows(_access.Viewer, TableKind.Bastions, CampaignAction.Create, RowOwner.Self, _access.IsArchived);

    public bool CanWriteNotes => CampaignPermissions.CanWriteNote(_access.Viewer, RowOwner.Self, _access.IsArchived);

    /// <summary>Notes are private to their writer: only an Owner, Co-DM or Player has the tab (never a Viewer, a public watcher or an admin-only reader).</summary>
    public bool CanSeeNotes => _access.Role is CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player;

    /// <summary>History is written by the Owner and Co-DMs of a live campaign; everyone who sees the campaign reads it.</summary>
    public bool CanWriteHistory => CampaignPermissions.CanWriteHistory(_access.Viewer, _access.IsArchived);

    /// <summary>A public campaign's readers see no names on the History's automatic entries.</summary>
    public bool ShowHistoryWriters => _access.IsMember;

    public bool CanReadHistory => CampaignPermissions.CanReadHistory(_access.Viewer);

    /// <summary>Any member but the Owner may leave, even from an archived campaign.</summary>
    public bool CanLeave => _access.IsMember && _access.Role != CampaignRole.Owner;

    /// <summary>The game table opens for anyone who may see the campaign; what it shows depends on the role (<see cref="CampaignTableModel"/>).</summary>
    public bool CanOpenTable => _access.CanSee;

    /// <summary>The encounters kept here: the Owner and Co-DMs, also of an archived campaign.</summary>
    public bool CanSeeEncounters => _access.Role is CampaignRole.Owner or CampaignRole.CoDm;

    public bool CanReadSessions => CampaignPermissions.CanReadSessions(_access.Viewer);

    /// <summary>The Owner and Co-DMs of a live campaign: "Start session" starts or continues a session for them.</summary>
    public bool CanWriteSessions => CampaignPermissions.CanWriteSessions(_access.Viewer, _access.IsArchived);

    public string CreateHeroHref => $"{(IsDnd ? "/heroes/new" : Cosmere.CosmereHeroText.NewHref)}?campaign={_access.CampaignId}";

    /// <summary>The campaign page with one tab open, for links from other pages.</summary>
    public static string TabHref(long campaignId, string tab, GameSystem game = GameSystem.Dnd) =>
        $"{CampaignLinks.Of(game, campaignId)}?tab={Uri.EscapeDataString(tab)}";

    public static string RoleLabel(CampaignRole role) => CampaignsPageModel.RoleChip(role);

    public string[] Tabs
    {
        get
        {
            var tabs = new List<string> { PartyTab };
            if (CanReadSessions) tabs.Add(SessionsTab);
            if (CanReadHistory) tabs.Add(HistoryTab);
            if (CanSeeNotes) tabs.Add(NotesTab);
            tabs.Add(MapsTab);
            if (CanSeeEncounters) tabs.Add(EncountersTab);
            if (BastionsAvailable) tabs.Add(BastionsTab);
            if (CanSeeMembers) tabs.Add(MembersTab);
            if (CanEditSettings) tabs.Add(SettingsTab);
            return [.. tabs];
        }
    }

    /// <summary>
    /// Reads the member list. <paramref name="quiet"/> is for a live reload: a failure is logged, keeps the old list and
    /// never replaces the page's notice. An older read never overwrites a newer one.
    /// </summary>
    public async Task LoadMembersAsync(CancellationToken ct, bool quiet = false)
    {
        if (!CanSeeMembers) return;
        var ticket = _memberReads.Begin();
        try
        {
            var members = await source.MembersAsync(_access.CampaignId, userId, ct);
            if (_memberReads.Accept(ticket) && CanSeeMembers) Members = members;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            if (quiet) logger?.LogWarning(e, "Campaign page: live member reload failed for campaign {CampaignId}", _access.CampaignId);
            else Failed(e, "list members");
        }
    }

    /// <summary>True when the person was invited or their role updated (the page then empties the email field).</summary>
    public async Task<bool> InviteAsync(string email, CampaignRole role, CancellationToken ct)
    {
        if (!CanManageMembers) return false;
        var invited = false;
        try
        {
            var result = await source.InviteAsync(_access.CampaignId, userId, email, role, ct);
            invited = result is InviteResult.Invited or InviteResult.RoleUpdated;
            Notice = CampaignMemberService.Describe(result);
            NoticeIsInfo = invited;
            if (invited) await LoadMembersAsync(ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            Failed(e, "invite");
        }
        return invited;
    }

    public async Task ChangeRoleAsync(long memberId, CampaignRole role, CancellationToken ct)
    {
        if (!CanManageMembers) return;
        try
        {
            Notice = await source.ChangeRoleAsync(_access.CampaignId, userId, memberId, role, ct) ? null : FailureNotice;
            await LoadMembersAsync(ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            Failed(e, "change role");
        }
    }

    public void AskRemove(long memberId) => RemoveConfirmId = memberId;

    public void CancelRemove() => RemoveConfirmId = null;

    public async Task RemoveAsync(long memberId, CancellationToken ct)
    {
        RemoveConfirmId = null;
        if (!CanManageMembers) return;
        try
        {
            Notice = await source.RemoveAsync(_access.CampaignId, userId, memberId, ct) ? null : FailureNotice;
            await LoadMembersAsync(ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            Failed(e, "remove member");
        }
    }

    public void AskLeave() => LeaveConfirming = CanLeave;

    public void CancelLeave() => LeaveConfirming = false;

    /// <summary>True when the member left (the page then goes back to the campaign list).</summary>
    public async Task<bool> LeaveAsync(CancellationToken ct)
    {
        LeaveConfirming = false;
        if (!CanLeave) return false;
        try
        {
            var left = await source.LeaveAsync(_access.CampaignId, userId, ct);
            Notice = left ? null : FailureNotice;
            return left;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            Failed(e, "leave");
            return false;
        }
    }

    /// <summary>Private to public asks first (R11); public to private needs no confirmation.</summary>
    public async Task SetPublicRequestAsync(bool wantPublic, CancellationToken ct)
    {
        if (!CanEditSettings) return;
        if (wantPublic && !_access.IsPublic)
        {
            PublicConfirming = true;
            return;
        }
        if (!wantPublic) await ApplyPublicAsync(false, ct);
    }

    public Task ConfirmPublicAsync(CancellationToken ct) => ApplyPublicAsync(true, ct);

    public void CancelPublic()
    {
        PublicConfirming = false;
        PublicRevision++;
    }

    /// <summary>True when the owner edit was applied; otherwise the Settings tab shows why (member heroes or Bastions in the way).</summary>
    public async Task<bool> SetBooksAsync(DndVersion edition, IReadOnlyList<string> bookKeys, CancellationToken ct)
    {
        if (!CanEditSettings) return false;
        var result = await source.SetBooksAsync(_access.CampaignId, userId, edition, bookKeys, ct);
        Notice = CampaignRepository.Describe(result);
        return result == OwnerEditResult.Ok;
    }

    /// <summary>The same for the world, era and books of a Cosmere campaign; <paramref name="save"/> gets the campaign and
    /// the user.</summary>
    public async Task<bool> SetCosmereAsync(Func<long, long, Task<OwnerEditResult>> save)
    {
        if (!CanEditSettings) return false;
        var result = await save(_access.CampaignId, userId);
        Notice = CampaignRepository.Describe(result);
        return result == OwnerEditResult.Ok;
    }

    /// <summary>True when the Bastions switch was applied; otherwise the notice says why.</summary>
    public async Task<bool> SetUsesBastionsAsync(bool uses, CancellationToken ct)
    {
        if (!CanEditSettings) return false;
        var result = await source.SetUsesBastionsAsync(_access.CampaignId, userId, uses, ct);
        Notice = CampaignRepository.Describe(result);
        return result == OwnerEditResult.Ok;
    }

    /// <summary>True when the variant Encumbrance switch was applied; otherwise the notice says why.</summary>
    public async Task<bool> SetUsesEncumbranceAsync(bool uses, CancellationToken ct)
    {
        if (!CanEditSettings) return false;
        var result = await source.SetUsesEncumbranceAsync(_access.CampaignId, userId, uses, ct);
        Notice = CampaignRepository.Describe(result);
        return result == OwnerEditResult.Ok;
    }

    public const string AdminDeleteConfirmText = "Delete this archived campaign for good? Its notes, log and party heroes go; other members' heroes and Bastions go back to them.";

    public bool AdminDeleteConfirming { get; private set; }

    /// <summary>The admin's "Delete archived campaign": only for an admin, on a campaign archived more than a year ago.</summary>
    public bool CanAdminDelete(DateTime? archivedAt, DateTimeOffset now) =>
        _access.IsAdmin && _access.IsArchived && archivedAt is { } at && at <= now.UtcDateTime.AddYears(-1);

    public void AskAdminDelete(DateTime? archivedAt, DateTimeOffset now) => AdminDeleteConfirming = CanAdminDelete(archivedAt, now);

    public void CancelAdminDelete() => AdminDeleteConfirming = false;

    /// <summary>True when the campaign was deleted (the page then goes back to the campaign list).</summary>
    public async Task<bool> AdminDeleteAsync(DateTime? archivedAt, DateTimeOffset now, CancellationToken ct)
    {
        AdminDeleteConfirming = false;
        if (!CanAdminDelete(archivedAt, now)) return false;
        try
        {
            var deleted = await source.AdminDeleteArchivedAsync(_access.CampaignId, userId, ct);
            Notice = deleted ? null : FailureNotice;
            return deleted;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            Failed(e, "delete archived campaign");
            return false;
        }
    }

    /// <summary>Runs a page action; a failure is logged and becomes the short notice instead of reaching the Blazor error UI.</summary>
    public async Task GuardAsync(string action, Func<Task> work)
    {
        Notice = null; // the last action's line does not describe this one
        try
        {
            await work();
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            Failed(e, action);
        }
    }

    /// <summary>A new action starts: the last one's line goes.</summary>
    public void ClearNotice() => Notice = null;

    /// <summary>A write the repository refused without throwing.</summary>
    public void ReportFailure() => Notice = FailureNotice;

    private async Task ApplyPublicAsync(bool isPublic, CancellationToken ct)
    {
        PublicConfirming = false;
        PublicRevision++;
        if (!CanEditSettings) return;
        try
        {
            if (await source.SetPublicAsync(_access.CampaignId, userId, isPublic, ct))
            {
                _accessReads.Supersede(); // an access read that started before this change is stale
                _access = _access with { IsPublic = isPublic };
                Notice = null;
            }
            else
            {
                Notice = FailureNotice;
            }
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            Failed(e, "set visibility");
        }
    }

    private void Failed(Exception e, string action)
    {
        logger?.LogWarning(e, "Campaign page: {Action} failed for campaign {CampaignId}", action, _access.CampaignId);
        Notice = LookOnlyText.For(e, FailureNotice);
    }
}

/// <summary>
/// The campaigns a hero may be moved or copied into. One without a free place for a hero is listed with the reason; one
/// where the user can't bring a hero at all is left out.
/// </summary>
public sealed record HeroTargets(IReadOnlyList<CampaignSummary> Campaigns, IReadOnlyDictionary<long, string> Reasons)
{
    public static readonly HeroTargets None = new([], new Dictionary<long, string>());

    public string? Reason(long campaignId) => Reasons.GetValueOrDefault(campaignId);

    public static async Task<HeroTargets> ReadAsync(
        Func<long, CancellationToken, Task<HeroPlace>> placeOf, IReadOnlyList<CampaignSummary> candidates, CancellationToken ct)
    {
        var kept = new List<CampaignSummary>();
        var reasons = new Dictionary<long, string>();
        foreach (var campaign in candidates)
        {
            var place = await placeOf(campaign.Id, ct);
            if (place == HeroPlace.None) continue;
            kept.Add(campaign);
            if (HeroPlaceTexts.PlaceReason(place) is { } reason) reasons[campaign.Id] = reason;
        }

        return new(kept, reasons);
    }
}

/// <summary>The move-in list on a practice hero's page: the user's own campaigns of the hero's edition where they may bring a hero.</summary>
public sealed class HeroMovePicker(ICampaignDetailSource source, long userId, DndVersion edition, ILogger? logger = null)
{
    public const string FailureNotice = "The hero couldn't be moved. Try again.";

    public IReadOnlyList<CampaignSummary> Targets { get; private set; } = [];
    public long SelectedId { get; set; }
    public string? Notice { get; private set; }

    private HeroTargets _places = HeroTargets.None;

    /// <summary>Why the campaign can't be picked; null when it can.</summary>
    public string? Reason(long campaignId) => _places.Reason(campaignId);

    public async Task LoadAsync(CancellationToken ct)
    {
        _places = await HeroTargets.ReadAsync(source.PlaceAsync, await source.MovableTargetsAsync(userId, edition, ct), ct);
        Targets = _places.Campaigns;
    }

    public static string Message(MoveResult result) => result switch
    {
        MoveResult.EditionMismatch => "That campaign is for a different edition.",
        MoveResult.AlreadyInCampaign => "This hero is already in a campaign.",
        MoveResult.Frozen => "That campaign is archived.",
        MoveResult.PlaceTaken => "You can't add a hero there now: you have one, or the DM has to allow the next one.",
        _ => "The hero or campaign could not be found.",
    };

    /// <summary>True when the hero moved into the selected campaign.</summary>
    public async Task<bool> MoveAsync(long heroId, CancellationToken ct)
    {
        if (SelectedId == 0) return false;
        try
        {
            var result = await source.MoveHeroInAsync(heroId, SelectedId, userId, ct);
            Notice = result == MoveResult.Moved ? null : Message(result);
            return result == MoveResult.Moved;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            logger?.LogWarning(e, "Hero page: move of hero {HeroId} into campaign {CampaignId} failed", heroId, SelectedId);
            Notice = LookOnlyText.For(e, FailureNotice);
            return false;
        }
    }
}

/// <summary>Which panels of the game table a role gets: Owner and Co-DM everything, a Player the dice and the log, a Viewer the log (R12).</summary>
public sealed class CampaignTableModel(CampaignAccessInfo initial)
{
    private readonly LatestRead _accessReads = new();
    private CampaignAccessInfo access = initial;

    /// <summary>Swaps in a freshly read access answer (a role change, an archived campaign): the panels follow at once.</summary>
    public void Update(CampaignAccessInfo fresh)
    {
        _accessReads.Supersede();
        access = fresh;
    }

    public long BeginAccessRead() => _accessReads.Begin();

    /// <summary>Swaps in an answer read after <see cref="BeginAccessRead"/>; false (nothing changed) when a newer one came first.</summary>
    public bool TryUpdate(CampaignAccessInfo fresh, long ticket)
    {
        if (!_accessReads.Accept(ticket)) return false;
        access = fresh;
        return true;
    }

    public const string FightTab = "Fight";
    public const string MapTab = "Map";
    public static readonly string[] MainTabs = [FightTab, MapTab];
    public const string DiceTab = "Dice";
    public const string HeroTab = "Hero";
    public const string LogTab = "Log";
    public const string ScenesTab = "Scenes";

    public bool ArchivedNotice => access.IsArchived;

    // Each game has its own fight.
    private bool Plays => access is { Game: GameSystem.Dnd, IsArchived: false };

    /// <summary>The fight tools write; a frozen (archived) campaign shows only the map and the log.</summary>
    public bool ShowFight => Plays && access.Role is CampaignRole.Owner or CampaignRole.CoDm;
    /// <summary>The masked fight for everyone else who can see a live campaign: players, viewers, public visitors.</summary>
    public bool ShowPlayerFight => Plays && access.CanSee && !ShowFight;
    /// <summary>A Cosmere campaign's fight; one panel for every role, which gets what the role may see.</summary>
    public bool ShowCosmereFight => access is { Game: GameSystem.Cosmere, IsArchived: false, CanSee: true };
    /// <summary>What the DMs of a Cosmere campaign count in conversations and endeavors.</summary>
    public bool ShowScenes => ShowCosmereFight && access.Role is CampaignRole.Owner or CampaignRole.CoDm;
    /// <summary>A fight panel is on the page, so the main area has its Fight and Map tabs.</summary>
    public bool HasFightArea => ShowFight || ShowPlayerFight || ShowCosmereFight;
    public bool ShowMap => access.CanSee;
    public bool CanWriteMaps => CampaignPermissions.CanWriteMaps(access.Viewer, access.IsArchived);
    /// <summary>Everyone who can see a live campaign watches the dice box (viewers too); an archived campaign has no Dice tab.</summary>
    public bool ShowDice => access is { IsArchived: false, CanSee: true };
    /// <summary>Only the Owner, Co-DMs and Players have the picker; rolling writes a log entry.</summary>
    public bool CanRoll => ShowDice && access.Role is CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player;
    public CampaignRole? Role => access.Role;
    /// <summary>The reader's rights as last read, for the panels that ask more than the role.</summary>
    public CampaignAccessInfo Access => access;
    /// <summary>Whoever rolls has heroes to spend from: their own, or every hero for who runs the campaign.</summary>
    public bool ShowHero => CanRoll;
    public bool ShowLog => access.CanSee;
    /// <summary>The Owner and Co-DMs of a live campaign end the session from the head line.</summary>
    public bool CanWriteSessions => CampaignPermissions.CanWriteSessions(access.Viewer, access.IsArchived);

    public bool CanChangeLog => CampaignPermissions.CanChangeLogEntry(access.Viewer, access.IsArchived);

    public string[] Tabs
    {
        get
        {
            var tabs = new List<string>();
            if (HasFightArea) tabs.Add(FightTab);
            if (ShowMap) tabs.Add(MapTab);
            if (ShowDice) tabs.Add(DiceTab);
            if (ShowHero) tabs.Add(HeroTab);
            if (ShowScenes) tabs.Add(ScenesTab);
            if (ShowLog) tabs.Add(LogTab);
            return [.. tabs];
        }
    }

    /// <summary>The fight where there is one, else the dice; an archived campaign opens on its log.</summary>
    public string DefaultTab => HasFightArea ? FightTab : ShowDice ? DiceTab : LogTab;
}

/// <summary>Who may act on a Bastion, from the Bastion's owner and the campaign it sits in (null: a practice Bastion). Mirrors the permission matrix.</summary>
public static class BastionPageRules
{
    /// <summary>Take turn, Spend and Give: a practice Bastion's owner; in a live campaign its owner (Owner, Co-DM or Player) or the campaign's Owner or Co-DM.</summary>
    public static bool CanTakeTurns(long bastionOwnerId, long userId, CampaignAccessInfo? campaign)
    {
        if (campaign is null) return bastionOwnerId == userId;
        var row = bastionOwnerId == userId ? RowOwner.Self
            : bastionOwnerId == campaign.OwnerUserId ? RowOwner.CampaignOwner
            : RowOwner.OtherMember;
        return campaign.CanEdit(TableKind.BastionTurns, row);
    }

    /// <summary>Edit and Delete belong to the Bastion's owner, and not while its campaign is archived.</summary>
    public static bool CanEditPlan(long bastionOwnerId, long userId, CampaignAccessInfo? campaign) =>
        bastionOwnerId == userId && campaign is not { IsArchived: true };

    /// <summary>An open "Delete Bastion?" question goes away once the Bastion can no longer be edited (its campaign was archived).</summary>
    public static bool KeepsDeleteQuestion(bool confirming, bool canEditPlan) => confirming && canEditPlan;
}

/// <summary>The one-line notices a page can be sent with a query flag, so a redirect can still say what happened.</summary>
public static class HeroNotices
{
    public const string JoinFailedKey = "joinfailed";
    public const string JoinFailedText = "Your hero was saved as a practice hero; it couldn't join the campaign.";
    public const string CampaignIgnoredText = "That campaign can't take a new hero from you, so this hero will be a practice hero.";

    public const string PlaceInFightKey = "infight";
    public const string PlaceInFightText =
        "A fight is running: your hero was saved as a practice hero. Pick it in the campaign after the fight.";

    public static string? TextFor(string? key) => key switch
    {
        JoinFailedKey => JoinFailedText,
        PlaceInFightKey => PlaceInFightText,
        _ => null,
    };
}