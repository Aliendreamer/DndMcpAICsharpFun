using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Members;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class CampaignDetailPageTests
{
    private const long User = 7;
    private const long CampaignId = 3;
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    private readonly ICampaignDetailSource _source = Substitute.For<ICampaignDetailSource>();

    private static CampaignAccessInfo Access(
        CampaignRole? role, bool archived = false, bool isPublic = false, bool admin = false,
        DndVersion edition = DndVersion.Edition2024) =>
        new(CampaignId, 1, role, admin, isPublic, archived, edition, true);

    private CampaignDetailModel Model(CampaignRole? role, bool archived = false, bool isPublic = false, bool admin = false) =>
        new(Access(role, archived, isPublic, admin), _source, User);

    [Fact]
    public async Task Owner_sees_members_tab_with_invite_form()
    {
        var model = Model(CampaignRole.Owner);
        model.Tabs.Should().Contain([CampaignDetailModel.MembersTab, CampaignDetailModel.SettingsTab]);
        model.CanManageMembers.Should().BeTrue();

        _source.InviteAsync(CampaignId, User, "a@b.c", CampaignRole.Player, Ct).Returns(InviteResult.TooManyAttempts);
        await model.InviteAsync("a@b.c", CampaignRole.Player, Ct);
        model.Notice.Should().Be(CampaignMemberService.Describe(InviteResult.TooManyAttempts));
        await _source.DidNotReceive().MembersAsync(Arg.Any<long>(), Arg.Any<long>(), Arg.Any<CancellationToken>());

        _source.InviteAsync(CampaignId, User, "x@y.z", CampaignRole.CoDm, Ct).Returns(InviteResult.Invited);
        _source.MembersAsync(CampaignId, User, Ct).Returns([new MemberView(9, "x", CampaignRole.CoDm, MembershipStatus.Invited)]);
        await model.InviteAsync("x@y.z", CampaignRole.CoDm, Ct);
        model.Notice.Should().Be("Invite sent.");
        model.Members.Should().HaveCount(1);
    }

    [Fact]
    public async Task CoDm_sees_members_read_only()
    {
        var model = Model(CampaignRole.CoDm);
        model.Tabs.Should().Contain(CampaignDetailModel.MembersTab).And.NotContain(CampaignDetailModel.SettingsTab);
        model.CanManageMembers.Should().BeFalse();

        await model.InviteAsync("a@b.c", CampaignRole.Player, Ct);
        await model.RemoveAsync(5, Ct);
        await _source.DidNotReceiveWithAnyArgs().InviteAsync(default, default, default!, default, Ct);
        await _source.DidNotReceiveWithAnyArgs().RemoveAsync(default, default, default, Ct);
    }

    [Fact]
    public void Player_has_no_members_or_settings_tab()
    {
        foreach (var role in new[] { CampaignRole.Player, CampaignRole.Viewer })
            Model(role).Tabs.Should().NotContain([CampaignDetailModel.MembersTab, CampaignDetailModel.SettingsTab]);
        Model(null).Tabs.Should().NotContain(CampaignDetailModel.MembersTab);
        Model(CampaignRole.Player).CanLeave.Should().BeTrue();
        Model(CampaignRole.Owner).CanLeave.Should().BeFalse();
    }

    [Fact]
    public void Viewer_sees_no_write_buttons()
    {
        var model = Model(CampaignRole.Viewer, isPublic: true);
        model.CanAddHero.Should().BeFalse();
        model.CanAddBastion.Should().BeFalse();
        model.CanWriteNotes.Should().BeFalse();
        model.CanManageMembers.Should().BeFalse();
        model.CanEditSettings.Should().BeFalse();
        model.PublicNotice.Should().Be("This campaign is public.");
        Model(null, isPublic: true).PublicNotice.Should().BeNull();
    }

    [Fact]
    public void Archived_shows_banner_and_no_writes()
    {
        var model = Model(CampaignRole.Owner, archived: true);
        model.ShowArchivedBanner.Should().BeTrue();
        CampaignDetailModel.ArchivedBanner.Should().Be("Archived — its DM's account was removed.");
        model.CanAddHero.Should().BeFalse();
        model.CanAddBastion.Should().BeFalse();
        model.CanWriteNotes.Should().BeFalse();
        model.CanManageMembers.Should().BeFalse();
        model.CanEditSettings.Should().BeFalse();
        Model(CampaignRole.Player, archived: true).CanLeave.Should().BeTrue();
    }

    [Fact]
    public void Note_editor_has_three_visibilities_defaulting_by_role()
    {
        CampaignDetailModel.NoteVisibilities.Select(CampaignDetailModel.VisibilityLabel)
            .Should().Equal("Private", "DMs", "Everyone");
        Model(CampaignRole.Owner).DefaultNoteVisibility.Should().Be(NoteVisibility.Dms);
        Model(CampaignRole.CoDm).DefaultNoteVisibility.Should().Be(NoteVisibility.Dms);
        Model(CampaignRole.Player).DefaultNoteVisibility.Should().Be(NoteVisibility.Private);
    }

    [Fact]
    public void Table_page_player_sees_dice_and_log_only()
    {
        new CampaignTableModel(Access(CampaignRole.Player)).Tabs.Should().Equal("Dice", "Log");
        new CampaignTableModel(Access(CampaignRole.Viewer)).Tabs.Should().Equal("Log");
        new CampaignTableModel(Access(CampaignRole.CoDm)).Tabs.Should().Equal("Fight", "Dice", "Encounter", "Log");
        new CampaignTableModel(Access(CampaignRole.Owner)).CanChangeLog.Should().BeTrue();
        new CampaignTableModel(Access(CampaignRole.Player)).CanChangeLog.Should().BeFalse();
    }

    [Fact]
    public async Task Move_list_offers_member_campaigns_of_same_edition()
    {
        _source.MovableTargetsAsync(User, DndVersion.Edition2014, Ct)
            .Returns([new CampaignSummary(4, 1, "Old", "", DateTime.UnixEpoch, 0)]);
        var picker = new HeroMovePicker(_source, User, DndVersion.Edition2014);
        await picker.LoadAsync(Ct);
        picker.Targets.Select(t => t.Id).Should().Equal(4);

        picker.SelectedId = 4;
        _source.MoveHeroInAsync(11, 4, User, Ct).Returns(MoveResult.EditionMismatch);
        (await picker.MoveAsync(11, Ct)).Should().BeFalse();
        picker.Notice.Should().Be("That campaign is for a different edition.");
    }

    [Fact]
    public async Task Add_hero_lists_own_practice_heroes_and_moves_the_pick_in()
    {
        var model = Model(CampaignRole.Player);
        _source.PracticeHeroesAsync(User, DndVersion.Edition2024, Ct)
            .Returns([new Hero(11, null, "Mira", DateTime.UnixEpoch)]);
        await model.LoadPracticeHeroesAsync(Ct);
        model.PracticeHeroes.Select(h => h.Name).Should().Equal("Mira");
        model.CreateHeroHref.Should().Be("/heroes/new?campaign=3");

        _source.MoveHeroInAsync(11, CampaignId, User, Ct).Returns(MoveResult.Moved);
        (await model.AddHeroAsync(11, Ct)).Should().BeTrue();
    }

    [Fact]
    public async Task Public_switch_asks_first_and_leave_is_refused_for_the_owner()
    {
        var model = Model(CampaignRole.Owner);
        await model.SetPublicRequestAsync(true, Ct);
        model.PublicConfirming.Should().BeTrue();
        CampaignDetailModel.PublicConfirmText.Should()
            .Be("Everyone signed in will be able to see this campaign's party and shared notes.");
        await _source.DidNotReceiveWithAnyArgs().SetPublicAsync(default, default, default, Ct);

        _source.SetPublicAsync(CampaignId, User, true, Ct).Returns(true);
        await model.ConfirmPublicAsync(Ct);
        model.IsPublic.Should().BeTrue();
        model.PublicNotice.Should().Be("This campaign is public.");

        (await model.LeaveAsync(Ct)).Should().BeFalse();
        await _source.DidNotReceiveWithAnyArgs().LeaveAsync(default, default, Ct);
    }
}