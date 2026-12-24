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
        DndVersion edition = DndVersion.Edition2024, bool? member = null) =>
        new(CampaignId, 1, role, admin, isPublic, archived, edition, true, member ?? role is not null);

    private CampaignDetailModel Model(
        CampaignRole? role, bool archived = false, bool isPublic = false, bool admin = false, bool? member = null) =>
        new(Access(role, archived, isPublic, admin, member: member), _source, User);

    [Fact]
    public void Public_watcher_is_no_member_a_viewer_member_is()
    {
        var watcher = Model(CampaignRole.Viewer, isPublic: true, member: false);
        watcher.CanLeave.Should().BeFalse();
        watcher.PublicNotice.Should().BeNull();
        var viewer = Model(CampaignRole.Viewer, isPublic: true, member: true);
        viewer.CanLeave.Should().BeTrue();
        viewer.PublicNotice.Should().NotBeNull();
    }

    [Fact]
    public void Tabs_run_party_history_notes_and_the_notes_tab_is_for_writers_only()
    {
        Model(CampaignRole.Owner).Tabs.Take(4).Should().Equal(
            CampaignDetailModel.PartyTab, CampaignDetailModel.SessionsTab, CampaignDetailModel.HistoryTab,
            CampaignDetailModel.NotesTab);
        Model(CampaignRole.Player).Tabs.Should().Contain(CampaignDetailModel.NotesTab);
        Model(CampaignRole.Viewer).Tabs.Should().Contain(CampaignDetailModel.HistoryTab).And.NotContain(CampaignDetailModel.NotesTab);
        Model(CampaignRole.Owner).Tabs.Should().ContainInConsecutiveOrder(CampaignDetailModel.MapsTab, CampaignDetailModel.EncountersTab);
        Model(CampaignRole.CoDm).Tabs.Should().Contain(CampaignDetailModel.EncountersTab);
        foreach (var other in new CampaignRole?[] { CampaignRole.Player, CampaignRole.Viewer, null })
            Model(other).Tabs.Should().NotContain(CampaignDetailModel.EncountersTab);
        Model(null, admin: true).Tabs.Should().NotContain(CampaignDetailModel.EncountersTab);
        Model(CampaignRole.Viewer, isPublic: true, member: false).Tabs.Should().NotContain(CampaignDetailModel.NotesTab);
        Model(null, admin: true).Tabs.Should().Contain(CampaignDetailModel.HistoryTab).And.NotContain(CampaignDetailModel.NotesTab);
    }

    [Fact]
    public void History_is_written_by_owner_and_co_dm_of_a_live_campaign_only()
    {
        Model(CampaignRole.Owner).CanWriteHistory.Should().BeTrue();
        Model(CampaignRole.CoDm).CanWriteHistory.Should().BeTrue();
        Model(CampaignRole.Player).CanWriteHistory.Should().BeFalse();
        Model(CampaignRole.Viewer).CanWriteHistory.Should().BeFalse();
        Model(null, admin: true).CanWriteHistory.Should().BeFalse();
        Model(CampaignRole.Owner, archived: true).CanWriteHistory.Should().BeFalse();
        Model(CampaignRole.Owner, archived: true).CanReadHistory.Should().BeTrue();
    }

    [Fact]
    public void Owner_only_hero_buttons_show_for_the_heros_owner_who_may_edit()
    {
        HeroPageRules.ShowOwnerOnlyButtons(7, 7, true).Should().BeTrue();
        HeroPageRules.ShowOwnerOnlyButtons(1, 7, true).Should().BeFalse(); // a Co-DM on the Owner's hero
        HeroPageRules.ShowOwnerOnlyButtons(7, 7, false).Should().BeFalse(); // not loaded, archived or Viewer
    }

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
    public void Table_page_everyone_sees_the_dice_tab_and_only_roles_that_roll_get_a_picker()
    {
        new CampaignTableModel(Access(CampaignRole.Player)).Tabs.Should().Equal("Fight", "Map", "Dice", "Hero", "Log");
        new CampaignTableModel(Access(CampaignRole.Viewer)).Tabs.Should().Equal("Fight", "Map", "Dice", "Log");
        new CampaignTableModel(Access(CampaignRole.Viewer)).CanRoll.Should().BeFalse();
        new CampaignTableModel(Access(CampaignRole.Player)).CanRoll.Should().BeTrue();
        new CampaignTableModel(Access(CampaignRole.CoDm)).CanRoll.Should().BeTrue();
        new CampaignTableModel(Access(CampaignRole.CoDm)).Tabs.Should().Equal("Fight", "Map", "Dice", "Hero", "Log");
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

    private const long OwnerId = 1;

    [Fact]
    public void Bastion_turns_are_for_the_owner_of_a_practice_bastion()
    {
        BastionPageRules.CanTakeTurns(User, User, null).Should().BeTrue();
        BastionPageRules.CanTakeTurns(99, User, null).Should().BeFalse();
    }

    [Fact]
    public void Bastion_turns_follow_role_and_archive_in_a_campaign()
    {
        // Viewer, even on a Bastion of their own, and a Player on another player's Bastion: no actions.
        BastionPageRules.CanTakeTurns(User, User, Access(CampaignRole.Viewer)).Should().BeFalse();
        BastionPageRules.CanTakeTurns(99, User, Access(CampaignRole.Player)).Should().BeFalse();
        BastionPageRules.CanTakeTurns(OwnerId, User, Access(CampaignRole.Player)).Should().BeFalse();
        // A Player on their own Bastion, a Co-DM on anyone's: yes.
        BastionPageRules.CanTakeTurns(User, User, Access(CampaignRole.Player)).Should().BeTrue();
        BastionPageRules.CanTakeTurns(99, User, Access(CampaignRole.CoDm)).Should().BeTrue();
        BastionPageRules.CanTakeTurns(99, OwnerId, Access(CampaignRole.Owner)).Should().BeTrue();
        // Archived: nobody.
        BastionPageRules.CanTakeTurns(User, User, Access(CampaignRole.Player, archived: true)).Should().BeFalse();
        BastionPageRules.CanTakeTurns(99, User, Access(CampaignRole.CoDm, archived: true)).Should().BeFalse();
    }

    [Fact]
    public void Bastion_edit_and_delete_are_for_the_owner_and_not_when_archived()
    {
        BastionPageRules.CanEditPlan(User, User, null).Should().BeTrue();
        BastionPageRules.CanEditPlan(User, User, Access(CampaignRole.Player)).Should().BeTrue();
        BastionPageRules.CanEditPlan(User, User, Access(CampaignRole.Player, archived: true)).Should().BeFalse();
        BastionPageRules.CanEditPlan(99, User, Access(CampaignRole.CoDm)).Should().BeFalse();
    }

    [Fact]
    public void Archived_campaign_table_has_no_dice_tab()
    {
        new CampaignTableModel(Access(CampaignRole.Owner, archived: true)).Tabs.Should().Equal("Map", "Log");
        new CampaignTableModel(Access(CampaignRole.CoDm, archived: true)).Tabs.Should().Equal("Map", "Log");
        new CampaignTableModel(Access(null, archived: true, admin: true)).Tabs.Should().Equal("Map", "Log");
        new CampaignTableModel(Access(CampaignRole.Player, archived: true)).Tabs.Should().Equal("Map", "Log");
        new CampaignTableModel(Access(CampaignRole.Player, archived: true)).ShowDice.Should().BeFalse();
    }

    [Fact]
    public void Join_failed_notice_reads_from_its_query_flag()
    {
        HeroNotices.TextFor(HeroNotices.JoinFailedKey)
            .Should().Be("Your hero was saved as a practice hero; it couldn't join the campaign.");
        HeroNotices.TextFor(null).Should().BeNull();
    }

    [Fact]
    public async Task Cancelling_the_public_confirm_redraws_the_switch_and_a_success_notice_is_not_an_error()
    {
        var model = Model(CampaignRole.Owner);
        var before = model.PublicRevision;
        await model.SetPublicRequestAsync(true, Ct);
        model.CancelPublic();
        model.PublicConfirming.Should().BeFalse();
        model.PublicRevision.Should().BeGreaterThan(before);

        _source.InviteAsync(CampaignId, User, "a@b.c", CampaignRole.Player, Ct).Returns(InviteResult.Invited);
        await model.InviteAsync("a@b.c", CampaignRole.Player, Ct);
        model.NoticeIsInfo.Should().BeTrue();
        _source.InviteAsync(CampaignId, User, "z@b.c", CampaignRole.Player, Ct).Returns(InviteResult.NoSuchAccount);
        await model.InviteAsync("z@b.c", CampaignRole.Player, Ct);
        model.NoticeIsInfo.Should().BeFalse();
    }

    [Fact]
    public async Task A_failing_page_action_becomes_a_short_notice()
    {
        var model = Model(CampaignRole.Owner);
        await model.GuardAsync("save note", () => throw new InvalidOperationException("boom"));
        model.Notice.Should().Be(CampaignDetailModel.FailureNotice);
        model.NoticeIsInfo.Should().BeFalse();
    }

    [Fact]
    public async Task The_next_page_action_clears_the_old_error()
    {
        var model = Model(CampaignRole.Owner);
        await model.GuardAsync("save note", () => throw new InvalidOperationException("boom"));

        await model.GuardAsync("save note", () => Task.CompletedTask);

        model.Notice.Should().BeNull();
    }

    [Fact]
    public async Task Public_switch_asks_first_and_leave_is_refused_for_the_owner()
    {
        var model = Model(CampaignRole.Owner);
        await model.SetPublicRequestAsync(true, Ct);
        model.PublicConfirming.Should().BeTrue();
        CampaignDetailModel.PublicConfirmText.Should()
            .Be("Everyone signed in will be able to see this campaign's party, history and the maps shown to players.");
        await _source.DidNotReceiveWithAnyArgs().SetPublicAsync(default, default, default, Ct);

        _source.SetPublicAsync(CampaignId, User, true, Ct).Returns(true);
        await model.ConfirmPublicAsync(Ct);
        model.IsPublic.Should().BeTrue();
        model.PublicNotice.Should().Be("This campaign is public.");

        (await model.LeaveAsync(Ct)).Should().BeFalse();
        await _source.DidNotReceiveWithAnyArgs().LeaveAsync(default, default, Ct);
    }
}