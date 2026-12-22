using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>What another user's change does to the open hero page, over a fake source and fake panels.</summary>
public sealed class HeroPageModelLiveTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static readonly LiveChange Members = new(CampaignPart.Members, null);
    private static readonly LiveChange Party = new(CampaignPart.Party, HeroId);
    private static readonly HeroPageStep Stay = new HeroPageStep.Stay();
    private static readonly HeroPageStep ToPractice = new HeroPageStep.GoTo($"/heroes/{HeroId}", ForceLoad: true);

    private readonly FakeHeroPageSource _source = new();
    private readonly FakeHeroPagePanels _panels = new();
    private readonly ListLogger _log = new();

    // The page on the hero whose saved sheet is 1, as this reader.
    private async Task<HeroPageModel> OpenedAsync(long reader, long heroOwner = Owner)
    {
        _source.Access = AccessFor(reader);
        Answer(Read(HeroId, heroOwner, AccessFor(reader), sheet: 1));
        var model = new HeroPageModel(_source, _panels, reader, _log);
        await model.OpenAsync(HeroId, Ct);
        _source.Calls.Clear();
        return model;
    }

    private void Answer(HeroRead? read) => _source.Reads[HeroId] = Task.FromResult(read);

    private TaskCompletionSource<HeroRead?> Hold()
    {
        var held = new TaskCompletionSource<HeroRead?>();
        _source.Reads[HeroId] = held.Task;
        return held;
    }

    // Someone else saved sheet 2.
    private static HeroRead Newer(long heroOwner = Owner) => Read(HeroId, heroOwner, AccessFor(Owner), sheet: 2);

    private static HeroRead Returned(long owner) => Practice(HeroId, owner) with { Edition = DndVersion.Edition2014 };

    private void OpenOtherHero() =>
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, AccessFor(Owner)));

    [Fact]
    public async Task On_an_access_change_of_an_own_hero_the_access_is_read_before_the_hero()
    {
        var model = await OpenedAsync(Owner);

        await model.OnLiveAsync(Members);

        _source.Calls.Should().Equal("access", "hero");
        _panels.LoadoutReloads.Should().Be(1);
    }

    [Fact]
    public async Task A_Co_DM_made_a_Viewer_loses_edit_old_sheets_and_level_up()
    {
        var model = await OpenedAsync(CoDm);
        await model.ChangeTabAsync(HeroPageModel.LevelUpTab);
        _source.Access = AccessFor(Viewer);

        var step = await model.OnLiveAsync(Members);

        step.Should().Be(Stay);
        model.CanEdit.Should().BeFalse();
        model.CanSeeSheets.Should().BeFalse();
        model.Tab.Should().Be(HeroPageModel.SheetTab);
        string.Join(",", model.Tabs).Should().Be("Sheet,Summary,History");
    }

    [Fact]
    public async Task Losing_the_right_to_edit_closes_the_editor_and_leads_to_the_heros_own_page()
    {
        var model = await OpenedAsync(CoDm);
        await model.SyncEditorAsync(true);
        _source.Access = AccessFor(Viewer);
        Answer(Newer());

        var step = await model.OnLiveAsync(new LiveChange(null, null));

        step.Should().Be(new HeroPageStep.OwnPage());
        model.Editing.Should().BeFalse();
        model.NoticeVisible.Should().BeFalse();
        model.Hero!.LatestSnapshot!.Id.Should().Be(2, "with the editor closed the newer sheet is simply taken");
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task An_editor_still_loading_when_the_right_to_edit_is_lost_does_not_open(bool readingTheRules, bool newVersion)
    {
        var model = await OpenedAsync(CoDm);
        if (newVersion) await model.SyncEditorAsync(true);
        var rules = new TaskCompletionSource<Func<string, MulticlassRules.MulticlassInfo?>>();
        var catalog = new TaskCompletionSource<IReadOnlyList<CatalogItem>>();
        if (readingTheRules) _source.ClassRules = rules.Task;
        else _source.Catalog = catalog.Task;
        var opening = newVersion ? model.LoadNewVersionAsync() : model.SyncEditorAsync(true);

        _source.Access = AccessFor(Viewer);
        var step = await model.OnLiveAsync(new LiveChange(null, null));
        rules.SetResult(_ => null);
        catalog.SetResult([]);
        await opening;

        step.Should().Be(new HeroPageStep.OwnPage());
        model.Editing.Should().BeFalse();
        model.EditBase.Should().BeNull();
        model.Editor.Opening.Should().BeFalse();
    }

    [Fact]
    public async Task An_editor_left_while_it_is_still_loading_does_not_open()
    {
        var model = await OpenedAsync(Owner);
        var catalog = new TaskCompletionSource<IReadOnlyList<CatalogItem>>();
        _source.Catalog = catalog.Task;
        var opening = model.SyncEditorAsync(true);

        await model.SyncEditorAsync(false);
        catalog.SetResult([]);
        await opening;

        model.Editing.Should().BeFalse();
    }

    [Fact]
    public async Task A_reader_who_may_not_open_the_campaign_any_more_is_sent_to_the_list_and_listens_no_longer()
    {
        var model = await OpenedAsync(Player);
        _source.Access = null;

        var step = await model.OnLiveAsync(Members);
        _source.Calls.Clear();
        var after = await model.OnLiveAsync(Members);

        step.Should().BeOfType<HeroPageStep.GoTo>().Which.Address.Should().StartWith("/campaigns");
        after.Should().Be(Stay);
        _source.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task An_own_hero_that_returned_to_practice_with_nothing_open_leads_to_its_practice_page()
    {
        var model = await OpenedAsync(Player, heroOwner: Player);
        _source.Access = null;
        Answer(Returned(Player));

        var step = await model.OnLiveAsync(Members);

        step.Should().Be(ToPractice);
        model.LeftCampaign.Should().BeFalse();
    }

    [Fact]
    public async Task An_own_hero_that_returned_to_practice_while_being_edited_stays_and_can_be_saved()
    {
        var model = await OpenedAsync(Player, heroOwner: Player);
        await model.SyncEditorAsync(true);
        _source.Access = null;
        Answer(Returned(Player));

        var step = await model.OnLiveAsync(Members);

        step.Should().Be(Stay);
        model.LeftCampaign.Should().BeTrue();
        model.Editing.Should().BeTrue();
        model.CanEdit.Should().BeTrue();
        model.OwnerButtons.Should().BeTrue();
        model.Hero!.CampaignId.Should().BeNull();
        model.CampaignName.Should().BeEmpty();
        await _source.Campaigns.Received(1).MovableTargetsAsync(Player, DndVersion.Edition2014, Arg.Any<CancellationToken>());

        await model.SyncEditorAsync(false);
        model.LeftCampaign.Should().BeFalse();
    }

    [Fact]
    public async Task A_hero_that_returned_to_practice_under_an_open_level_plan_goes_there_when_the_planner_closes()
    {
        var model = await OpenedAsync(Player, heroOwner: Player);
        await model.ChangeTabAsync(HeroPageModel.LevelUpTab);
        _panels.PlanOpen = true;
        _source.Access = null;
        Answer(Returned(Player));

        var step = await model.OnLiveAsync(Members);

        step.Should().Be(Stay);
        model.LeftCampaign.Should().BeTrue();

        (await model.ChangeTabAsync(HeroPageModel.SheetTab)).Should().Be(ToPractice);
    }

    [Fact]
    public async Task A_newer_version_during_an_edit_raises_the_notice_and_keeps_what_the_edits_started_from()
    {
        var model = await OpenedAsync(Owner);
        await model.SyncEditorAsync(true);
        Answer(Newer());

        await model.OnLiveAsync(Party);

        model.NoticeVisible.Should().BeTrue();
        model.Editing.Should().BeTrue();
        model.EditBase.Should().Be(1);
        model.Hero!.LatestSnapshot!.Id.Should().Be(1);

    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task While_this_page_saves_its_own_echo_raises_no_notice(bool thePlannerSaves)
    {
        var model = await OpenedAsync(Owner);
        var held = new TaskCompletionSource();
        Task? save = null;
        if (thePlannerSaves)
        {
            await model.ChangeTabAsync(HeroPageModel.LevelUpTab);
            _panels.PlanOpen = true;
            _panels.PlanSaving = true;
        }
        else
        {
            await model.SyncEditorAsync(true);
            _source.Save = held.Task;
            save = model.SaveAsync();
        }
        Answer(Newer());

        await model.OnLiveAsync(Party);

        model.NoticeVisible.Should().BeFalse();
        model.Changes.Newest.Should().BeNull();
        model.Hero!.LatestSnapshot!.Id.Should().Be(1);
        held.SetResult();
        if (save is not null) await save;
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    public async Task A_newer_version_restarts_the_planner_only_when_no_plan_is_in_progress(bool planOpen, int restarts)
    {
        var model = await OpenedAsync(Owner);
        await model.ChangeTabAsync(HeroPageModel.LevelUpTab);
        _panels.PlanOpen = planOpen;
        Answer(Newer());

        await model.OnLiveAsync(Party);

        _panels.Restarts.Should().HaveCount(restarts);
        model.NoticeVisible.Should().Be(planOpen);
        model.Tab.Should().Be(HeroPageModel.LevelUpTab);
    }

    [Fact]
    public async Task A_snapshot_saved_while_the_editor_opened_raises_the_notice()
    {
        var model = await OpenedAsync(Owner);
        var catalog = new TaskCompletionSource<IReadOnlyList<CatalogItem>>();
        _source.Catalog = catalog.Task;
        var opening = model.SyncEditorAsync(true);
        Answer(Newer());
        await model.OnLiveAsync(Party); // taken by the page while the editor still copies sheet 1

        catalog.SetResult([]);
        await opening;

        model.EditBase.Should().Be(1);
        model.NoticeVisible.Should().BeTrue();
        model.Changes.Newest.Should().Be(2);
    }

    [Fact]
    public async Task A_live_read_that_answers_after_another_hero_was_opened_is_dropped()
    {
        var model = await OpenedAsync(Owner);
        OpenOtherHero();
        var late = Hold();

        var live = model.OnLiveAsync(Members);
        await model.OpenAsync(OtherHeroId, Ct);
        late.SetResult(Returned(Owner));

        (await live).Should().Be(Stay);
        model.Hero!.Id.Should().Be(OtherHeroId);
        model.LeftCampaign.Should().BeFalse();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task After_the_page_was_left_nothing_navigates(bool beforeTheChange)
    {
        var model = await OpenedAsync(Player, heroOwner: Player);
        _source.Access = null;
        var late = Hold();
        if (beforeTheChange) model.Close();

        var live = model.OnLiveAsync(Members);
        model.Close();
        late.SetResult(Returned(Player));

        (await live).Should().Be(Stay);
        model.MayNavigate.Should().BeFalse();
    }

    [Fact]
    public async Task Closing_the_planner_of_a_page_that_was_left_leads_nowhere()
    {
        var model = await OpenedAsync(Player, heroOwner: Player);
        await model.ChangeTabAsync(HeroPageModel.LevelUpTab);
        _panels.PlanOpen = true;
        _source.Access = null;
        Answer(Returned(Player));
        await model.OnLiveAsync(Members);

        model.Close();

        (await model.ChangeTabAsync(HeroPageModel.SheetTab)).Should().Be(Stay);
    }

    [Fact]
    public async Task Load_the_new_version_takes_it_and_builds_the_editor_again()
    {
        var model = await OpenedAsync(Owner);
        await model.SyncEditorAsync(true);
        Answer(Newer());
        await model.OnLiveAsync(Party);

        await model.LoadNewVersionAsync();

        model.Hero!.LatestSnapshot!.Id.Should().Be(2);
        model.Editing.Should().BeTrue();
        model.EditBase.Should().Be(2);
        model.NoticeVisible.Should().BeFalse();
        model.LoadingNew.Should().BeFalse();
    }

    [Fact]
    public async Task Load_the_new_version_on_the_level_up_tab_restarts_the_planner()
    {
        var model = await OpenedAsync(Owner);
        await model.ChangeTabAsync(HeroPageModel.LevelUpTab);
        _panels.PlanOpen = true;
        Answer(Newer());
        await model.OnLiveAsync(Party);

        await model.LoadNewVersionAsync();

        model.Editing.Should().BeFalse();
        _panels.Restarts.Should().ContainSingle();
    }

    [Fact]
    public async Task Load_the_new_version_of_a_hero_that_left_its_campaign_keeps_it_a_practice_hero()
    {
        var model = await OpenedAsync(Player, heroOwner: Player);
        await model.SyncEditorAsync(true);
        _source.Access = null;
        Answer(Returned(Player));
        await model.OnLiveAsync(Members);
        Answer(Newer(Player)); // an older read, still in the campaign

        await model.LoadNewVersionAsync();

        model.Hero!.CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task A_failed_load_of_the_new_version_keeps_the_notice_and_the_edits_and_unlocks()
    {
        var model = await OpenedAsync(Owner);
        await model.SyncEditorAsync(true);
        Answer(Newer());
        await model.OnLiveAsync(Party);
        _source.Reads[HeroId] = Task.FromException<HeroRead?>(new InvalidOperationException("down"));

        await model.LoadNewVersionAsync();

        model.LiveError.Should().Be(SafeLive.LoadNewFailedText);
        model.NoticeVisible.Should().BeTrue();
        model.Editing.Should().BeTrue();
        model.EditBase.Should().Be(1);
        model.LoadingNew.Should().BeFalse();
        _log.Entries.Should().ContainSingle();
    }

    [Fact]
    public async Task A_second_press_of_Load_the_new_version_is_ignored_while_the_first_runs()
    {
        var model = await OpenedAsync(Owner);
        await model.SyncEditorAsync(true);
        var held = Hold();

        var first = model.LoadNewVersionAsync();
        var second = model.LoadNewVersionAsync();
        second.IsCompleted.Should().BeTrue("it does not wait for a read of its own");
        model.LoadingNew.Should().BeTrue();
        held.SetResult(Newer());
        await second;
        await first;

        model.EditBase.Should().Be(2);
        _source.Calls.Should().Equal("hero");
    }

    [Fact]
    public async Task Load_the_new_version_answering_after_another_hero_was_opened_is_dropped()
    {
        var model = await OpenedAsync(Owner);
        await model.SyncEditorAsync(true);
        OpenOtherHero();
        var late = Hold();

        var load = model.LoadNewVersionAsync();
        await model.OpenAsync(OtherHeroId, Ct);
        late.SetResult(Newer());

        await load;

        model.Editing.Should().BeFalse();
        model.Hero!.Id.Should().Be(OtherHeroId);
    }
}
