using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Live;

using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>The decisions of the fix round for the live pages: each one is a small class the pages ask.</summary>
public sealed class LiveFixRoundTests
{
    private const string Practice = "/heroes/5";

    private static CampaignAccessInfo Access(CampaignRole? role, bool archived = false, bool admin = false) =>
        new(3, 1, role, admin, false, archived, DndVersion.Edition2024, true, role is not null);

    private static LiveChange Of(CampaignPart? part, long? id = null) => new(part, id);

    // ----- I3: an own hero that went back to practice -----------------------------------------------------------------

    [Fact]
    public void An_own_hero_that_went_back_to_practice_with_an_open_editor_stays_and_says_so()
    {
        // The owner was made a Viewer: access still says "can see", but the hero is a practice hero again.
        var d = HeroLiveAccess.Decide(Access(CampaignRole.Viewer), Of(CampaignPart.Members), own: true,
            returnedToPractice: true, editorOpen: true, Practice);

        d.Action.Should().Be(HeroAccessAction.StayAsPractice);
        HeroLiveAccess.LeftCampaignText.Should().Be("This hero left the campaign and is a practice hero again. Your edits are still here.");
    }

    [Fact]
    public void An_own_hero_that_went_back_to_practice_with_no_editor_goes_to_its_practice_page()
    {
        var d = HeroLiveAccess.Decide(Access(CampaignRole.Viewer), Of(CampaignPart.Members), true, true, editorOpen: false, Practice);

        d.Should().Be(new HeroAccessDecision(HeroAccessAction.GoTo, Practice, ForceLoad: true));
    }

    [Fact]
    public void Losing_a_private_campaign_with_an_open_editor_keeps_the_edits_when_the_hero_is_a_practice_hero()
    {
        var d = HeroLiveAccess.Decide(null, Of(CampaignPart.Members), true, returnedToPractice: true, editorOpen: true, Practice);

        d.Action.Should().Be(HeroAccessAction.StayAsPractice);
    }

    [Fact]
    public void A_deleted_campaign_with_an_open_editor_keeps_the_edits_of_an_own_hero_that_is_a_practice_hero()
    {
        var d = HeroLiveAccess.Decide(null, Of(CampaignPart.Deleted), true, true, editorOpen: true, Practice);

        d.Action.Should().Be(HeroAccessAction.StayAsPractice);
    }

    [Fact]
    public void An_own_hero_still_in_the_campaign_follows_the_normal_access_rules()
    {
        // Made a Viewer and the hero is still in the campaign: nobody leaves, the page only reads.
        HeroLiveAccess.Decide(Access(CampaignRole.Viewer), Of(CampaignPart.Members), true, returnedToPractice: false, editorOpen: true, Practice)
            .Action.Should().Be(HeroAccessAction.Stay);
        // No access and the hero was not returned: the practice address, loaded afresh.
        HeroLiveAccess.Decide(null, Of(CampaignPart.Members), true, returnedToPractice: false, editorOpen: true, Practice)
            .Should().Be(new HeroAccessDecision(HeroAccessAction.GoTo, Practice, ForceLoad: true));
    }

    [Fact]
    public void Another_members_hero_goes_to_the_campaign_list_and_an_admin_stays()
    {
        HeroLiveAccess.Decide(null, Of(CampaignPart.Members), own: false, returnedToPractice: false, editorOpen: true, Practice)
            .Should().Be(new HeroAccessDecision(HeroAccessAction.GoTo, LiveAccess.ClosedHref, ForceLoad: false));
        HeroLiveAccess.Decide(null, Of(CampaignPart.Deleted), false, false, false, Practice)
            .Target.Should().Be(LiveAccess.DeletedHref);
        HeroLiveAccess.Decide(Access(null, admin: true), Of(CampaignPart.Members), false, false, false, Practice)
            .Action.Should().Be(HeroAccessAction.Stay);
    }

    // ----- I2: a save that lands while the editor opens -----------------------------------------------------------------

    [Fact]
    public void A_snapshot_that_arrived_while_the_editor_was_opening_raises_the_notice()
    {
        // The editor copied snapshot 10; the page took 11 meanwhile.
        EditNotice.NewerAfterOpen(baseId: 10, heroNewest: 11, noticeNewest: null).Should().Be(11);
        // The notice was raised for 12 while the editor opened from "Load the new version".
        EditNotice.NewerAfterOpen(baseId: 10, heroNewest: 10, noticeNewest: 12).Should().Be(12);
        EditNotice.NewerAfterOpen(10, 11, 12).Should().Be(12);
    }

    [Fact]
    public void Nothing_newer_after_the_editor_opened_raises_nothing()
    {
        EditNotice.NewerAfterOpen(10, 10, null).Should().BeNull();
        EditNotice.NewerAfterOpen(10, null, null).Should().BeNull();
        EditNotice.NewerAfterOpen(null, null, null).Should().BeNull();
    }

    // ----- I8: a refused Bastion save keeps the button -------------------------------------------------------------------

    [Fact]
    public void A_refused_save_does_not_remove_the_notice_and_a_stale_one_shows_it_again()
    {
        var notice = new EditNoticeState();
        notice.Raise(7);
        notice.KeepEditing();
        notice.Visible.Should().BeFalse();

        notice.AfterSave(saved: false, stale: false, newestKnown: null); // a blank name
        notice.Newest.Should().Be(7);

        notice.AfterSave(saved: false, stale: true, newestKnown: 7); // refused as stale
        notice.Visible.Should().BeTrue();
    }

    [Fact]
    public void A_stale_save_raises_the_notice_even_when_none_was_showing()
    {
        var notice = new EditNoticeState();

        notice.AfterSave(saved: false, stale: true, newestKnown: 9);

        notice.Visible.Should().BeTrue();
        notice.Newest.Should().Be(9);
    }

    [Fact]
    public void A_saved_Bastion_clears_the_notice()
    {
        var notice = new EditNoticeState();
        notice.Raise(7);

        notice.AfterSave(saved: true, stale: false, newestKnown: null);

        notice.Visible.Should().BeFalse();
        notice.Newest.Should().BeNull();
    }

    // ----- I1: the Bastion page applies a read unless unsaved edits are open --------------------------------------------

    [Theory]
    [InlineData(false, false, false, LiveEditAction.Reload)] // the same version, but other facts changed (settings, party)
    [InlineData(false, true, false, LiveEditAction.Reload)]
    [InlineData(false, false, true, LiveEditAction.Reload)]
    [InlineData(true, false, false, LiveEditAction.Ignore)]
    [InlineData(true, true, false, LiveEditAction.Notify)]
    [InlineData(true, false, true, LiveEditAction.Notify)]
    public void The_Bastion_page_reloads_whenever_nothing_is_being_edited(bool editing, bool versionChanged, bool force, LiveEditAction expected) =>
        EditNotice.BastionAction(editing, versionChanged, force).Should().Be(expected);

    // ----- M9 ---------------------------------------------------------------------------------------------------------

    [Fact]
    public void The_delete_question_closes_when_the_Bastion_can_no_longer_be_edited()
    {
        BastionPageRules.KeepsDeleteQuestion(confirming: true, canEditPlan: false).Should().BeFalse();
        BastionPageRules.KeepsDeleteQuestion(confirming: true, canEditPlan: true).Should().BeTrue();
        BastionPageRules.KeepsDeleteQuestion(confirming: false, canEditPlan: true).Should().BeFalse();
    }

    // ----- M1 and M13 ---------------------------------------------------------------------------------------------------

    [Fact]
    public void The_echo_of_a_leave_the_user_chose_is_ignored_and_a_failed_leave_listens_again()
    {
        var life = new PageLifetime();
        life.IgnoresLive.Should().BeFalse();

        life.BeginLeaving();
        life.IgnoresLive.Should().BeTrue();

        life.StopLeaving();
        life.IgnoresLive.Should().BeFalse();
    }

    [Fact]
    public void A_page_that_was_left_never_navigates_and_ignores_live_changes()
    {
        var life = new PageLifetime();
        life.MayNavigate.Should().BeTrue();

        life.MarkDisposed();

        life.MayNavigate.Should().BeFalse();
        life.IgnoresLive.Should().BeTrue();
        life.StopLeaving(); // never brings a disposed page back
        life.IgnoresLive.Should().BeTrue();
    }

    // ----- I4 -------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task A_failing_action_is_logged_and_reported_and_never_thrown()
    {
        var log = new CapturingLogger();
        var boom = new InvalidOperationException("db down");

        var ok = await SafeLive.TryAsync(() => throw boom, log, "load the new version");

        ok.Should().BeFalse();
        log.Entries.Should().ContainSingle().Which.Should().Match<(LogLevel Level, Exception? Error, string Text)>(
            e => e.Level == LogLevel.Warning && ReferenceEquals(e.Error, boom) && e.Text.Contains("load the new version"));
    }

    [Fact]
    public async Task A_working_action_runs_and_logs_nothing()
    {
        var log = new CapturingLogger();
        var ran = false;

        var ok = await SafeLive.TryAsync(() => { ran = true; return Task.CompletedTask; }, log, "x");

        ok.Should().BeTrue();
        ran.Should().BeTrue();
        log.Entries.Should().BeEmpty();
    }

    [Fact]
    public void The_messages_a_user_can_see_are_plain_sentences_without_exception_text()
    {
        SafeLive.LoadNewFailedText.Should().Be("The new version couldn't be loaded. Your edits are still here. Try again.");
        SafeLive.SaveFailedText.Should().Be("The hero couldn't be saved. Your edits are still here. Try again.");
        SafeLive.ReviewFailedText.Should().Be("The review couldn't be made. Try again.");
    }

    // ----- M2, M11 --------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(false, false, false, true)]
    [InlineData(true, false, false, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, false, true, false)]
    public void Outside_changes_to_the_hero_page_are_taken_only_when_nothing_is_open(bool editing, bool planning, bool saving, bool expected) =>
        HeroPageRules.TakesOutsideChange(editing, planning, saving).Should().Be(expected);

    [Fact]
    public void A_build_review_that_outlived_its_snapshot_says_so_instead_of_vanishing()
    {
        HeroPageRules.ReviewOutcomeFor(startedFor: 4, current: 4, failed: false).Should().Be(ReviewOutcome.Show);
        HeroPageRules.ReviewOutcomeFor(4, 5, failed: false).Should().Be(ReviewOutcome.HeroChanged);
        HeroPageRules.ReviewOutcomeFor(4, 4, failed: true).Should().Be(ReviewOutcome.Failed);
        HeroPageRules.ReviewHeroChangedText.Should().Be("The hero changed while the review ran, so its result was dropped. Review again.");
    }

    // ----- M3 ---------------------------------------------------------------------------------------------------------

    [Fact]
    public void A_chosen_class_a_target_level_or_a_changed_class_dropdown_count_as_in_progress()
    {
        new WizardProgress().InProgress.Should().BeFalse();
        (new WizardProgress { ClassChosen = true }).InProgress.Should().BeTrue();
        (new WizardProgress { TargetChanged = true }).InProgress.Should().BeTrue();
        (new WizardProgress { EditedClasses = 1 }).InProgress.Should().BeTrue();
        (new WizardProgress { PlanOpen = true }).InProgress.Should().BeTrue();
        (new WizardProgress { Busy = true }).InProgress.Should().BeTrue();
        (new WizardProgress { Planning = true }).Locked.Should().BeTrue();
        (new WizardProgress { ClassChosen = true }).Locked.Should().BeFalse();
    }

    // ----- M6 ---------------------------------------------------------------------------------------------------------

    [Fact]
    public void A_party_change_also_reads_the_Bastions_and_a_settings_change_also_the_add_hero_picker()
    {
        CampaignPagePlan.For(Of(CampaignPart.Party)).Bastions.Should().BeTrue();
        CampaignPagePlan.For(Of(CampaignPart.Settings)).Heroes.Should().BeTrue();
    }

    private sealed class CapturingLogger : ILogger
    {
        public List<(LogLevel Level, Exception? Error, string Text)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, exception, formatter(state, exception)));
    }
}
