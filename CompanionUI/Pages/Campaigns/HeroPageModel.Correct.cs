using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>
/// "Correct hero": the Owner and Co-DMs edit a hero that is not theirs, only while no session is open and no fight runs.
/// It is the editor, saved through <c>CorrectAsync</c>; what was typed stays after a refusal.
/// </summary>
public sealed partial class HeroPageModel
{
    public const string FightBlockedText = "Corrections wait for the end of the fight.";
    public const string PrivateReasonText = "Only the DMs and this hero's player read the reason.";
    public const string OpenReasonText = "Everyone who can open the campaign reads the reason.";

    private UiAction _endSession = new();
    private int _askedDay; // the campaign's day "End session" was asked on
    private int _seenHp;
    private int _seenTempHp;

    public bool CanCorrect =>
        Hero is { CampaignId: not null, LatestSnapshot.Sheet: { Unreadable: false, Filtered: false } } && Hero.UserId != userId
        && _rights is { IsArchived: false, CanRunSessionPrep: true };

    /// <summary>The campaign's open session, read for who may correct the hero.</summary>
    public SessionView? OpenSession { get; private set; }

    /// <summary>Why a correction has to wait; null when it may start.</summary>
    public string? CorrectionBlocked =>
        !CanCorrect ? null
        : OpenSession is { } session ? $"Corrections wait for the end of {SessionText.Heading(session)}."
        : FightRuns || InFight ? FightBlockedText
        : null;

    /// <summary>The open editor is a correction.</summary>
    public bool Correcting { get; private set; }

    public int CorrectedHp { get; set; }
    public int CorrectedTempHp { get; set; }
    public string Reason { get; set; } = "";

    /// <summary>Who will read the reason: with a secret item on the saved or the edited sheet, not everyone.</summary>
    public string ReasonReaders =>
        (Hero?.LatestSnapshot?.Sheet.Equipment ?? []).Concat(Editor.Sheet.Equipment).Any(l => l.Secret)
            ? PrivateReasonText
            : OpenReasonText;

    public bool EndSessionAsked { get; private set; }
    public UiAction EndSessionAction => _endSession;

    /// <summary>The days that passed, as typed in the question.</summary>
    public int? DaysPassed { get; set; } = 0;

    // The day is read as the question opens, so an end with days never counts on top of another move.
    public async Task AskEndSessionAsync()
    {
        if (Hero?.CampaignId is not { } campaignId) return;
        var open = _opens;
        _endSession.Clear();
        DaysPassed = 0;
        await ReadDayAsync(campaignId);
        if (open != _opens) return;
        EndSessionAsked = true;
    }

    private async Task ReadDayAsync(long campaignId) =>
        await SafeLive.TryAsync(
            async () => _askedDay = await source.DayAsync(campaignId, CancellationToken.None) ?? _askedDay,
            log, "read the campaign's day");

    public void CancelEndSession() => EndSessionAsked = false;

    public async Task EndSessionAsync()
    {
        if (!CanCorrect || !EndSessionAsked || OpenSession is not { } session) return;
        var open = _opens;
        var campaignId = Hero!.CampaignId!.Value;
        await _endSession.RunAsync(async () =>
        {
            var ended = await source.EndSessionAsync(
                campaignId, session.Id, DaysPassed ?? 0, _askedDay, CancellationToken.None);
            if (open != _opens) return null;
            // The question stays, with what was typed; the next press counts from the day that is now.
            if (ended == EndResult.Stale)
            {
                await ReadDayAsync(campaignId);
                return DayText.Changed;
            }

            if (ended == EndResult.OutOfRange) return DayText.TypePassed;
            EndSessionAsked = false;
            await ReadSessionAsync();
            return ended == EndResult.Ended ? null : SessionText.EndFailed;
        }, new UiActionOptions(
            SessionText.EndFailed, ex => log.LogWarning(ex, "Ending the session of campaign {CampaignId} failed", campaignId)));
    }

    /// <param name="day">The DM's own day.</param>
    public async Task<HeroPageStep> SaveCorrectionAsync(DateOnly day)
    {
        HeroPageStep step = new HeroPageStep.Stay();
        if (!Correcting) return step;
        var open = _opens;
        var heroId = _heroId;
        var edition = Edition;
        var seen = EditBase ?? 0;
        var options = new UiActionOptions(
            SafeLive.SaveFailedText, ex => log.LogWarning(ex, "Correcting hero {HeroId} failed", heroId));
        await _save.RunAsync(async () =>
        {
            var saved = Hero?.LatestSnapshot?.Sheet;
            if (LanguageEdits.FirstRefused(source.Languages, edition, saved?.Languages, Editor.Sheet.Languages) is { } notBook)
                return $"{notBook} is not a book language; pick languages from the list.";
            CorrectionResult result;
            try
            {
                var sheet = await Editor.FinishAsync(saved, edition);
                result = await source.CorrectAsync(
                    heroId, seen, sheet, new HpCorrection(_seenHp, _seenTempHp, CorrectedHp, CorrectedTempHp), Reason, day,
                    CancellationToken.None);
            }
            catch (ClassNotOnFileException ex)
            {
                return ex.Message;
            }

            if (open != _opens) return null;
            if (result != CorrectionResult.Changed)
            {
                await ReadAfterRefusalAsync(result);
                return CorrectionMessages.Of(result);
            }

            step = await AfterSaveAsync(open, heroId);
            return null;
        }, options);
        return step;
    }

    // What was typed stays; what the refusal was about is read again.
    private async Task ReadAfterRefusalAsync(CorrectionResult result)
    {
        if (result is CorrectionResult.InSession or CorrectionResult.InFight) await ReadSessionAsync();
        if (result is not (CorrectionResult.Stale or CorrectionResult.InFight or CorrectionResult.Dead)) return;
        await SafeLive.TryAsync(() => ReloadSameHeroAsync(), log, "read the hero again after a refused correction");
        await ReadNowAsync();
        SeeHitPoints();
    }

    // The hit points now: a field the DM left alone follows, a typed one stays.
    private void SeeHitPoints()
    {
        if (Now is not { } read) return;
        if (CorrectedHp == _seenHp) CorrectedHp = read.Now.CurrentHp;
        if (CorrectedTempHp == _seenTempHp) CorrectedTempHp = read.Now.TempHp;
        (_seenHp, _seenTempHp) = (read.Now.CurrentHp, read.Now.TempHp);
    }

    private void StartCorrectionFields()
    {
        _seenHp = CorrectedHp = Now?.Now.CurrentHp ?? 0;
        _seenTempHp = CorrectedTempHp = Now?.Now.TempHp ?? 0;
    }

    private bool MayOpenEditor => CanEdit || CanCorrect && CorrectionBlocked is null;

    private async Task ReadSessionAsync()
    {
        if (!CanCorrect)
        {
            OpenSession = null;
            return;
        }

        var open = _opens;
        var campaignId = Hero!.CampaignId!.Value;
        SessionView? session = null;
        var read = await SafeLive.TryAsync(
            async () => session = await source.OpenSessionAsync(campaignId, CancellationToken.None),
            log, "read the open session");
        if (!read || open != _opens) return;
        OpenSession = session;
        if (session is null) EndSessionAsked = false;
    }

    private void ForgetCorrection()
    {
        _endSession = new();
        OpenSession = null;
        EndSessionAsked = false;
    }
}
