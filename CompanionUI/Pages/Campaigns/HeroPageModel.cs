using System.Globalization;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.PopularBuilds;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>Where the hero page goes after one of the model's methods; the model itself never navigates.</summary>
public abstract record HeroPageStep
{
    public sealed record Stay : HeroPageStep;
    public sealed record GoTo(string Address, bool ForceLoad = false, bool Replace = false) : HeroPageStep;

    /// <summary>This address without ?edit, or the practice page once the hero has left its campaign; replaces.</summary>
    public sealed record OwnPage : HeroPageStep;
}

/// <summary>What the model asks of the two panels that keep their own state: the level-up wizard and the spell loadouts.</summary>
public interface IHeroPagePanels
{
    /// <summary>A level plan holds something a reload must not replace.</summary>
    bool PlanOpen { get; }

    /// <summary>The wizard is planning, loading or saving.</summary>
    bool PlanSaving { get; }

    Task RestartPlanAsync(CharacterSheet sheet);
    Task ReloadLoadoutsAsync();
}

/// <summary>
/// The hero shown, what is shown beside it and what the reader may do with it. Its methods run only from component
/// callbacks: the database user exists only there.
/// </summary>
public sealed partial class HeroPageModel(IHeroPageSource source, IHeroPagePanels panels, long userId, ILogger log)
    : HeroNowModel(source, userId, log)
{
    // Fields of its own: the base class keeps the constructor's values to itself.
    private readonly IHeroPageSource source = source;
    private readonly long userId = userId;
    private readonly ILogger log = log;

    protected override Hero? Shown => Hero;

    public const string SheetTab = "Sheet";
    public const string SummaryTab = "Summary";
    public const string LevelUpTab = "Level up";
    public const string VersionsTab = "Versions";
    public const string SimulateTab = "Simulate";

    private static readonly string[] NoSheetTabs = [SheetTab, VersionsTab];

    private readonly LatestRead _heroReads = new();
    // Leaving: the page is on its way elsewhere (deleted, moved, closed) and later messages change nothing. Disposed: the
    // page was left, so a read that ends late never navigates.
    private readonly PageLifetime _life = new();
    private object? _opening; // the editor being loaded; leaving it or opening it again makes the earlier one stale
    private long _sheetAsks; // only the latest ask for an old sheet is taken
    private long _spellAsks; // and for a spell's text
    private long _reviewAsks;
    // The buttons that save. Another hero gets its own, so what runs for the hero before locks and says nothing here.
    private UiAction _save = new();
    private UiAction _delete = new();
    private UiAction _move = new();
    private UiAction _copy = new();
    private UiAction _unlink = new();
    private UiAction _repair = new();
    private UiAction _rest = new();

    public HeroEditor Editor { get; } = new(source, log);

    public bool NotFound { get; private set; }
    public Hero? Hero { get; private set; }
    public DndVersion Edition { get; private set; } = DndVersion.Edition2014;
    public string CampaignName { get; private set; } = "";
    public IReadOnlyList<HeroSnapshotMeta> Snapshots { get; private set; } = [];
    public HeroBuildStatus? BuildStatus { get; private set; }
    public IReadOnlyList<BastionLink> Bastions { get; private set; } = [];
    public HeroMovePicker Picker { get; private set; } = source.MovePicker(userId, DndVersion.Edition2014);

    // False for a Viewer, in an archived campaign, or for another member's hero: the page reads only.
    public bool CanEdit { get; private set; }

    // Old sheets and the build review open only for the hero's owner and the campaign's Owner and Co-DMs.
    public bool CanSeeSheets { get; private set; }

    public bool OwnerButtons => Hero is not null && HeroPageRules.ShowOwnerOnlyButtons(Hero.UserId, userId, CanEdit);

    // ----- the state, as the rests need it ---------------------------------------------------------------------------

    // Read along with the state, so the food box changes the list without waiting.
    protected override async Task<HeroRestRead?> ReadUnfedAsync(long heroId, HeroNowRead? read, CancellationToken ct) =>
        read is { Rest.Edition: DndVersion.Edition2014, Now.Exhaustion: > 0 }
            ? await source.RestAsync(heroId, new LongRestOptions(AteAndDrank: false), ct)
            : null;

    protected override void NowTaken(bool fightOver, HeroRestRead? unfed)
    {
        var read = Now;
        if (fightOver) _rest.Clear();
        _unfed = unfed;
        if (read is not null) ChoicesBelongTo(read.Rest?.Open?.StartedAt);
        // A fight ends what was about a rest: the form and its choices are not current afterwards.
        if (read?.InFight == true)
        {
            RestForm = null;
            RestDone = null;
        }
        // An open rest (started here, or called by the DM) stands in for the start form and the last rest's line.
        if (read?.Rest?.Open is not null)
        {
            if (RestForm == RestKind.Short) RestForm = null;
            RestDone = null;
        }
    }

    // ----- rests ----------------------------------------------------------------------------------------------------

    private Dictionary<int, int>? _diceChoice; // null: the largest first, as the rules give them
    private HeroRestRead? _unfed; // the rest without food and drink, read with the state while that can matter

    public UiAction RestAction => _rest;

    // Who may change the state may rest the hero; a fight hides it.
    public bool CanRest => CanChangeNow && Now is { InFight: false, Rest: not null };

    /// <summary>The form the reader opened; an open short rest shows without one.</summary>
    public RestKind? RestForm { get; private set; }

    public bool AteAndDrank { get; private set; } = true;

    /// <summary>The line about the rest just taken.</summary>
    public string? RestDone { get; private set; }

    /// <summary>The rest the long form shows, with the food box as it is; its stamp goes with the rest.</summary>
    public HeroRestRead? LongRead => AteAndDrank ? Now?.Rest : _unfed ?? Now?.Rest;

    public bool AsksAboutFood => Now is { Rest.Edition: DndVersion.Edition2014, Now.Exhaustion: > 0 };

    /// <summary>Spent dice of several sizes, and fewer come back than are spent.</summary>
    public bool ChoosesDice =>
        LongRead is { } rest && SpentDice.Count() > 1 && SpentDice.Sum(d => d.Total - d.Left) > rest.HitDiceBack;

    /// <summary>Per spent size, how many come back; never more than are spent.</summary>
    public IReadOnlyDictionary<int, int> DiceChoice => SpentDice.ToDictionary(
        d => d.Size,
        d => Math.Min(
            d.Total - d.Left, (_diceChoice ?? LongRead?.LongPreview.HitDice)?.GetValueOrDefault(d.Size) ?? 0));

    public bool CanTakeLongRest =>
        CanRest && LongRead is { LongRefusal: RestRefusal.None } rest
        && (!ChoosesDice || DiceChoice.Values.Sum() == rest.HitDiceBack);

    public int HitDieModifier => Hero?.LatestSnapshot is { } latest ? RestRules.HitDieModifier(latest.Sheet) : 0;

    private IEnumerable<HitDiceLeft> SpentDice => Now?.Now.HitDice.Where(d => d.Left < d.Total) ?? [];

    public void OpenShortForm() => OpenForm(RestKind.Short);

    public void OpenLongForm() => OpenForm(RestKind.Long);

    private void OpenForm(RestKind kind)
    {
        _rest.Clear();
        RestDone = null;
        AteAndDrank = true;
        _diceChoice = null;
        RestForm = kind;
    }

    public void CloseRestForm()
    {
        _rest.Clear();
        RestForm = null;
    }

    public void SetAteAndDrank(bool value) => AteAndDrank = value;

    public void ChooseDice(int size, int by)
    {
        var choice = DiceChoice.ToDictionary();
        if (SpentDice.FirstOrDefault(d => d.Size == size) is not { } die) return;
        choice[size] = Math.Clamp(choice[size] + by, 0, die.Total - die.Left);
        _diceChoice = choice;
    }

    public Task StartShortRestAsync() => RunRestAsync(id => source.StartShortRestAsync(id, CancellationToken.None));

    public Task RollHitDieAsync(int size) => RunRestAsync(id => source.RollHitDieAsync(id, size, CancellationToken.None));

    public Task FinishShortRestAsync()
    {
        var options = ShortOptions();
        return RunRestAsync(id => source.FinishShortRestAsync(id, options, CancellationToken.None), RestKind.Short);
    }

    public Task CancelShortRestAsync() => RunRestAsync(id => source.CancelShortRestAsync(id, CancellationToken.None));

    public Task TakeLongRestAsync()
    {
        if (!CanTakeLongRest) return Task.CompletedTask;
        // The dice shown are sent: a class lookup that fails at the press then refuses the rest, not the dice alone.
        var options = new LongRestOptions(
            !AsksAboutFood || AteAndDrank, ChoosesDice ? DiceChoice : LongRead!.LongPreview.HitDice);
        var stamp = LongRead!.StateStamp;
        return RunRestAsync(id => source.LongRestAsync(id, options, stamp, CancellationToken.None), RestKind.Long);
    }

    // As with the state's buttons, it is read again whatever the answer. A call that finishes a rest names its kind.
    private async Task RunRestAsync(Func<long, Task<RestResult>> call, RestKind? finishes = null)
    {
        if (_rest.Busy) return;
        var heroId = _heroId;
        var open = _opens;
        RestDone = null;
        var options = new UiActionOptions(
            RestTexts.FailedText, ex => log.LogWarning(ex, "Resting hero {HeroId} failed", heroId))
        {
            After = () => open == _opens ? ReadNowAsync() : Task.CompletedTask,
        };
        await _rest.RunAsync(async () =>
        {
            var result = await call(heroId);
            if (open == _opens && result.Refusal == RestRefusal.None && finishes is { } kind)
            {
                RestForm = null;
                RestDone = result.Gains is { } gains ? RestTexts.Done(kind, gains) : null;
            }
            return RestTexts.Refusal(result.Refusal);
        }, options);
    }

    public string[] Tabs => Hero?.LatestSnapshot is null
        ? NoSheetTabs
        // A plan that was open when a fight began stays with its picks; saving it says why it waits.
        : [SheetTab, SummaryTab, .. CanEdit && !SheetUnreadable && (!InFight || Tab == LevelUpTab) ? [LevelUpTab] : Array.Empty<string>(),
            .. CanSimulate ? [SimulateTab] : Array.Empty<string>(), VersionsTab];

    /// <summary>Only the hero's own player tries rolls out, also with a dead or former hero; never from a sheet that
    /// can't be read.</summary>
    public bool CanSimulate => Hero?.LatestSnapshot is not null && Hero.UserId == userId && !SheetUnreadable;

    /// <summary>The newest saved sheet can't be read: the page says so, and nothing may be edited or levelled from it.</summary>
    public bool SheetUnreadable => Hero?.LatestSnapshot?.Sheet.Unreadable == true;

    public string Tab { get; private set; } = SheetTab;

    // The old sheet shown instead of the current one, or null.
    public HeroSnapshot? ViewingSnapshot { get; private set; }

    // The spell whose book entry the popup shows, or null when it is closed.
    public string? SpellOpen { get; private set; }
    public SpellInfo? SpellInfo { get; private set; }
    public bool SpellLoading { get; private set; }

    public bool Editing { get; private set; }

    // The newest snapshot the edits started from; a newer one in the database is someone else's save.
    public long? EditBase { get; private set; }

    // This page's own save is running: its echo is not a change by someone else.
    public bool Saving => _save.Busy;

    /// <summary>Why the last save did not happen; empty otherwise.</summary>
    public string SaveError => _save.Message ?? "";

    /// <summary>The languages the books of the hero's edition list.</summary>
    public IReadOnlyList<string> LanguageNames => source.Languages.Names(Edition);

    // The hero went back to practice while edits (or a level plan) were open: the page stays and says so.
    public bool LeftCampaign { get; private set; }

    public EditNoticeState Changes { get; } = new();

    public bool NoticeVisible => Changes.Visible && (Editing || Tab == LevelUpTab);

    public bool LoadingNew { get; private set; }
    public string? LiveError { get; private set; }

    public bool DeleteAsked { get; private set; }
    public string? DeleteError => _delete.Message;

    public bool BuildLinkOpen { get; private set; }
    public string? BuildLinkError => _unlink.Message;

    // Delete, move, copy and unlink wait for each other.
    public bool OwnerActionRunning => _delete.Busy || _move.Busy || _copy.Busy || _unlink.Busy || _repair.Busy;

    /// <summary>A rare action is offered, so a small screen shows "More" for them.</summary>
    public bool HasMoreActions => !Editing && (OwnerButtons || CanCopy || CanMark);

    /// <summary>The open "Copy to campaign" form, or null.</summary>
    public HeroCopyForm? CopyForm { get; private set; }

    public string? CopyError => _copy.Message;

    // Reading the own hero is enough: a Viewer or the owner of a hero in an archived campaign may copy it elsewhere.
    public bool CanCopy => Hero is not null && Hero.UserId == userId && Snapshots.Count > 0;

    public BuildCritique? Critique { get; private set; }
    public string? CritiqueError { get; private set; }
    public bool Reviewing { get; private set; }

    public bool MayNavigate => _life.MayNavigate;

    public string PracticeHref => $"/heroes/{_heroId}";

    private bool PlanningLevel => !Editing && Tab == LevelUpTab && panels.PlanOpen;

    private bool EditorOpen => Editing || PlanningLevel;

    /// <summary>The page was left.</summary>
    public void Close() => _life.MarkDisposed();

    public bool Shows(long heroId) => _heroId == heroId;

    /// <summary>Opens or leaves the editor as the address asks (?edit=true), for who may edit.</summary>
    public async Task SyncEditorAsync(bool wanted)
    {
        if (Hero is null || NotFound) return;
        if (wanted && MayOpenEditor && !Editing) await OpenEditorAsync();
        else if (!wanted && (Editing || _opening is not null)) LeaveEditor();
    }

    public Task ToggleAttuneAsync(string item) => Editor.ToggleAttuneAsync(item, Edition);

    // ----- carried weight --------------------------------------------------------------------------------------------

    /// <summary>What the hero carries with <paramref name="sheet"/>'s equipment; null while the state is unread, without
    /// a Strength or for a sheet that can't be read. The coins and the campaign's variant are those of now, so an old
    /// sheet (<paramref name="current"/> false) counts its items only.</summary>
    public CarriedLoad? LoadFor(CharacterSheet sheet, bool current = true)
    {
        if (sheet.Unreadable || Now is not { Weights: { } weights } read) return null;
        var variant = current && Hero?.CampaignId is not null && _rights?.UsesEncumbrance == true;
        return CarryingRules.For(sheet, current ? read.Now.Coins : new Coins(), weights, Edition, variant);
    }

    /// <summary>The load whose total the page may show: it counts the coins, so only who sees those gets it. The speed
    /// and its reason stay visible to everyone (<see cref="LoadFor"/>).</summary>
    public CarriedLoad? CarriedShown(CharacterSheet sheet, bool current = true) =>
        CanSeeCoins ? LoadFor(sheet, current) : null;

    /// <summary>What the books give for one piece; null when they don't say.</summary>
    public decimal? BookWeight(string name) => Now?.Weights?.Of(name, Edition);

    public void AddClass() => Editor.AddClass(Edition);

    public async Task<HeroPageStep> SaveAsync()
    {
        HeroPageStep step = new HeroPageStep.Stay();
        if (Correcting) return step; // saved through SaveCorrectionAsync
        var open = _opens;
        var heroId = _heroId;
        var edition = Edition;
        var editedFrom = EditBase ?? 0;
        var options = new UiActionOptions(
            SafeLive.SaveFailedText, ex => log.LogWarning(ex, "Saving hero {HeroId} failed", heroId));
        await _save.RunAsync(async () =>
        {
            var saved = Hero?.LatestSnapshot?.Sheet;
            // Languages are the book's: one added in this edit must be on the edition's list.
            if (LanguageEdits.FirstRefused(source.Languages, edition, saved?.Languages, Editor.Sheet.Languages) is { } notBook)
                return $"{notBook} is not a book language; pick languages from the list.";
            var sessionNumber = Editor.SessionNumber;
            var sessionLabel = Editor.SessionLabel.Trim();
            try
            {
                var sheet = await Editor.FinishAsync(saved, edition);
                await source.SaveSheetAsync(userId, heroId, sessionNumber, sessionLabel, sheet, editedFrom);
            }
            catch (Exception ex) when (ex is ClassNotOnFileException or HeroInFightException or HeroItemsChangedException
                                           or HeroCorrectedException)
            {
                return ex.Message;
            }

            step = await AfterSaveAsync(open, heroId);
            return null;
        }, options);
        return step;
    }

    // Saved. After every await a hop to another hero means nothing here is about the page any more.
    private async Task<HeroPageStep> AfterSaveAsync(long open, long heroId)
    {
        var stay = new HeroPageStep.Stay();
        if (open != _opens) return stay;
        var ticket = BeginRead();
        var hero = await source.HeroAsync(heroId, userId);
        if (open != _opens) return stay;
        if (hero is not null && Accept(ticket)) Hero = hero;
        var snapshots = await source.SnapshotsAsync(heroId, userId);
        if (open != _opens) return stay;
        Snapshots = snapshots;
        // Where to go depends on whether the hero left its campaign; leaving the editor clears that, so ask first.
        HeroPageStep step = LeftCampaign
            ? new HeroPageStep.GoTo(PracticeHref, Replace: true)
            : new HeroPageStep.OwnPage();
        LeaveEditor();
        // The edits are now this version: the echo of this very save finds nothing newer.
        EditBase = Hero?.LatestSnapshot?.Id;
        Editor.SessionLabel = "";
        DropReview(); // the saved sheet is new, so an earlier critique no longer describes it
        await ReadNowAsync(); // and it may hold new limits
        return step;
    }

    public UiAction RepairAction => _repair;

    public bool CanRepair => CanEdit && SheetUnreadable && !InFight;

    /// <summary>The line about the repair just made.</summary>
    public string? RepairDone { get; private set; }

    public async Task RepairAsync()
    {
        if (!CanRepair || OwnerActionRunning) return;
        var open = _opens;
        var heroId = _heroId;
        RepairDone = null;
        var options = new UiActionOptions(
            "The hero couldn't be repaired. Try again.", ex => log.LogWarning(ex, "Repairing hero {HeroId} failed", heroId));
        await _repair.RunAsync(async () =>
        {
            try
            {
                var repair = await source.RepairSheetAsync(userId, heroId);
                if (open != _opens) return null;
                await TakeNewestAsync();
                if (open == _opens) RepairDone = HeroPageRules.RepairText(repair);
                return null;
            }
            catch (HeroInFightException ex)
            {
                return ex.Message;
            }
        }, options);
    }

    /// <summary>Deleting it leaves its player needing the DM's yes for the next one.</summary>
    public bool DeleteNeedsYes =>
        OwnerButtons && Hero is { CampaignId: not null, Standing: HeroStanding.Active }
        && _rights?.Role == CampaignRole.Player;

    protected override async Task AfterMarkAsync()
    {
        await SafeLive.TryAsync(() => ReloadSameHeroAsync(), log, "read the hero again after marking it");
        await ReadNowAsync();
    }

    public void StartDelete()
    {
        _delete.Clear();
        DeleteAsked = true;
    }

    public void CancelDelete()
    {
        _delete.Clear();
        DeleteAsked = false;
    }

    public const string DeadInFightText = "A dead hero can't be deleted during a fight.";
    public const string HeroInFightText = "This hero is in a fight. It can be deleted when the fight is over.";

    public async Task<HeroPageStep> DeleteAsync()
    {
        HeroPageStep step = new HeroPageStep.Stay();
        if (OwnerActionRunning || Hero is null) return step;
        var open = _opens;
        var heroId = _heroId;
        var campaignId = Hero.CampaignId;
        var options = new UiActionOptions(
            "The hero couldn't be deleted. Try again.", ex => log.LogWarning(ex, "Deleting hero {HeroId} failed", heroId));
        await _delete.RunAsync(async () =>
        {
            var result = await source.DeleteAsync(heroId, userId);
            if (open != _opens) return null;
            if (result == HeroDeleteResult.DeadInFight) return DeadInFightText;
            if (result == HeroDeleteResult.InFight) return HeroInFightText;
            _life.BeginLeaving();
            step = new HeroPageStep.GoTo(campaignId is long id ? $"/campaigns/{id}" : "/heroes");
            return null;
        }, options);
        return step;
    }

    public async Task<HeroPageStep> MoveAsync()
    {
        HeroPageStep step = new HeroPageStep.Stay();
        var picker = Picker;
        if (OwnerActionRunning || picker.SelectedId == 0) return step;
        var open = _opens;
        var heroId = _heroId;
        var target = picker.SelectedId;
        var options = new UiActionOptions(
            HeroMovePicker.FailureNotice,
            ex => log.LogWarning(ex, "Hero page: moving hero {HeroId} failed", heroId));
        await _move.RunAsync(async () =>
        {
            // The picker says itself why it did not move; its notice is what the page shows.
            if (!await picker.MoveAsync(heroId, CancellationToken.None)) return picker.Notice ?? HeroMovePicker.FailureNotice;
            if (open != _opens) return null;
            _life.BeginLeaving();
            step = new HeroPageStep.GoTo($"/campaigns/{target}/heroes/{heroId}", ForceLoad: true);
            return null;
        }, options);
        return step;
    }

    /// <summary>Opens the form with the newest version and the hero's name, and reads the campaigns to choose from.</summary>
    public async Task StartCopyAsync()
    {
        if (!CanCopy || OwnerActionRunning || CopyForm is not null) return;
        _copy.Clear();
        var form = source.CopyForm(userId);
        form.Name = Hero!.Name;
        form.SnapshotId = Snapshots.MaxBy(s => (s.CreatedAt, s.Id))!.Id;
        CopyForm = form;
        var copy = _copy;
        var heroId = _heroId;
        // A failure shows in the form; the campaigns stay unread and Copy stays locked.
        await copy.RunAsync(async () =>
        {
            await form.LoadAsync(Edition, Hero.CampaignId, CancellationToken.None);
            return null;
        }, new UiActionOptions(
            HeroCopyForm.ListFailedText,
            ex => log.LogWarning(ex, "Hero page: listing campaigns to copy hero {HeroId} into failed", heroId)));
    }

    public void CancelCopy()
    {
        if (_copy.Busy) return;
        _copy.Clear();
        CopyForm = null;
    }

    public async Task<HeroPageStep> CopyAsync()
    {
        HeroPageStep step = new HeroPageStep.Stay();
        if (OwnerActionRunning || CopyForm is not { Ready: true } form) return step;
        var open = _opens;
        var heroId = _heroId;
        var target = form.CampaignId;
        var options = new UiActionOptions(
            HeroCopyForm.FailureNotice, ex => log.LogWarning(ex, "Hero page: copying hero {HeroId} failed", heroId));
        await _copy.RunAsync(async () =>
        {
            var result = await form.CopyAsync(CancellationToken.None);
            if (result.HeroId is not { } copyId) return HeroCopyForm.Message(result.Refusal);
            if (open != _opens) return null;
            _life.BeginLeaving();
            step = new HeroPageStep.GoTo($"/campaigns/{target}/heroes/{copyId}", ForceLoad: true);
            return null;
        }, options);
        return step;
    }

    public void OpenBuildLink() => BuildLinkOpen = true;

    public void CloseBuildLink() => BuildLinkOpen = false;

    /// <summary>The build link form of <paramref name="heroId"/> linked a build.</summary>
    public async Task BuildLinkedAsync(long heroId)
    {
        if (!Shows(heroId)) return;
        BuildLinkOpen = false;
        await ReloadBuildStatusAsync();
    }

    public async Task UnlinkBuildAsync()
    {
        if (OwnerActionRunning) return;
        var open = _opens;
        var heroId = _heroId;
        var options = new UiActionOptions(
            "The build link couldn't be changed. Try again.",
            ex => log.LogError(ex, "Unlinking the build of hero {HeroId} failed", heroId));
        await _unlink.RunAsync(async () =>
        {
            await source.UnlinkBuildAsync(heroId, userId);
            if (open == _opens) await ReloadBuildStatusAsync();
            return null;
        }, options);
    }

    /// <summary>The wizard saved a level of <paramref name="heroId"/>: the hero and its history are read again (through the
    /// ownership check) and the stale critique is dropped.</summary>
    public async Task LevelTakenAsync(long heroId)
    {
        if (!Shows(heroId)) return;
        var open = _opens;
        var ticket = BeginRead();
        var hero = await source.HeroAsync(heroId, userId);
        var snapshots = await source.SnapshotsAsync(heroId, userId);
        var build = await source.BuildStatusAsync(heroId, userId);
        if (open != _opens || hero is null || !Accept(ticket)) return;
        Hero = hero;
        Snapshots = snapshots;
        BuildStatus = build;
        DropReview();
        Changes.Clear();
        await ReadNowAsync();
    }

    public async Task ReviewBuildAsync()
    {
        if (Reviewing || Hero?.LatestSnapshot is not { } latest) return;
        var ask = ++_reviewAsks;
        var heroId = _heroId;
        Reviewing = true;
        BuildCritique? critique = null;
        var failed = false;
        try
        {
            critique = await source.CritiqueAsync(latest.Id, userId, CancellationToken.None);
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Reviewing the build of hero {HeroId} failed", heroId);
            failed = true;
        }
        if (ask != _reviewAsks) return; // another hero was opened
        Reviewing = false;
        // A live snapshot during the review (a minute or two) makes its result describe an older sheet: say so.
        var outcome = HeroPageRules.ReviewOutcomeFor(latest.Id, Hero?.LatestSnapshot?.Id, failed);
        Critique = outcome == ReviewOutcome.Show ? critique : null;
        CritiqueError = outcome switch
        {
            ReviewOutcome.HeroChanged => HeroPageRules.ReviewHeroChangedText,
            ReviewOutcome.Failed => SafeLive.ReviewFailedText,
            _ => null,
        };
    }

    private async Task ReloadBuildStatusAsync()
    {
        var heroId = _heroId;
        var open = _opens;
        var ticket = BeginRead();
        var hero = await source.HeroAsync(heroId, userId);
        var build = await source.BuildStatusAsync(heroId, userId);
        if (open != _opens || !Accept(ticket)) return;
        if (hero is not null) Hero = hero;
        BuildStatus = build;
    }

    private void DropReview()
    {
        Critique = null;
        CritiqueError = null;
    }

    private async Task OpenEditorAsync()
    {
        // A sheet read without its secret items would lose them in a save.
        if (Editor.Opening || !MayOpenEditor || InFight || SheetUnreadable || Hero?.LatestSnapshot?.Sheet.Filtered == true) return;
        RepairDone = null;
        var mine = _opening = new object();
        try
        {
            await OpenEditorAsync(mine);
        }
        finally
        {
            if (_opening == mine) _opening = null;
        }
    }

    private async Task OpenEditorAsync(object mine)
    {
        // Anything raised from here on is about the copy being made now, so the old notice goes first.
        Changes.Clear();
        var heroId = _heroId;
        var edition = Edition;
        Editor.BeginOpening(); // the first await below re-renders the button as "Loading…"
        var rules = await Editor.ReadRulesAsync(edition, heroId);
        if (_opening != mine) return;
        Editor.EndOpening();
        var saved = Hero!.LatestSnapshot?.Sheet;
        var baseSnapshotId = Hero.LatestSnapshot?.Id;
        var copy = await Editor.PrepareAsync(saved, rules, edition, heroId);
        if (_opening != mine) return;
        Editor.Take(copy);
        EditBase = baseSnapshotId;
        // A snapshot saved while the editor was opening (the page took it, or a notice was raised for it) is newer than
        // the copy: the notice says so, and saving without loading it is the user's choice.
        var newerMeanwhile = EditNotice.NewerAfterOpen(baseSnapshotId, Hero?.LatestSnapshot?.Id, Changes.Newest);
        Changes.Clear();
        if (newerMeanwhile is { } newer) Changes.Raise(newer);
        Editing = true;
        Correcting = !CanEdit;
        if (Correcting) StartCorrectionFields();
        ShowCurrentSheet();
    }

    private void LeaveEditor()
    {
        LeftCampaign = false;
        LiveError = null;
        Editing = false;
        EditBase = null;
        Changes.Clear();
        _opening = null; // one still loading does not open any more
        Correcting = false;
        Reason = "";
        Editor.EndOpening();
        Editor.Close();
        _save.Clear();
    }

    public async Task ViewSnapshotAsync(long snapshotId)
    {
        var ask = ++_sheetAsks;
        var snapshot = await source.SnapshotAsync(snapshotId, userId, CancellationToken.None);
        if (ask != _sheetAsks || !CanSeeSheets) return;
        ViewingSnapshot = snapshot;
        Tab = SheetTab;
    }

    public void ClearSnapshot() => ViewingSnapshot = null;

    public async Task OpenSpellAsync(string name)
    {
        var ask = ++_spellAsks;
        SpellOpen = name;
        SpellInfo = null;
        SpellLoading = true;
        SpellInfo? info = null;
        try
        {
            info = await source.SpellAsync(name, Edition, CancellationToken.None);
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Hero page: looking up the spell {Spell} for hero {HeroId} failed", name, _heroId);
        }
        if (ask != _spellAsks) return; // another spell was opened, or the popup closed, while this one was looked up
        SpellInfo = info;
        SpellLoading = false;
    }

    public void CloseSpell()
    {
        _spellAsks++;
        SpellOpen = null;
        SpellInfo = null;
        SpellLoading = false;
    }

    public async Task<HeroPageStep> ChangeTabAsync(string tab)
    {
        var leavingPlanner = Tab == LevelUpTab && tab != LevelUpTab;
        Tab = tab;
        if (!leavingPlanner) return new HeroPageStep.Stay();
        // The planner is gone: the notice no longer applies, and what was held back is read now.
        Changes.Clear();
        await SafeLive.TryAsync(() => ReloadSameHeroAsync(), log, "read the hero again after the planner closed");
        await ReadNowAsync();
        return GoPracticeIfLeft();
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
        _life.StopLeaving();
        (_save, _delete, _move, _copy, _unlink, _repair) = (new(), new(), new(), new(), new(), new());
        RepairDone = null;
        CopyForm = null;
        ForgetGift();
        ForgetHandOver();
        ForgetNow();
        _rest = new();
        RestForm = null;
        RestDone = null;
        AteAndDrank = true;
        _diceChoice = null;
        _unfed = null;
        ForgetChoices();
        ForgetCorrection();
        _rights = null;
        LeaveEditor();
        Editor.Forget();
        LoadingNew = false;
        DeleteAsked = false;
        BuildLinkOpen = false;
        _reviewAsks++;
        Reviewing = false;
        DropReview();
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

        await ReadNowAsync(ct);
        if (open != _opens) return new HeroPageStep.Stay();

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
        await ReadSessionAsync();
        await ReadTakersAsync();
        return new HeroPageStep.Stay();
    }

    public async Task<HeroPageStep> OnLiveAsync(LiveChange change)
    {
        HeroPageStep step = new HeroPageStep.Stay();
        if (_life.IgnoresLive || Hero is null || NotFound) return step;
        var heroId = _heroId;
        var plan = HeroPagePlan.For(change, heroId);
        HeroRead? prefetched = null;
        long prefetchTicket = 0;
        if (plan.Access && Hero.CampaignId is long campaignId)
        {
            var own = Hero.UserId == userId;
            var access = await source.AccessAsync(campaignId, userId, CancellationToken.None);
            // An own hero is read before the access is applied: when it went back to practice (the owner lost the campaign or
            // became a Viewer) it is still theirs to edit. Read after the access, so a read that is older than the access
            // can only say "returned" too late, never too early.
            if (own)
            {
                prefetchTicket = BeginRead();
                prefetched = await source.ReadAsync(heroId, userId, CancellationToken.None);
            }
            if (!Shows(heroId) || _life.IgnoresLive || Hero is null) return step;
            var returned = prefetched is not null && prefetched.Hero.CampaignId is null;
            var decision = HeroLiveAccess.Decide(access, change, own, returned, EditorOpen, PracticeHref);
            switch (decision.Action)
            {
                case HeroAccessAction.GoTo:
                    // An own hero went back to practice: its practice address needs a fresh load, a campaign hero goes to the list.
                    _life.BeginLeaving();
                    return new HeroPageStep.GoTo(decision.Target!, decision.ForceLoad);
                case HeroAccessAction.StayAsPractice:
                    await BecomePracticeAsync();
                    break;
                default:
                    if (access is not null) step = ApplyAccess(access);
                    break;
            }
        }
        if (plan.Reload)
        {
            await ReloadSameHeroAsync(prefetched, prefetchTicket);
            await ReadNowAsync();
            // After the sheet: the panel's "known" spells and the loadouts follow the same change.
            await panels.ReloadLoadoutsAsync();
        }
        else if (plan.Now)
        {
            await ReadNowAsync();
        }
        if (!Shows(heroId)) return new HeroPageStep.Stay();
        if (change.Part is null or CampaignPart.Sessions or CampaignPart.Members) await ReadSessionAsync();
        if (!Shows(heroId)) return new HeroPageStep.Stay();
        // Another hero of the party joining or leaving changes who can be given to.
        if (change.Part is null or CampaignPart.Party or CampaignPart.Members or CampaignPart.Settings)
            await ReadTakersAsync();
        if (!Shows(heroId)) return new HeroPageStep.Stay();
        KeepHandOver();
        return step;
    }

    // "Load the new version": edits start again from the newest snapshot; the session number and label being typed stay.
    public async Task LoadNewVersionAsync()
    {
        if (LoadingNew) return;
        LoadingNew = true; // until the editor is rebuilt
        LiveError = null;
        var open = _opens;
        var before = Changes.Newest;
        try
        {
            // A button, not the live queue: a failure is logged and shown, and the edits and the notice stay.
            var loaded = await SafeLive.TryAsync(async () =>
            {
                if (await TakeNewestAsync()) await OpenEditorAsync();
            }, log, "load the new hero version");
            if (loaded || open != _opens) return;
            LiveError = SafeLive.LoadNewFailedText;
            if (before is { } newer) Changes.Raise(newer);
        }
        finally
        {
            if (open == _opens) LoadingNew = false;
        }
    }

    // A ticket for a read of the hero; Accept takes it once the read has answered, and says no when a read that started
    // later, or another hero, has already been taken.
    private long BeginRead() => _heroReads.Begin();

    private bool Accept(long ticket) => _heroReads.Accept(ticket);

    // True when the editor has to start again from the hero just read.
    private async Task<bool> TakeNewestAsync()
    {
        var heroId = _heroId;
        var ticket = BeginRead();
        var read = await source.ReadAsync(heroId, userId, CancellationToken.None);
        if (!Shows(heroId) || !Accept(ticket)) return false;
        if (read is null)
        {
            NotFound = true;
            Editing = false;
            return false;
        }
        ApplySide(read);
        Hero = LeftCampaign ? read.Hero with { CampaignId = null } : read.Hero;
        Edition = read.Edition;
        DropReview();
        Changes.Clear();
        await ReadNowAsync();
        if (Editing) return true;
        if (Tab == LevelUpTab && Hero.LatestSnapshot is { } latest) await panels.RestartPlanAsync(latest.Sheet);
        return false;
    }

    // The same hero again, without the reset a new hero gets. Unsaved edits and the planner in progress are
    // never replaced: a newer version raises the notice instead.
    private async Task ReloadSameHeroAsync(HeroRead? prefetched = null, long prefetchTicket = 0)
    {
        var heroId = _heroId;
        var ticket = prefetched is null ? BeginRead() : prefetchTicket;
        var read = prefetched ?? await source.ReadAsync(heroId, userId, CancellationToken.None);
        if (!Shows(heroId) || _life.IgnoresLive || !Accept(ticket)) return;
        if (read is null)
        {
            NotFound = true;
            Editing = false;
            return;
        }

        var held = Editing ? EditBase : Hero?.LatestSnapshot?.Id;
        var newest = read.Hero.LatestSnapshot?.Id;
        var saving = Saving || (Tab == LevelUpTab && panels.PlanSaving);
        var action = EditNotice.Decide(EditorOpen, saving, EditNotice.Changed(newest, held));
        ApplySide(read);
        // Dead, former or active is not part of the sheet: it is taken whatever is open.
        if (Hero is not null && Hero.Standing != read.Hero.Standing) Hero = Hero with { Standing = read.Hero.Standing };
        // Nor is what the reader may see of the same version: a changed role shows or hides the secret items.
        if (Hero?.LatestSnapshot is { } shown && read.Hero.LatestSnapshot is { } now && shown.Id == now.Id
            && shown.Sheet.Filtered != now.Sheet.Filtered)
            Hero = Hero with { LatestSnapshot = now };
        switch (action)
        {
            case LiveEditAction.Notify:
                Changes.Raise(newest!.Value);
                break;
            case LiveEditAction.Reload:
                await ApplyHeroAsync(read);
                break;
            default:
                // Nothing newer: only a rename, a move or a changed edition changes what the page holds, and only while
                // nothing is open (the editor and the planner start from the edition they were opened with).
                if (HeroPageRules.TakesOutsideChange(Editing, PlanningLevel, saving))
                {
                    if (Hero is null || Hero.Name != read.Hero.Name || Hero.CampaignId != read.Hero.CampaignId)
                        Hero = read.Hero;
                    Edition = read.Edition;
                }
                break;
        }
    }

    // Takes the newest hero into the page: the sheet tabs, the summary and the planner start from it. The tab stays.
    private async Task ApplyHeroAsync(HeroRead read)
    {
        Hero = read.Hero;
        Edition = read.Edition;
        DropReview();
        Changes.Clear();
        if (!Tabs.Contains(Tab)) Tab = SheetTab;
        if (Tab == LevelUpTab && Hero.LatestSnapshot is { } latest && !panels.PlanOpen)
            await panels.RestartPlanAsync(latest.Sheet);
    }

    // The hero left its campaign while edits or a level plan are open: nothing typed is dropped. From now on the page is a
    // practice hero's page of its owner, with campaigns to move into again; Save and Cancel go to /heroes/{id}.
    private async Task BecomePracticeAsync()
    {
        LeftCampaign = true;
        Hero = Hero! with { CampaignId = null };
        CanEdit = true;
        DeleteAsked = false;
        CampaignName = "";
        Picker = source.MovePicker(userId, Edition);
        var picker = Picker;
        await SafeLive.TryAsync(() => picker.LoadAsync(CancellationToken.None), log, "list campaigns to move the hero into");
    }

    // The role or the campaign's state changed: what the page offers follows at once.
    private HeroPageStep ApplyAccess(CampaignAccessInfo access)
    {
        SetRights(access);
        if (!CanSeeSheets) ViewingSnapshot = null;
        // A correction's editor stays while the reader may still correct; a session or a fight only blocks its save.
        var closed = !(CanEdit || (Correcting || _opening is not null) && CanCorrect)
            && (Editing || _opening is not null) && _life.MayNavigate;
        // The editor closes here, not when the address changes: the reload after this must see it closed.
        if (closed) LeaveEditor();
        if (!Tabs.Contains(Tab)) Tab = SheetTab;
        return closed ? new HeroPageStep.OwnPage() : new HeroPageStep.Stay();
    }

    // The hero left its campaign while a level plan was open; with nothing open any more, its own page is the place to be.
    private HeroPageStep GoPracticeIfLeft()
    {
        if (!LeftCampaign || EditorOpen || !_life.MayNavigate) return new HeroPageStep.Stay();
        _life.BeginLeaving();
        return new HeroPageStep.GoTo(PracticeHref, ForceLoad: true);
    }

    private void ShowCurrentSheet()
    {
        ViewingSnapshot = null;
        Tab = SheetTab;
    }

    // What is shown beside the sheet: build, links, history, campaign name. Safe while edits are open.
    private void ApplySide(HeroRead read)
    {
        BuildStatus = read.Build;
        Bastions = read.Bastions;
        Snapshots = read.Snapshots;
        if (read.CampaignName is not null) CampaignName = read.CampaignName;
    }

    private void SetRights(CampaignAccessInfo? access)
    {
        _rights = access;
        CanEdit = HeroPageRules.CanEditHero(access, Hero!.UserId, userId);
        CanSeeSheets = Hero.UserId == userId || access?.CanRunSessionPrep == true;
        // What was open for a right that is gone closes with it.
        if (!CanSeeSheets) Critique = null;
        if (!OwnerButtons)
        {
            DeleteAsked = false;
            BuildLinkOpen = false;
        }
    }
}