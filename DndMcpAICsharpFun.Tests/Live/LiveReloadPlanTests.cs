using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Features.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class LiveReloadPlanTests
{
    private static LiveChange Of(CampaignPart? part, long? id = null) => new(part, id);

    [Fact]
    public void Campaign_page_catch_up_reloads_everything()
    {
        var plan = CampaignPagePlan.For(Of(null));
        plan.Should().Be(new CampaignPagePlan(true, true, true, true, true, true, true, true, true));
    }

    [Theory]
    [InlineData(CampaignPart.Sessions, true, true)]
    [InlineData(CampaignPart.Members, true, true)]
    [InlineData(CampaignPart.History, false, true)]
    [InlineData(CampaignPart.Notes, false, true)]
    [InlineData(CampaignPart.Log, false, true)]
    [InlineData(CampaignPart.Rolls, false, true)]
    [InlineData(CampaignPart.Encounters, false, true)]
    [InlineData(CampaignPart.Combat, false, true)]
    [InlineData(CampaignPart.Maps, false, false)]
    [InlineData(CampaignPart.Party, false, false)]
    [InlineData(CampaignPart.Deleted, false, false)]
    public void Campaign_page_reads_the_sessions_and_the_open_journal_again(CampaignPart part, bool sessions, bool journal)
    {
        var plan = CampaignPagePlan.For(Of(part));
        (plan.Sessions, plan.Journal).Should().Be((sessions, journal));
    }

    [Fact]
    public void A_changed_session_reads_history_and_notes_again_too() =>
        CampaignPagePlan.For(Of(CampaignPart.Sessions)).Should()
            .Be(new CampaignPagePlan(false, false, false, false, true, false, true, true, true));

    [Fact]
    public void Table_reads_its_session_line_for_sessions_members_and_a_catch_up()
    {
        TablePlan.For(Of(CampaignPart.Sessions)).Should().Be(new TablePlan(false, false, false, false, Session: true));
        TablePlan.For(Of(CampaignPart.Members)).Session.Should().BeTrue();
        TablePlan.For(Of(null)).Session.Should().BeTrue();
        TablePlan.For(Of(CampaignPart.Log)).Session.Should().BeFalse();
    }

    [Fact]
    public void Campaign_page_reloads_history_for_a_history_change_and_a_member_change()
    {
        CampaignPagePlan.For(Of(CampaignPart.History)).Should()
            .Be(new CampaignPagePlan(false, false, false, false, false, false, true, Journal: true));
        CampaignPagePlan.For(Of(CampaignPart.Members)).History.Should().BeTrue();
        CampaignPagePlan.For(Of(CampaignPart.Notes)).History.Should().BeFalse();
    }

    [Fact]
    public void Campaign_page_reloads_only_the_part_that_changed()
    {
        CampaignPagePlan.For(Of(CampaignPart.Party)).Should().Be(new CampaignPagePlan(false, false, false, true, false, true));
        CampaignPagePlan.For(Of(CampaignPart.Notes)).Should()
            .Be(new CampaignPagePlan(false, false, false, false, true, false, Journal: true));
        CampaignPagePlan.For(Of(CampaignPart.Bastions)).Should().Be(new CampaignPagePlan(false, false, false, false, false, true));
        CampaignPagePlan.For(Of(CampaignPart.Combat)).Should()
            .Be(new CampaignPagePlan(false, false, false, true, false, false, Journal: true), "the hero cards show the fight's hit points");
        CampaignPagePlan.For(Of(CampaignPart.Maps)).Should().Be(default(CampaignPagePlan));
    }

    [Fact]
    public void Campaign_page_reads_access_first_for_members_settings_and_deleted()
    {
        CampaignPagePlan.For(Of(CampaignPart.Members)).Access.Should().BeTrue();
        CampaignPagePlan.For(Of(CampaignPart.Settings)).Should().Match<CampaignPagePlan>(p => p.Access && p.Campaign && p.Bastions);
        CampaignPagePlan.For(Of(CampaignPart.Deleted)).Should().Be(new CampaignPagePlan(true, false, false, false, false, false));
    }

    [Theory]
    [InlineData(null, true, true)]
    [InlineData(CampaignPart.Maps, false, true)]
    [InlineData(CampaignPart.Members, true, true)]
    [InlineData(CampaignPart.Settings, true, true)]
    [InlineData(CampaignPart.Deleted, true, false)]
    [InlineData(CampaignPart.Party, false, false)]
    public void Maps_page_reads_access_and_maps_again_as_the_change_asks(CampaignPart? part, bool access, bool maps) =>
        MapsPagePlan.For(Of(part)).Should().Be(new MapsPagePlan(access, maps));

    [Fact]
    public void Table_reloads_log_for_log_and_tracker_for_combat()
    {
        TablePlan.For(Of(CampaignPart.Log)).Should().Be(new TablePlan(false, false, true, false, true));
        TablePlan.For(Of(CampaignPart.Combat)).Should().Be(new TablePlan(false, false, false, true, Hero: true));
        TablePlan.For(Of(CampaignPart.Notes)).Should().Be(default(TablePlan));
        TablePlan.For(Of(null)).Should().Be(new TablePlan(true, true, true, true, true, true, true, true, true));
        TablePlan.For(Of(CampaignPart.Encounters, 4)).Should().Be(new TablePlan(false, false, false, false, false, true));
        TablePlan.For(Of(CampaignPart.Settings)).Should().Be(new TablePlan(true, true, false, false, true, false, true));
        TablePlan.For(Of(CampaignPart.Members)).Should().Be(new TablePlan(true, false, true, true, true, false, true, true, true));
        TablePlan.For(Of(CampaignPart.Deleted)).Should().Be(new TablePlan(true, false, false, false, false));
    }

    [Fact]
    public void Table_reads_the_map_again_for_maps_and_touches_nothing_else() =>
        TablePlan.For(Of(CampaignPart.Maps)).Should().Be(new TablePlan(false, false, false, false, false, false, true));

    [Fact]
    public void Table_reloads_the_dice_box_for_rolls_and_for_changes_to_heroes_and_roles()
    {
        TablePlan.For(Of(CampaignPart.Rolls, 9)).Should().Be(new TablePlan(false, false, true, false, true));
        // The Hero tab, and the fight panels that show what a hero's state says.
        TablePlan.For(Of(CampaignPart.Party)).Should().Be(new TablePlan(false, false, false, true, true, Hero: true));
        TablePlan.For(Of(CampaignPart.Rolls)).Rolls.Should().BeTrue();
        TablePlan.For(Of(CampaignPart.Log)).Rolls.Should().BeTrue();
        TablePlan.For(Of(CampaignPart.Combat)).Rolls.Should().BeFalse();
    }

    [Fact]
    public void Hero_page_reacts_to_its_own_hero_only()
    {
        HeroPagePlan.For(Of(CampaignPart.Party, 5), 5).Should().Be(new HeroPagePlan(false, true));
        HeroPagePlan.For(Of(CampaignPart.Party, 6), 5).Should().Be(default(HeroPagePlan));
        HeroPagePlan.For(Of(CampaignPart.Party), 5).Reload.Should().BeTrue();
        HeroPagePlan.For(Of(CampaignPart.Notes), 5).Should().Be(default(HeroPagePlan));
        HeroPagePlan.For(Of(CampaignPart.Log), 5).Should().Be(default(HeroPagePlan));
        // A fight starting or ending locks or unlocks the hero's hit points.
        HeroPagePlan.For(Of(CampaignPart.Combat), 5).Should().Be(new HeroPagePlan(false, false, Now: true));
        HeroPagePlan.For(Of(CampaignPart.Bastions, 9), 5).Reload.Should().BeTrue();
        HeroPagePlan.For(Of(CampaignPart.Members), 5).Should().Be(new HeroPagePlan(true, true));
        HeroPagePlan.For(Of(CampaignPart.Settings), 5).Should().Be(new HeroPagePlan(true, true));
        HeroPagePlan.For(Of(CampaignPart.Deleted), 5).Should().Be(new HeroPagePlan(true, false));
        HeroPagePlan.For(Of(null), 5).Should().Be(new HeroPagePlan(true, true));
    }

    [Fact]
    public void Bastion_page_reacts_to_its_own_bastion_or_to_one_with_no_id()
    {
        BastionPagePlan.For(Of(CampaignPart.Bastions, 7), 7).Should().Be(new BastionPagePlan(false, true));
        BastionPagePlan.For(Of(CampaignPart.Bastions, 8), 7).Should().Be(default(BastionPagePlan));
        BastionPagePlan.For(Of(CampaignPart.Bastions), 7).Reload.Should().BeTrue();
        BastionPagePlan.For(Of(CampaignPart.Notes), 7).Should().Be(default(BastionPagePlan));
        BastionPagePlan.For(Of(CampaignPart.Deleted), 7).Should().Be(new BastionPagePlan(true, false));
        BastionPagePlan.For(Of(null), 7).Should().Be(new BastionPagePlan(true, true));
        BastionPagePlan.For(Of(CampaignPart.Settings), 7).Should().Be(new BastionPagePlan(true, true));
    }

    [Theory]
    [InlineData(null, true, true)]
    [InlineData(CampaignPart.Members, true, true)]
    [InlineData(CampaignPart.Deleted, true, false)]
    [InlineData(CampaignPart.Encounters, false, true)]
    [InlineData(CampaignPart.Combat, false, false)]
    public void The_encounters_tab_reads_the_role_and_its_list(CampaignPart? part, bool access, bool encounters) =>
        EncountersTabPlan.For(Of(part)).Should().Be(new EncountersTabPlan(access, encounters));
}
