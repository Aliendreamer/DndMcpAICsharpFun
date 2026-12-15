using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class EditNoticeTests
{
    [Theory]
    [InlineData(false, false, false, LiveEditAction.Ignore)]
    [InlineData(true, false, false, LiveEditAction.Ignore)]
    [InlineData(false, true, false, LiveEditAction.Ignore)]
    [InlineData(true, true, false, LiveEditAction.Ignore)]
    [InlineData(false, true, true, LiveEditAction.Ignore)]
    [InlineData(true, true, true, LiveEditAction.Ignore)]
    [InlineData(false, false, true, LiveEditAction.Reload)]
    [InlineData(true, false, true, LiveEditAction.Notify)]
    public void Decide_covers_every_combination(bool editing, bool saving, bool changed, LiveEditAction expected) =>
        EditNotice.Decide(editing, saving, changed).Should().Be(expected);

    [Fact]
    public void OwnSaveEcho_IsIgnored()
    {
        // While the save runs, the echo of it is ignored whatever the page holds.
        EditNotice.Decide(editing: true, saving: true, changed: EditNotice.Changed(newest: 12, held: 11)).Should().Be(LiveEditAction.Ignore);

        // Once the save finished the page holds the new version, so the echo shows nothing changed.
        EditNotice.Changed(newest: 12, held: 12).Should().BeFalse();
        EditNotice.Decide(editing: true, saving: false, changed: EditNotice.Changed(12, 12)).Should().Be(LiveEditAction.Ignore);
    }

    [Fact]
    public void A_newer_version_than_the_page_holds_is_a_change_and_nothing_found_is_not()
    {
        EditNotice.Changed(newest: 13, held: 12).Should().BeTrue();
        EditNotice.Changed(newest: null, held: 12).Should().BeFalse();
        EditNotice.Changed(newest: 5, held: null).Should().BeTrue();
    }

    [Fact]
    public void The_texts_are_the_agreed_sentences()
    {
        EditNotice.HeroText.Should().Be("This hero changed while you were editing. Saving replaces the newer values.");
        EditNotice.BastionText.Should().Be("This Bastion changed while you were editing. Load the new version to save.");
        EditNotice.LoadLabel.Should().Be("Load the new version");
        EditNotice.KeepLabel.Should().Be("Keep editing");
    }

    [Fact]
    public void The_notice_shows_after_a_change_and_Keep_editing_hides_it_until_a_newer_one_arrives()
    {
        var state = new EditNoticeState();
        state.Visible.Should().BeFalse();

        state.Raise(12);
        state.Visible.Should().BeTrue();

        state.KeepEditing();
        state.Visible.Should().BeFalse();

        state.Raise(12); // the same newest version announced again
        state.Visible.Should().BeFalse();

        state.Raise(13); // another newer change
        state.Visible.Should().BeTrue();
    }

    [Fact]
    public void Loading_the_new_version_clears_the_notice_for_good()
    {
        var state = new EditNoticeState();
        state.Raise(12);
        state.KeepEditing();
        state.Clear();
        state.Visible.Should().BeFalse();

        state.Raise(12);
        state.Visible.Should().BeTrue();
    }

    private static CampaignAccessInfo Access(CampaignRole? role, bool archived = false) =>
        new(3, 1, role, false, false, archived, DndVersion.Edition2024, true, role is not null);

    [Fact]
    public void A_hero_is_editable_by_its_player_not_by_a_viewer_and_not_in_an_archived_campaign()
    {
        HeroPageRules.CanEditHero(Access(CampaignRole.Player), heroUserId: 7, viewerId: 7).Should().BeTrue();
        HeroPageRules.CanEditHero(Access(CampaignRole.Viewer), heroUserId: 7, viewerId: 7).Should().BeFalse();
        HeroPageRules.CanEditHero(Access(CampaignRole.Player, archived: true), 7, 7).Should().BeFalse();
        HeroPageRules.CanEditHero(Access(CampaignRole.Player), heroUserId: 8, viewerId: 7).Should().BeFalse();
        HeroPageRules.CanEditHero(Access(CampaignRole.CoDm), heroUserId: 1, viewerId: 7).Should().BeTrue(); // the Owner's hero
        HeroPageRules.CanEditHero(null, 7, 7).Should().BeFalse();
    }
}
