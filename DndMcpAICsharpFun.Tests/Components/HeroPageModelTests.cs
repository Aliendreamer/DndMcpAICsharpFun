using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Live;

using Microsoft.Extensions.Logging;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The hero page's decisions, over a fake source.</summary>
public sealed class HeroPageModelTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly FakeHeroPageSource _source = new();
    private readonly FakeHeroPagePanels _panels = new();
    private readonly ListLogger _log = new();

    private HeroPageModel Model(long userId) => new(_source, _panels, userId, _log);

    [Theory]
    [InlineData(Owner, Owner, false, true, true, true, "Sheet,Summary,Level up,History")]
    [InlineData(CoDm, Owner, false, true, true, false, "Sheet,Summary,Level up,History")]
    [InlineData(Player, Owner, false, false, false, false, "Sheet,Summary,History")]
    [InlineData(Player, Player, false, true, true, true, "Sheet,Summary,Level up,History")]
    [InlineData(Viewer, Owner, false, false, false, false, "Sheet,Summary,History")]
    [InlineData(Owner, Owner, true, false, true, false, "Sheet,Summary,History")]
    public async Task A_campaign_hero_offers_what_the_readers_role_allows(
        long reader, long heroOwner, bool archived, bool edit, bool oldSheets, bool ownerButtons, string tabs)
    {
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, heroOwner, AccessFor(reader, archived)));
        var model = Model(reader);

        var step = await model.OpenAsync(HeroId, Ct);

        step.Should().Be(new HeroPageStep.Stay());
        model.CanEdit.Should().Be(edit);
        model.CanSeeSheets.Should().Be(oldSheets);
        model.OwnerButtons.Should().Be(ownerButtons);
        string.Join(",", model.Tabs).Should().Be(tabs);
        model.CampaignName.Should().Be("World");
    }

    [Fact]
    public async Task A_practice_hero_is_its_owners_to_edit_and_lists_campaigns_to_move_into()
    {
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Practice(HeroId, Owner));
        _source.Campaigns.MovableTargetsAsync(Owner, DndVersion.Edition2024, Arg.Any<CancellationToken>())
            .Returns([new CampaignSummary(CampaignId, Owner, "World", "", DateTime.UnixEpoch, 0)]);
        var model = Model(Owner);

        await model.OpenAsync(HeroId, Ct);

        model.CanEdit.Should().BeTrue();
        model.CanSeeSheets.Should().BeTrue();
        model.OwnerButtons.Should().BeTrue();
        model.Picker.Targets.Should().ContainSingle().Which.Name.Should().Be("World");
    }

    [Fact]
    public async Task A_failed_list_of_campaigns_to_move_into_is_logged_and_the_hero_is_still_shown()
    {
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Practice(HeroId, Owner));
        var failure = new InvalidOperationException("down");
        _source.Campaigns.MovableTargetsAsync(Owner, DndVersion.Edition2024, Arg.Any<CancellationToken>())
            .ThrowsAsync(failure);
        var model = Model(Owner);

        await model.OpenAsync(HeroId, Ct);

        model.Hero!.Id.Should().Be(HeroId);
        model.Picker.Targets.Should().BeEmpty();
        _log.Entries.Should().ContainSingle(e => e.Level == LogLevel.Warning && e.Error == failure)
            .Which.Text.Should().Contain(HeroId.ToString());
    }

    [Fact]
    public async Task A_hero_that_is_not_found_is_said_so()
    {
        var model = Model(Owner);

        var step = await model.OpenAsync(HeroId, Ct);

        step.Should().Be(new HeroPageStep.Stay());
        model.NotFound.Should().BeTrue();
        model.Hero.Should().BeNull();
    }

    [Fact]
    public async Task A_campaign_the_reader_cannot_open_leads_to_the_campaign_list()
    {
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, null, campaignName: null));
        var model = Model(Viewer);

        var step = await model.OpenAsync(HeroId, Ct);

        step.Should().Be(new HeroPageStep.GoTo("/campaigns"));
        model.Hero.Should().BeNull();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_hero_that_answers_after_another_was_opened_is_dropped(bool canOpenItsCampaign)
    {
        var late = new TaskCompletionSource<HeroRead?>();
        _source.Reads[HeroId] = late.Task;
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, AccessFor(Owner)));
        var model = Model(Owner);

        var first = model.OpenAsync(HeroId, Ct);
        await model.OpenAsync(OtherHeroId, Ct);
        late.SetResult(Read(HeroId, Owner, AccessFor(Owner), canOpenItsCampaign ? "Old world" : null));

        (await first).Should().Be(new HeroPageStep.Stay());
        model.Hero!.Id.Should().Be(OtherHeroId);
        model.CampaignName.Should().Be("World");
        model.Shows(HeroId).Should().BeFalse();
    }

    [Fact]
    public async Task A_read_that_started_before_another_hero_was_opened_is_not_taken()
    {
        var model = Model(Owner);
        await model.OpenAsync(HeroId, Ct);
        var ticket = model.BeginRead();

        await model.OpenAsync(OtherHeroId, Ct);

        model.Accept(ticket).Should().BeFalse();
    }

    [Fact]
    public async Task An_older_read_of_the_hero_is_not_taken_after_a_newer_one()
    {
        var model = Model(Owner);
        await model.OpenAsync(HeroId, Ct);
        var older = model.BeginRead();
        var newer = model.BeginRead();

        model.Accept(newer).Should().BeTrue();
        model.Accept(older).Should().BeFalse();
    }

    [Theory]
    [InlineData(Owner, "Sheet,Summary,Level up,History")]
    [InlineData(Viewer, "Sheet,History")]
    public async Task A_hero_with_no_saved_sheet_has_no_summary_or_level_up(long reader, string tabsWithSheet)
    {
        var read = Read(HeroId, Owner, AccessFor(reader));
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(read with { Hero = read.Hero with { LatestSnapshot = null } });
        var model = Model(reader);

        await model.OpenAsync(HeroId, Ct);

        string.Join(",", model.Tabs).Should().Be("Sheet,History", "whatever {0} shows with a sheet", tabsWithSheet);
    }

    [Fact]
    public async Task An_old_sheet_is_shown_on_the_sheet_tab_until_the_reader_goes_back()
    {
        var model = await OpenedAsync(Owner);
        _source.OldSheets[1] = Task.FromResult<HeroSnapshot?>(OldSheet(1));
        await model.ChangeTabAsync(HeroPageModel.HistoryTab);

        await model.ViewSnapshotAsync(1);

        model.ViewingSnapshot!.Id.Should().Be(1);
        model.Tab.Should().Be(HeroPageModel.SheetTab);
        model.ClearSnapshot();
        model.ViewingSnapshot.Should().BeNull();
    }

    [Fact]
    public async Task An_old_sheet_that_arrives_after_another_hero_was_opened_is_dropped()
    {
        var late = new TaskCompletionSource<HeroSnapshot?>();
        _source.OldSheets[1] = late.Task;
        var model = await OpenedAsync(Owner);
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, AccessFor(Owner)));

        var asked = model.ViewSnapshotAsync(1);
        await model.OpenAsync(OtherHeroId, Ct);
        await model.ChangeTabAsync(HeroPageModel.HistoryTab);
        late.SetResult(OldSheet(1));
        await asked;

        model.ViewingSnapshot.Should().BeNull();
        model.Tab.Should().Be(HeroPageModel.HistoryTab);
    }

    [Fact]
    public async Task Of_two_old_sheets_the_one_asked_for_last_is_shown()
    {
        var late = new TaskCompletionSource<HeroSnapshot?>();
        _source.OldSheets[1] = late.Task;
        _source.OldSheets[2] = Task.FromResult<HeroSnapshot?>(OldSheet(2));
        var model = await OpenedAsync(Owner);

        var first = model.ViewSnapshotAsync(1);
        await model.ViewSnapshotAsync(2);
        late.SetResult(OldSheet(1));
        await first;

        model.ViewingSnapshot!.Id.Should().Be(2);
    }

    [Fact]
    public async Task An_open_old_sheet_closes_when_the_role_is_lost_and_a_late_one_does_not_open()
    {
        var late = new TaskCompletionSource<HeroSnapshot?>();
        _source.OldSheets[1] = Task.FromResult<HeroSnapshot?>(OldSheet(1));
        _source.OldSheets[2] = late.Task;
        var model = await OpenedAsync(CoDm);
        await model.ViewSnapshotAsync(1);
        var asked = model.ViewSnapshotAsync(2);

        _source.Access = AccessFor(Viewer);
        await model.OnLiveAsync(new LiveChange(CampaignPart.Members, null));
        model.ViewingSnapshot.Should().BeNull();
        late.SetResult(OldSheet(2));
        await asked;

        model.ViewingSnapshot.Should().BeNull();
    }

    private async Task<HeroPageModel> OpenedAsync(long reader)
    {
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(reader)));
        var model = Model(reader);
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    private static HeroSnapshot OldSheet(long id) => Sheet(id);
}
