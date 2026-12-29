using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;

using TableKind = DndMcpAICsharpFun.Features.Campaigns.Access.CampaignTable;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>
/// The Party tab: whether the reader may add or change their hero, their own request, the requests a DM answers, and the
/// picker. It lives as long as the campaign page, so a live reload or a look at another tab loses nothing. Its methods
/// run only from component callbacks: the database user exists only there.
/// </summary>
/// <param name="free">The reader's heroes in no campaign that fit this one; null in a D&amp;D campaign: those of its edition.</param>
public sealed class PartyTabModel(
    ICampaignDetailSource source, long userId, ILogger? logger = null,
    Func<CancellationToken, Task<IReadOnlyList<Hero>>>? free = null)
{
    public const string UnreadText = "Your choices couldn't be read. Reload the page.";
    public const string ListFailedText = "Your heroes couldn't be read. Try again.";

    private readonly LatestRead _reads = new();
    private readonly LatestRead _choiceReads = new();
    private CampaignAccessInfo? _access;
    private bool _fightRan;

    public IReadOnlyList<Hero> Heroes { get; private set; } = [];
    public HeroPlace Place { get; private set; } = HeroPlace.None;
    public OwnHeroRequest? Own { get; private set; }
    public IReadOnlyList<HeroRequestView> Requests { get; private set; } = [];

    /// <summary>The first read failed, so nothing is offered.</summary>
    public bool Unread { get; private set; }

    public bool PickerOpen { get; private set; }
    public IReadOnlyList<Hero> Choices { get; private set; } = [];
    public long Picked { get; set; }

    /// <summary>How the last pick ended.</summary>
    public HeroChangeResult? Last { get; private set; }

    public UiAction Act { get; } = new();

    private bool MayBring => _access?.CanEdit(TableKind.Heroes, RowOwner.Self) == true;

    public bool RunsCampaign => _access is { CanRunSessionPrep: true, IsArchived: false };

    public bool ShowAdd => MayBring && Place == HeroPlace.Free;

    // While a request waits, its line stands where the button was.
    public bool ShowChange => MayBring && Waiting is null && Place is HeroPlace.Taken or HeroPlace.NeedsYes;

    public bool ShowAfterFight => MayBring && Place == HeroPlace.AfterFight;

    public OwnHeroRequest? Waiting => Own is { State: HeroRequestState.Open } ? Own : null;

    public OwnHeroRequest? Refused => Own is { State: HeroRequestState.Refused } ? Own : null;

    public IReadOnlyList<Hero> Active => [.. Heroes.Where(h => h.Standing == HeroStanding.Active)];

    public IReadOnlyList<Hero> Former => [.. Heroes.Where(h => h.Standing != HeroStanding.Active)];

    public bool CanPlayAgain(Hero hero) =>
        RunsCampaign && hero.Standing == HeroStanding.Former
        && !Heroes.Any(h => h.UserId == hero.UserId && h.Standing == HeroStanding.Active);

    /// <summary>Whether a fight of the campaign runs, as the page just read it.</summary>
    public void TakeFight(bool runs)
    {
        if (_fightRan && !runs) Act.Clear(); // "try when the fight is over" no longer holds
        _fightRan = runs;
    }

    /// <summary>
    /// Reads what the tab offers, for the campaign's heroes as the page just read them. An open picker and its choice
    /// stay. <paramref name="quiet"/> is for a reload: a failure is logged and keeps what is shown.
    /// </summary>
    public async Task LoadAsync(
        CampaignAccessInfo access, IReadOnlyList<Hero> heroes, CancellationToken ct, bool quiet = false)
    {
        var ticket = _reads.Begin();
        _access = access;
        Heroes = heroes;
        if (!MayBring) ClosePicker();
        try
        {
            var place = MayBring ? await source.PlaceAsync(access.CampaignId, ct) : HeroPlace.None;
            var own = MayBring ? await source.OwnRequestAsync(access.CampaignId, userId, ct) : null;
            var requests = RunsCampaign ? await source.RequestsAsync(access.CampaignId, ct) : [];
            if (!_reads.Accept(ticket)) return;
            (Place, Own, Requests, Unread) = (place, own, requests, false);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            logger?.LogWarning(e, "Campaign page: reading the party choices of campaign {CampaignId} failed", access.CampaignId);
            if (!quiet && _reads.Accept(ticket)) Unread = true;
            return;
        }

        if (PickerOpen) await ReadChoicesAsync(ct);
    }

    public async Task OpenPickerAsync(CancellationToken ct)
    {
        if (!MayBring || Act.Busy) return;
        Act.Clear();
        Picked = 0;
        await Act.RunAsync(
            async () =>
            {
                if (!await ReadChoicesAsync(ct)) return ListFailedText;
                PickerOpen = true; // opened after the read, so it never says "none" while reading
                return null;
            },
            new UiActionOptions(ListFailedText, e => logger?.LogWarning(e, "Campaign page: opening the hero picker failed")));
    }

    public void ClosePicker()
    {
        PickerOpen = false;
        Picked = 0;
        Choices = [];
    }

    // False when the list couldn't be read; the old one stays.
    private async Task<bool> ReadChoicesAsync(CancellationToken ct)
    {
        if (_access is not { } access) return false;
        var ticket = _choiceReads.Begin();
        try
        {
            var practice = free is null ? await source.PracticeHeroesAsync(userId, access.DndEdition, ct) : await free(ct);
            if (!_choiceReads.Accept(ticket)) return true;
            Choices = [.. practice, .. Heroes.Where(h => h.UserId == userId && h.Standing == HeroStanding.Former)];
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            logger?.LogWarning(e, "Campaign page: listing the heroes to pick in campaign {CampaignId} failed", access.CampaignId);
            return false;
        }

        if (Picked != 0 && Choices.All(h => h.Id != Picked)) Picked = 0;
        return true;
    }

    /// <summary>Brings the picked hero, or asks the DM to; true when that was taken.</summary>
    public async Task<bool> SubmitAsync(CancellationToken ct)
    {
        Last = null;
        var picked = Picked;
        if (picked == 0 || _access is not { } access) return false;
        return await RunAsync(async () =>
        {
            var result = await source.ChangeHeroAsync(access.CampaignId, picked, ct);
            var refusal = HeroPlaceTexts.Refusal(result);
            if (refusal is null)
            {
                Last = result;
                ClosePicker();
            }

            return refusal;
        }, ct);
    }

    /// <summary>Drops the own request: "Cancel" on a waiting one, "OK" on a refused one.</summary>
    public Task CancelRequestAsync(CancellationToken ct) => _access is not { } access
        ? Task.CompletedTask
        : RunAsync(async () =>
        {
            await source.CancelRequestAsync(access.CampaignId, ct);
            return null;
        }, ct);

    /// <summary>The DM's answer, about the hero the DM was shown.</summary>
    public Task AnswerAsync(HeroRequestView request, bool allow, CancellationToken ct) => _access is not { } access
        ? Task.CompletedTask
        : RunAsync(async () =>
        {
            var result = await source.AnswerRequestAsync(access.CampaignId, request.UserId, request.HeroId, allow, ct);
            return result == HeroChangeResult.Gone ? HeroPlaceTexts.RequestChangedText : HeroPlaceTexts.Refusal(result);
        }, ct);

    public Task PlayAgainAsync(long heroId, CancellationToken ct) => _access is not { } access
        ? Task.CompletedTask
        : RunAsync(async () =>
        {
            var result = await source.ActivateHeroAsync(access.CampaignId, heroId, ct);
            // for who still runs the campaign, the one thing that stands in the way
            return result == HeroChangeResult.NotAllowed && RunsCampaign
                ? HeroPlaceTexts.PlayerHasActiveText
                : HeroPlaceTexts.Refusal(result);
        }, ct);

    // Read again whatever the answer: a refusal means the tab showed something old.
    private Task<bool> RunAsync(Func<Task<string?>> work, CancellationToken ct) =>
        Act.RunAsync(work, new UiActionOptions(
            HeroPlaceTexts.FailedText,
            e => logger?.LogWarning(e, "Campaign page: changing the party of campaign {CampaignId} failed", _access?.CampaignId))
        {
            After = () => _access is { } access ? LoadAsync(access, Heroes, ct, quiet: true) : Task.CompletedTask,
        });
}