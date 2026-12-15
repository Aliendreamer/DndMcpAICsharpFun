using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class LiveAccessTests
{
    private static CampaignAccessInfo Access(CampaignRole? role, bool admin = false) =>
        new(3, 1, role, admin, false, false, DndVersion.Edition2024, true, role is not null);

    private static readonly LiveChange Members = new(CampaignPart.Members, null);
    private static readonly LiveChange Deleted = new(CampaignPart.Deleted, null);
    private static readonly LiveChange CatchUp = new(null, null);

    [Fact]
    public void Deleted_campaign_sends_the_user_to_the_deleted_notice()
    {
        LiveAccess.LeaveTarget(Access(CampaignRole.Owner), Deleted).Should().Be("/campaigns?notice=deleted");
        LiveAccess.LeaveTarget(null, Deleted).Should().Be("/campaigns?notice=deleted");
    }

    [Fact]
    public void A_campaign_no_longer_visible_sends_the_user_to_the_closed_notice()
    {
        LiveAccess.LeaveTarget(null, Members).Should().Be("/campaigns?notice=closed");
        LiveAccess.LeaveTarget(Access(null), CatchUp).Should().Be("/campaigns?notice=closed");
    }

    [Fact]
    public void A_user_who_still_sees_the_campaign_stays()
    {
        LiveAccess.LeaveTarget(Access(CampaignRole.Viewer), Members).Should().BeNull();
        LiveAccess.LeaveTarget(Access(CampaignRole.Player), CatchUp).Should().BeNull();
    }

    [Fact]
    public void An_admin_who_sees_every_campaign_is_never_sent_away()
    {
        LiveAccess.LeaveTarget(Access(null, admin: true), Members).Should().BeNull();
        LiveAccess.LeaveTarget(Access(null, admin: true), CatchUp).Should().BeNull();
    }

    [Fact]
    public void An_own_row_goes_to_its_practice_address_instead_of_the_campaign_list()
    {
        LiveAccess.LeaveTargetForRow(null, Members, ownRow: true, "/heroes/5").Should().Be("/heroes/5");
        LiveAccess.LeaveTargetForRow(null, Deleted, ownRow: true, "/heroes/5").Should().Be("/heroes/5");
        LiveAccess.LeaveTargetForRow(null, Members, ownRow: false, "/heroes/5").Should().Be("/campaigns?notice=closed");
        LiveAccess.LeaveTargetForRow(null, Deleted, ownRow: false, "/heroes/5").Should().Be("/campaigns?notice=deleted");
        LiveAccess.LeaveTargetForRow(Access(CampaignRole.Player), Members, ownRow: true, "/heroes/5").Should().BeNull();
    }
}
