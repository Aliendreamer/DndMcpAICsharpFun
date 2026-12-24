using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Members;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class CampaignsPageTests
{
    private const long User = 7;
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    private readonly ICampaignsPageSource _source = Substitute.For<ICampaignsPageSource>();

    private static PendingInvite Invite(long id, bool isPublic = false, CampaignRole role = CampaignRole.Player) =>
        new(id, $"Camp {id}", "dm", role, isPublic, DateTime.UnixEpoch);

    private static CampaignSummary Summary(long id) => new(id, 1, $"Camp {id}", "", DateTime.UnixEpoch, 0);

    private async Task<CampaignsPageModel> LoadedAsync(
        IReadOnlyList<PendingInvite>? invites = null, IReadOnlyList<MyCampaign>? mine = null,
        IReadOnlyList<PublicCampaign>? publicRows = null)
    {
        _source.MineAsync(User, Ct).Returns(mine ?? []);
        _source.PendingAsync(User, Ct).Returns(invites ?? []);
        _source.PublicAsync(User, Arg.Any<int>(), Arg.Any<int>(), Ct).Returns(publicRows ?? []);
        var model = new CampaignsPageModel(_source, User);
        await model.LoadAsync(Ct);
        return model;
    }

    [Fact]
    public async Task Invites_tab_shows_accept_and_decline()
    {
        var model = await LoadedAsync(
            invites: [Invite(1, role: CampaignRole.CoDm)],
            mine: [new MyCampaign(Summary(9), CampaignRole.Owner)]);

        model.Counts[CampaignsPageModel.InvitesTab].Should().Be(1);
        CampaignsPageModel.InviteText(model.Invites[0]).Should().Be("dm invites you to Camp 1 as Co-DM");

        _source.RespondAsync(1, User, false, Ct).Returns(true);
        _source.PendingAsync(User, Ct).Returns([]);
        await model.DeclineAsync(1, Ct);

        await _source.Received(1).RespondAsync(1, User, false, Ct);
        model.Invites.Should().BeEmpty();
        model.Mine.Select(m => m.Campaign.Id).Should().Equal(9);
    }

    [Fact]
    public async Task Refused_invite_sets_notice_and_refreshes_invites()
    {
        var model = await LoadedAsync(invites: [Invite(1)]);
        _source.RespondAsync(1, User, true, Ct).Returns(false);
        _source.PendingAsync(User, Ct).Returns([]);

        await model.AcceptAsync(1, Ct);

        model.Notice.Should().Be(CampaignsPageModel.InviteGoneNotice);
        model.Invites.Should().BeEmpty();
    }

    [Fact]
    public async Task Failure_in_respond_sets_notice_instead_of_throwing()
    {
        var model = await LoadedAsync(invites: [Invite(1)]);
        _source.RespondAsync(1, User, true, Ct).Returns(Task.FromException<bool>(new InvalidOperationException("db down")));

        await model.AcceptAsync(1, Ct);

        model.Notice.Should().Be("Something went wrong — try again.");
    }

    [Fact]
    public async Task Delete_refused_sets_notice_and_failure_sets_notice()
    {
        var model = await LoadedAsync(mine: [new MyCampaign(Summary(1), CampaignRole.Owner)]);
        _source.DeleteAsync(1, User, Ct).Returns(false);
        await model.DeleteAsync(1, Ct);
        model.Notice.Should().Be("That campaign can't be deleted.");

        _source.DeleteAsync(1, User, Ct).Returns(Task.FromException<bool>(new InvalidOperationException("db down")));
        await model.DeleteAsync(1, Ct);
        model.Notice.Should().Be(CampaignsPageModel.FailureNotice);
    }

    [Fact]
    public async Task A_second_accept_while_one_runs_is_ignored_and_says_nothing()
    {
        var model = await LoadedAsync(invites: [Invite(1)]);
        var answer = new TaskCompletionSource<bool>();
        _source.RespondAsync(1, User, true, Ct).Returns(answer.Task, Task.FromResult(false));
        _source.PendingAsync(User, Ct).Returns([]);

        var first = model.AcceptAsync(1, Ct);
        var second = model.AcceptAsync(1, Ct);
        answer.SetResult(true);
        await Task.WhenAll(first, second);

        await _source.Received(1).RespondAsync(1, User, true, Ct);
        model.Notice.Should().BeNull();
    }

    [Fact]
    public async Task Decline_and_delete_wait_for_nothing_while_an_accept_runs()
    {
        var model = await LoadedAsync(invites: [Invite(1), Invite(2)], mine: [new MyCampaign(Summary(9), CampaignRole.Owner)]);
        var answer = new TaskCompletionSource<bool>();
        _source.RespondAsync(1, User, true, Ct).Returns(answer.Task);
        model.AskDelete(9);

        var first = model.AcceptAsync(1, Ct);
        await model.DeclineAsync(2, Ct);
        await model.DeleteAsync(9, Ct);

        await _source.DidNotReceive().RespondAsync(2, User, false, Ct);
        await _source.DidNotReceive().DeleteAsync(9, User, Ct);
        model.DeleteConfirmId.Should().Be(9, "a press that does nothing changes nothing");
        answer.SetResult(true);
        await first;

        _source.DeleteAsync(9, User, Ct).Returns(true);
        await model.DeleteAsync(9, Ct);
        await _source.Received(1).DeleteAsync(9, User, Ct);
    }

    [Fact]
    public async Task A_failed_reload_after_a_delete_shows_the_failure_and_the_next_press_runs()
    {
        var model = await LoadedAsync(mine: [new MyCampaign(Summary(1), CampaignRole.Owner)]);
        _source.DeleteAsync(1, User, Ct).Returns(true);
        _source.MineAsync(User, Ct).Returns(Task.FromException<IReadOnlyList<MyCampaign>>(new InvalidOperationException("db down")));

        await model.DeleteAsync(1, Ct);
        model.Notice.Should().Be(CampaignsPageModel.FailureNotice);

        await model.DeleteAsync(1, Ct);
        await _source.Received(2).DeleteAsync(1, User, Ct);
    }

    [Fact]
    public async Task Changing_tab_resets_pending_delete_confirmation()
    {
        var model = await LoadedAsync(mine: [new MyCampaign(Summary(1), CampaignRole.Owner)]);
        model.AskDelete(1);
        model.DeleteConfirmId.Should().Be(1);

        model.SetTab(CampaignsPageModel.InvitesTab);

        model.DeleteConfirmId.Should().BeNull();
    }

    [Fact]
    public async Task Public_invite_shows_warning()
    {
        var model = await LoadedAsync(invites: [Invite(1, isPublic: true), Invite(2)]);

        CampaignsPageModel.InviteWarning(model.Invites[0])
            .Should().Be("This campaign is public: everyone signed in can see its party, history and the maps shown to players.");
        CampaignsPageModel.InviteWarning(model.Invites[1]).Should().BeNull();
    }

    [Fact]
    public async Task A_second_next_while_a_page_loads_is_ignored()
    {
        var model = await LoadedAsync(publicRows: [.. Enumerable.Range(1, 16).Select(i => new PublicCampaign(Summary(i), false))]);
        var page = new TaskCompletionSource<IReadOnlyList<PublicCampaign>>();
        _source.PublicAsync(User, 15, 16, Ct).Returns(page.Task);

        var first = model.NextPublicPageAsync(Ct);
        var second = model.NextPublicPageAsync(Ct);
        page.SetResult([new PublicCampaign(Summary(16), false)]);
        await Task.WhenAll(first, second);

        model.PublicPage.Should().Be(1);
    }

    [Fact]
    public async Task Accept_calls_RespondAsync_true_and_moves_card()
    {
        var model = await LoadedAsync(invites: [Invite(1), Invite(2)]);
        _source.RespondAsync(1, User, true, Ct).Returns(true);
        _source.PendingAsync(User, Ct).Returns([Invite(2)]);
        _source.MineAsync(User, Ct).Returns([new MyCampaign(Summary(1), CampaignRole.Player)]);

        await model.AcceptAsync(1, Ct);

        await _source.Received(1).RespondAsync(1, User, true, Ct);
        model.Invites.Select(i => i.CampaignId).Should().Equal(2);
        model.Mine.Select(m => m.Campaign.Id).Should().Equal(1);
        model.Counts[CampaignsPageModel.InvitesTab].Should().Be(1);
    }

    [Fact]
    public async Task My_campaigns_shows_role_chip()
    {
        var model = await LoadedAsync(mine:
        [
            new MyCampaign(Summary(1), CampaignRole.Owner),
            new MyCampaign(Summary(2), CampaignRole.CoDm),
            new MyCampaign(Summary(3), CampaignRole.Viewer),
        ]);

        model.ActiveTab.Should().Be(CampaignsPageModel.ListTab);
        model.Mine.Select(m => CampaignsPageModel.RoleChip(m.Role)).Should().Equal("Owner", "Co-DM", "Viewer");
    }

    [Theory]
    [InlineData("closed", "You can no longer see that campaign.")]
    [InlineData("deleted", "That campaign was deleted.")]
    public async Task Notice_query_value_shows_its_sentence(string key, string sentence)
    {
        var model = await LoadedAsync();

        model.ApplyNotice(key);

        model.Notice.Should().Be(sentence);
    }

    [Theory]
    [InlineData("other")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Unknown_notice_query_value_shows_nothing(string? key)
    {
        var model = await LoadedAsync();

        model.ApplyNotice(key);

        model.Notice.Should().BeNull();
    }

    [Fact]
    public async Task Public_campaigns_are_in_the_one_list_page_by_page()
    {
        var sixteen = Enumerable.Range(1, 16).Select(i => new PublicCampaign(Summary(i), i == 16)).ToList();
        var model = await LoadedAsync(publicRows: sixteen);

        CampaignsPageModel.Tabs.Should().Equal("Campaigns", "Invites");
        model.ActiveTab.Should().Be(CampaignsPageModel.ListTab);
        model.Public.Should().HaveCount(15);
        model.HasNextPublicPage.Should().BeTrue();
        await _source.Received().PublicAsync(User, 0, 16, Ct);

        _source.PublicAsync(User, 15, 16, Ct).Returns([new PublicCampaign(Summary(16), true)]);
        await model.NextPublicPageAsync(Ct);

        model.Public.Select(c => c.Campaign.Id).Should().Equal(16);
        model.Public[0].IsArchived.Should().BeTrue();
        model.HasNextPublicPage.Should().BeFalse();
        model.HasPreviousPublicPage.Should().BeTrue();
    }
}