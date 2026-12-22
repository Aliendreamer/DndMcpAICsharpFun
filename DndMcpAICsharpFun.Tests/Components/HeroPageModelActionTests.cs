using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.Logging;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The hero page's delete, move, build link, build review and level-up, over a fake source.</summary>
public sealed class HeroPageModelActionTests
{
    private const string DeleteFailed = "The hero couldn't be deleted. Try again.";
    private const string LinkFailed = "The build link couldn't be changed. Try again.";

    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static readonly HeroPageStep Stay = new HeroPageStep.Stay();
    private static readonly HeroBuildStatus Linked = new(null!, default, null);

    private readonly FakeHeroPageSource _source = new();
    private readonly FakeHeroPagePanels _panels = new();
    private readonly ListLogger _log = new();

    // The page on the owner's campaign hero, whose saved sheet is 1.
    private async Task<HeroPageModel> OpenedAsync(long reader = Owner)
    {
        _source.Access = AccessFor(reader);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(reader), sheet: 1) with { Build = Linked });
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, AccessFor(reader)) with { Build = Linked });
        var model = new HeroPageModel(_source, _panels, reader, _log);
        await model.OpenAsync(HeroId, Ct);
        _source.Calls.Clear();
        return model;
    }

    private async Task<HeroPageModel> PracticeAsync()
    {
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Practice(HeroId, Owner));
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Practice(OtherHeroId, Owner));
        _source.Campaigns.MovableTargetsAsync(Owner, DndVersion.Edition2024, Arg.Any<CancellationToken>())
            .Returns([new CampaignSummary(CampaignId, Owner, "World", "", DateTime.UnixEpoch, 0)]);
        var model = new HeroPageModel(_source, _panels, Owner, _log);
        await model.OpenAsync(HeroId, Ct);
        model.Picker.SelectedId = CampaignId;
        return model;
    }

    private void MoveAnswers(Task<MoveResult> answer) =>
        _source.Campaigns.MoveHeroInAsync(HeroId, CampaignId, Owner, Arg.Any<CancellationToken>()).Returns(answer);

    [Fact]
    public async Task A_deleted_campaign_hero_leads_to_its_campaign_and_listens_no_longer()
    {
        var model = await OpenedAsync();
        model.StartDelete();

        var step = await model.DeleteAsync();
        _source.Calls.Clear();
        await model.OnLiveAsync(new LiveChange(null, null));

        step.Should().Be(new HeroPageStep.GoTo($"/campaigns/{CampaignId}"));
        _source.Deletes.Should().Equal(HeroId);
        _source.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_deleted_practice_hero_leads_to_the_hero_list()
    {
        var model = await PracticeAsync();

        (await model.DeleteAsync()).Should().Be(new HeroPageStep.GoTo("/heroes"));
    }

    [Theory]
    [InlineData(false, DeleteFailed)]
    [InlineData(true, null)]
    public async Task A_delete_that_fails_says_why_and_is_logged_unless_only_looking(bool lookOnly, string? text)
    {
        var model = await OpenedAsync();
        model.StartDelete();
        Exception failure = lookOnly ? new LookOnlyException() : new InvalidOperationException("down");
        _source.Delete = Task.FromException(failure);

        var step = await model.DeleteAsync();

        step.Should().Be(Stay);
        model.DeleteAsked.Should().BeTrue();
        model.DeleteError.Should().Be(text ?? LookOnlyException.Text);
        model.OwnerActionRunning.Should().BeFalse();
        if (!lookOnly)
            _log.Entries.Should().ContainSingle(e => e.Level == LogLevel.Warning && e.Error == failure)
                .Which.Text.Should().Contain($"hero {HeroId}");

        model.CancelDelete();
        model.DeleteAsked.Should().BeFalse();
        model.DeleteError.Should().BeNull();
    }

    [Theory]
    [InlineData("delete")]
    [InlineData("unlink")]
    public async Task A_second_press_while_one_runs_does_nothing(string first)
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource();
        _source.Delete = held.Task;
        _source.Unlink = held.Task;
        Task Press(string what) => what == "delete" ? model.DeleteAsync() : model.UnlinkBuildAsync();

        var running = Press(first);
        var again = Press("delete");
        var other = Press("unlink");

        again.IsCompleted.Should().BeTrue();
        other.IsCompleted.Should().BeTrue("delete and unlink wait for each other");
        model.OwnerActionRunning.Should().BeTrue();
        held.SetResult();
        await running;
        (_source.Deletes.Count + _source.Unlinks.Count).Should().Be(1);
    }

    [Fact]
    public async Task A_moved_hero_leads_to_its_campaign_page_with_a_full_load()
    {
        var model = await PracticeAsync();
        MoveAnswers(Task.FromResult(MoveResult.Moved));

        var step = await model.MoveAsync();

        step.Should().Be(new HeroPageStep.GoTo($"/campaigns/{CampaignId}/heroes/{HeroId}", ForceLoad: true));
    }

    [Fact]
    public async Task A_refused_move_stays_and_says_why()
    {
        var model = await PracticeAsync();
        MoveAnswers(Task.FromResult(MoveResult.Frozen));

        var step = await model.MoveAsync();

        step.Should().Be(Stay);
        model.Picker.Notice.Should().Be(HeroMovePicker.Message(MoveResult.Frozen));
    }

    [Fact]
    public async Task A_move_with_no_campaign_chosen_does_nothing()
    {
        var model = await PracticeAsync();
        model.Picker.SelectedId = 0;

        (await model.MoveAsync()).Should().Be(Stay);

        await _source.Campaigns.DidNotReceiveWithAnyArgs().MoveHeroInAsync(default, default, default, Ct);
    }

    [Fact]
    public async Task A_second_press_of_Move_or_Delete_while_a_move_runs_does_nothing()
    {
        var model = await PracticeAsync();
        var held = new TaskCompletionSource<MoveResult>();
        MoveAnswers(held.Task);

        var first = model.MoveAsync();
        var second = model.MoveAsync();
        var delete = model.DeleteAsync();

        second.IsCompleted.Should().BeTrue();
        delete.IsCompleted.Should().BeTrue();
        _source.Deletes.Should().BeEmpty();
        held.SetResult(MoveResult.Moved);
        await first;
        await _source.Campaigns.ReceivedWithAnyArgs(1).MoveHeroInAsync(default, default, default, Ct);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_delete_that_ends_after_another_hero_was_opened_leads_nowhere(bool fails)
    {
        var model = await OpenedAsync();
        model.StartDelete();
        var held = new TaskCompletionSource();
        _source.Delete = held.Task;
        var delete = model.DeleteAsync();

        await model.OpenAsync(OtherHeroId, Ct);
        model.OwnerActionRunning.Should().BeFalse();
        model.DeleteAsked.Should().BeFalse();
        if (fails) held.SetException(new InvalidOperationException("down"));
        else held.SetResult();

        (await delete).Should().Be(Stay);
        model.DeleteError.Should().BeNull();
        _source.Calls.Clear();
        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, OtherHeroId));
        _source.Calls.Should().NotBeEmpty("the other hero still listens");
    }

    [Fact]
    public async Task A_move_that_ends_after_another_hero_was_opened_leads_nowhere()
    {
        var model = await PracticeAsync();
        var held = new TaskCompletionSource<MoveResult>();
        MoveAnswers(held.Task);
        var move = model.MoveAsync();

        await model.OpenAsync(OtherHeroId, Ct);
        held.SetResult(MoveResult.Moved);

        (await move).Should().Be(Stay);
        model.OwnerActionRunning.Should().BeFalse();
    }

    [Fact]
    public async Task Unlinking_a_build_reads_its_status_again()
    {
        var model = await OpenedAsync();

        await model.UnlinkBuildAsync();

        _source.Unlinks.Should().Equal(HeroId);
        model.BuildStatus.Should().BeNull();
        model.BuildLinkError.Should().BeNull();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_failed_unlink_says_so(bool lookOnly)
    {
        var model = await OpenedAsync();
        _source.Unlink = Task.FromException(lookOnly ? new LookOnlyException() : new InvalidOperationException("down"));

        await model.UnlinkBuildAsync();

        model.BuildLinkError.Should().Be(lookOnly ? LookOnlyException.Text : LinkFailed);
        model.BuildStatus.Should().Be(Linked);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task An_unlink_that_ends_after_another_hero_was_opened_changes_nothing_there(bool fails)
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource();
        _source.Unlink = held.Task;
        var unlink = model.UnlinkBuildAsync();

        await model.OpenAsync(OtherHeroId, Ct);
        model.OwnerActionRunning.Should().BeFalse();
        _source.Calls.Clear();
        if (fails) held.SetException(new InvalidOperationException("down"));
        else held.SetResult();
        await unlink;

        model.BuildLinkError.Should().BeNull();
        model.BuildStatus.Should().Be(Linked);
        _source.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_linked_build_closes_the_form_and_is_read_again()
    {
        var model = await OpenedAsync();
        model.OpenBuildLink();
        _source.Build = null;

        await model.BuildLinkedAsync(HeroId);

        model.BuildLinkOpen.Should().BeFalse();
        model.BuildStatus.Should().BeNull();
    }

    [Fact]
    public async Task A_build_linked_to_the_hero_before_changes_nothing_on_this_one()
    {
        var model = await OpenedAsync();
        await model.OpenAsync(OtherHeroId, Ct);
        model.OpenBuildLink();

        await model.BuildLinkedAsync(HeroId);

        model.BuildLinkOpen.Should().BeTrue();
        model.BuildStatus.Should().Be(Linked);
    }

    [Fact]
    public async Task A_reader_who_loses_the_owner_buttons_loses_what_was_open()
    {
        var model = await OpenedAsync();
        model.StartDelete();
        model.OpenBuildLink();
        await model.ReviewBuildAsync();
        _source.Access = AccessFor(Owner, archived: true);

        await model.OnLiveAsync(new LiveChange(CampaignPart.Members, null));

        model.DeleteAsked.Should().BeFalse();
        model.BuildLinkOpen.Should().BeFalse();
    }

    [Fact]
    public async Task A_reader_who_loses_the_old_sheets_loses_the_review()
    {
        var model = await OpenedAsync(CoDm);
        await model.ReviewBuildAsync();
        _source.Access = AccessFor(Viewer);

        await model.OnLiveAsync(new LiveChange(CampaignPart.Members, null));

        model.Critique.Should().BeNull();
    }

    [Fact]
    public async Task A_review_shows_its_result()
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource<BuildCritique>();
        _source.Critique = held.Task;

        var review = model.ReviewBuildAsync();
        model.Reviewing.Should().BeTrue();
        model.ReviewBuildAsync().IsCompleted.Should().BeTrue();
        var result = new BuildCritique(1, [], []);
        held.SetResult(result);
        await review;

        model.Reviewing.Should().BeFalse();
        model.Critique.Should().BeSameAs(result);
        model.CritiqueError.Should().BeNull();
    }

    [Fact]
    public async Task A_failed_review_says_so_and_is_logged()
    {
        var model = await OpenedAsync();
        var failure = new InvalidOperationException("down");
        _source.Critique = Task.FromException<BuildCritique>(failure);

        await model.ReviewBuildAsync();

        model.CritiqueError.Should().Be(SafeLive.ReviewFailedText);
        model.Critique.Should().BeNull();
        _log.Entries.Should().ContainSingle(e => e.Level == LogLevel.Warning && e.Error == failure);
    }

    [Fact]
    public async Task A_review_of_a_sheet_that_is_no_longer_the_latest_is_dropped()
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource<BuildCritique>();
        _source.Critique = held.Task;
        var review = model.ReviewBuildAsync();
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Owner), sheet: 2));
        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId));

        held.SetResult(new BuildCritique(1, [], []));
        await review;

        model.Critique.Should().BeNull();
        model.CritiqueError.Should().Be(HeroPageRules.ReviewHeroChangedText);
    }

    [Fact]
    public async Task A_review_that_ends_after_another_hero_was_opened_says_nothing_there()
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource<BuildCritique>();
        _source.Critique = held.Task;
        var review = model.ReviewBuildAsync();

        await model.OpenAsync(OtherHeroId, Ct);
        model.Reviewing.Should().BeFalse();
        held.SetResult(new BuildCritique(1, [], []));
        await review;

        model.Critique.Should().BeNull();
        model.CritiqueError.Should().BeNull();
    }

    [Fact]
    public async Task A_level_taken_reads_the_hero_again_and_drops_the_review_and_the_notice()
    {
        var model = await OpenedAsync();
        await model.ChangeTabAsync(HeroPageModel.LevelUpTab);
        await model.ReviewBuildAsync();
        _panels.PlanOpen = true;
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Owner), sheet: 2) with { Build = Linked });
        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId));
        model.NoticeVisible.Should().BeTrue();
        _source.HeroesNow[HeroId] = Task.FromResult<Hero?>(HeroOf(HeroId, Owner, CampaignId, sheet: 3));
        _source.History = [new HeroSnapshotMeta(3, HeroId, 0, "", 2, DateTime.UnixEpoch)];

        await model.LevelTakenAsync(HeroId);

        model.Hero!.LatestSnapshot!.Id.Should().Be(3);
        model.Snapshots.Should().ContainSingle();
        model.BuildStatus.Should().BeNull();
        model.Critique.Should().BeNull();
        model.NoticeVisible.Should().BeFalse();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_level_of_the_hero_before_changes_nothing_on_this_one(bool openedDuringTheRead)
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource<Hero?>();
        _source.HeroesNow[HeroId] = held.Task;
        Task read = Task.CompletedTask;
        if (openedDuringTheRead) read = model.LevelTakenAsync(HeroId);
        await model.OpenAsync(OtherHeroId, Ct);
        if (!openedDuringTheRead) read = model.LevelTakenAsync(HeroId);

        held.SetResult(HeroOf(HeroId, Owner, CampaignId, sheet: 3));
        await read;

        model.Hero!.Id.Should().Be(OtherHeroId);
        model.BuildStatus.Should().Be(Linked);
    }
}
