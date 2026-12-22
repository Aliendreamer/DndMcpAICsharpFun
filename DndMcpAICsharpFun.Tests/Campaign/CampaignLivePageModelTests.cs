using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Members;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What the campaign page and the Game table do when a live change hands them a fresher access answer or list.</summary>
public sealed class CampaignLivePageModelTests
{
    private const long User = 7;
    private const long CampaignId = 3;
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    private readonly ICampaignDetailSource _source = Substitute.For<ICampaignDetailSource>();

    private static CampaignAccessInfo Access(
        CampaignRole? role, bool archived = false, DndVersion edition = DndVersion.Edition2024, bool admin = false) =>
        new(CampaignId, 1, role, admin, false, archived, edition, true, role is not null);

    private CampaignDetailModel Model(CampaignAccessInfo access) => new(access, _source, User);

    [Fact]
    public void A_player_who_becomes_a_viewer_keeps_the_dice_tab_but_loses_the_picker()
    {
        var table = new CampaignTableModel(Access(CampaignRole.Player));
        table.Tabs.Should().Contain([CampaignTableModel.DiceTab, CampaignTableModel.LogTab]);
        table.CanRoll.Should().BeTrue();

        table.Update(Access(CampaignRole.Viewer));

        table.ShowDice.Should().BeTrue();
        table.CanRoll.Should().BeFalse();
        table.Tabs.Should().Contain([CampaignTableModel.DiceTab, CampaignTableModel.LogTab]);
        table.CanChangeLog.Should().BeFalse();
    }

    [Theory]
    [InlineData(CampaignRole.Owner, true, false)]
    [InlineData(CampaignRole.CoDm, true, false)]
    [InlineData(CampaignRole.Player, false, true)]
    [InlineData(CampaignRole.Viewer, false, true)]
    public void Only_the_dms_get_the_tracker_and_everyone_else_the_players_panel(CampaignRole role, bool tracker, bool panel)
    {
        var table = new CampaignTableModel(Access(role));
        table.ShowFight.Should().Be(tracker);
        table.ShowPlayerFight.Should().Be(panel);
        table.HasFightArea.Should().BeTrue();
        table.Tabs[0].Should().Be(CampaignTableModel.FightTab);
    }

    [Fact]
    public void A_role_change_swaps_the_panels()
    {
        var table = new CampaignTableModel(Access(CampaignRole.Player));
        table.Update(Access(CampaignRole.CoDm));
        (table.ShowFight, table.ShowPlayerFight).Should().Be((true, false));

        table.Update(Access(CampaignRole.Viewer));
        (table.ShowFight, table.ShowPlayerFight).Should().Be((false, true));
        table.Tabs.Should().Equal(
            CampaignTableModel.FightTab, CampaignTableModel.MapTab, CampaignTableModel.DiceTab, CampaignTableModel.LogTab);
    }

    [Fact]
    public void An_archived_campaign_has_no_fight_panel_for_anyone()
    {
        var table = new CampaignTableModel(Access(CampaignRole.Player, archived: true));
        table.ShowPlayerFight.Should().BeFalse();
        table.HasFightArea.Should().BeFalse();
        table.Tabs.Should().Equal(CampaignTableModel.MapTab, CampaignTableModel.LogTab);
    }

    [Fact]
    public void An_archived_campaign_takes_the_fight_and_dice_away_from_the_table_at_once()
    {
        var table = new CampaignTableModel(Access(CampaignRole.Owner));
        table.ShowFight.Should().BeTrue();

        table.Update(Access(CampaignRole.Owner, archived: true));

        table.ShowFight.Should().BeFalse();
        table.ShowDice.Should().BeFalse();
        table.ArchivedNotice.Should().BeTrue();
        table.Tabs.Should().Equal(CampaignTableModel.MapTab, CampaignTableModel.LogTab);
    }

    [Fact]
    public void A_settings_change_made_by_another_person_updates_edition_and_the_bastions_tab()
    {
        var model = Model(Access(CampaignRole.Player, edition: DndVersion.Edition2024));
        model.Tabs.Should().Contain(CampaignDetailModel.BastionsTab);

        model.Update(Access(CampaignRole.Player, edition: DndVersion.Edition2014));

        model.Edition.Should().Be(DndVersion.Edition2014);
        model.BastionsAvailable.Should().BeFalse();
        model.Tabs.Should().NotContain(CampaignDetailModel.BastionsTab);
    }

    [Fact]
    public void A_role_change_updates_what_the_page_offers()
    {
        var model = Model(Access(CampaignRole.Player));
        model.CanWriteNotes.Should().BeTrue();
        model.CanAddHero.Should().BeTrue();

        model.Update(Access(CampaignRole.Viewer));

        model.CanWriteNotes.Should().BeFalse();
        model.CanAddHero.Should().BeFalse();
        model.CanLeave.Should().BeTrue();
    }

    [Fact]
    public void An_archived_campaign_closes_every_open_confirmation_and_hides_the_buttons()
    {
        var model = Model(Access(CampaignRole.Owner));
        model.AskRemove(9);
        model.AskAdminDelete(DateTime.UtcNow.AddYears(-2), DateTimeOffset.UtcNow);

        model.Update(Access(CampaignRole.Owner, archived: true));

        model.RemoveConfirmId.Should().BeNull();
        model.CanManageMembers.Should().BeFalse();
        model.CanEditSettings.Should().BeFalse();
        model.CanAddBastion.Should().BeFalse();
        model.ShowArchivedBanner.Should().BeTrue();
    }

    [Fact]
    public async Task A_confirmation_still_allowed_stays_open_after_an_update()
    {
        var model = Model(Access(CampaignRole.Player));
        model.AskLeave();
        model.LeaveConfirming.Should().BeTrue();

        model.Update(Access(CampaignRole.Player));
        model.LeaveConfirming.Should().BeTrue();

        // an Owner's open "make public" question survives an echo of the same access
        var owner = Model(Access(CampaignRole.Owner));
        await owner.SetPublicRequestAsync(true, Ct);
        owner.PublicConfirming.Should().BeTrue();
        owner.Update(Access(CampaignRole.Owner));
        owner.PublicConfirming.Should().BeTrue();

        owner.Update(Access(CampaignRole.Viewer));
        owner.PublicConfirming.Should().BeFalse();
    }

    [Fact]
    public async Task Losing_the_member_list_clears_it_and_the_add_hero_choices()
    {
        _source.MembersAsync(CampaignId, User, Ct).Returns([new MemberView(9, "x", CampaignRole.Player, MembershipStatus.Accepted)]);
        var model = Model(Access(CampaignRole.Owner));
        await model.LoadMembersAsync(Ct);
        model.Members.Should().HaveCount(1);

        model.Update(Access(CampaignRole.Player));

        model.Members.Should().BeEmpty();
        model.PracticeHeroes.Should().BeEmpty();
    }

    [Fact]
    public async Task A_quiet_member_reload_keeps_the_notice_and_the_old_list_when_it_fails()
    {
        _source.InviteAsync(CampaignId, User, "x@y.z", CampaignRole.Player, Ct).Returns(InviteResult.Invited);
        _source.MembersAsync(CampaignId, User, Ct).Returns([new MemberView(9, "x", CampaignRole.Player, MembershipStatus.Invited)]);
        var model = Model(Access(CampaignRole.Owner));
        await model.InviteAsync("x@y.z", CampaignRole.Player, Ct);
        model.Notice.Should().Be("Invite sent.");

        await model.LoadMembersAsync(Ct, quiet: true);
        model.Notice.Should().Be("Invite sent.");
        model.NoticeIsInfo.Should().BeTrue();

        _source.MembersAsync(CampaignId, User, Ct).Returns<IReadOnlyList<MemberView>>(_ => throw new InvalidOperationException("db down"));
        await model.LoadMembersAsync(Ct, quiet: true);
        model.Notice.Should().Be("Invite sent.");
        model.Members.Should().HaveCount(1);
    }

    [Fact]
    public async Task An_older_member_read_never_overwrites_a_newer_one()
    {
        var older = new TaskCompletionSource<IReadOnlyList<MemberView>>();
        var newer = new TaskCompletionSource<IReadOnlyList<MemberView>>();
        _source.MembersAsync(CampaignId, User, Ct).Returns(older.Task, newer.Task);
        var model = Model(Access(CampaignRole.Owner));

        var first = model.LoadMembersAsync(Ct, quiet: true);
        var second = model.LoadMembersAsync(Ct, quiet: true);
        newer.SetResult([new MemberView(1, "new", CampaignRole.Player, MembershipStatus.Accepted)]);
        await second;
        older.SetResult([new MemberView(2, "old", CampaignRole.Player, MembershipStatus.Accepted)]);
        await first;

        model.Members.Should().ContainSingle().Which.Username.Should().Be("new");
    }

    [Fact]
    public void The_note_being_edited_stays_in_the_list_when_it_was_deleted_elsewhere()
    {
        var editing = new Note { Id = 5, Title = "mine" };
        var fresh = new List<Note> { new() { Id = 6, Title = "other" } };

        var kept = CampaignDetailModel.KeepEditedNote(fresh, editing);

        kept.Select(n => n.Id).Should().Equal(6, 5);
    }

    [Fact]
    public void The_note_being_edited_is_not_added_twice_and_nothing_is_added_when_none_is_edited()
    {
        var editing = new Note { Id = 5 };
        var fresh = new List<Note> { new() { Id = 5, Title = "newer" }, new() { Id = 6 } };

        CampaignDetailModel.KeepEditedNote(fresh, editing).Select(n => n.Id).Should().Equal(5, 6);
        CampaignDetailModel.KeepEditedNote(fresh, null).Select(n => n.Id).Should().Equal(5, 6);
    }

    [Fact]
    public void A_note_that_could_not_be_saved_has_one_sentence_for_it()
    {
        CampaignDetailModel.NoteGoneText.Should().Be("That note was removed or changed, so it couldn't be saved.");
    }
}
