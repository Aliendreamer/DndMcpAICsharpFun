using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class CampaignPermissionsTests
{
    private static CampaignViewer As(CampaignRole role) => new(role, false);
    private static readonly CampaignViewer Admin = new(null, true);

    [Fact]
    public void CoDm_changes_owner_party_hero_but_not_other_player_hero()
    {
        var v = As(CampaignRole.CoDm);

        CampaignPermissions.Allows(v, CampaignTable.Heroes, CampaignAction.Change, RowOwner.CampaignOwner, false).Should().BeTrue();
        CampaignPermissions.Allows(v, CampaignTable.Heroes, CampaignAction.Change, RowOwner.OtherMember, false).Should().BeFalse();
    }

    [Fact]
    public void Player_cannot_read_combats()
    {
        CampaignPermissions.Allows(As(CampaignRole.Player), CampaignTable.Combats, CampaignAction.Read, RowOwner.CampaignOwner, false)
            .Should().BeFalse();
    }

    [Fact]
    public void Nobody_reads_another_members_note_and_a_viewer_reads_none()
    {
        foreach (var role in new[] { CampaignRole.Owner, CampaignRole.CoDm, CampaignRole.Player, CampaignRole.Viewer })
            CampaignPermissions.CanReadNote(As(role), RowOwner.OtherMember).Should().BeFalse($"{role} other's note");
        CampaignPermissions.CanReadNote(As(CampaignRole.Viewer), RowOwner.Self).Should().BeFalse();
        foreach (var role in new[] { CampaignRole.Owner, CampaignRole.CoDm, CampaignRole.Player })
            CampaignPermissions.CanReadNote(As(role), RowOwner.Self).Should().BeTrue($"{role} own note");
    }

    [Fact]
    public void Archived_blocks_every_write_but_leave()
    {
        foreach (var role in Enum.GetValues<CampaignRole>())
            foreach (var table in Enum.GetValues<CampaignTable>())
                foreach (var action in new[] { CampaignAction.Create, CampaignAction.Change, CampaignAction.Remove })
                    foreach (var row in Enum.GetValues<RowOwner>())
                    {
                        var leaves = table == CampaignTable.Members && action == CampaignAction.Remove
                                     && row == RowOwner.Self && role != CampaignRole.Owner;
                        // Creating one's own campaign is not scoped to an existing one.
                        if (table == CampaignTable.Campaign && action == CampaignAction.Create) continue;

                        CampaignPermissions.Allows(As(role), table, action, row, archived: true)
                            .Should().Be(leaves, $"{role} {table} {action} {row} while archived");
                    }

        CampaignPermissions.CanWriteNote(As(CampaignRole.Owner), RowOwner.Self, archived: true).Should().BeFalse();
        CampaignPermissions.CanAddLogEntry(As(CampaignRole.Owner), CampaignLogKind.Roll, false, RowOwner.Self, archived: true).Should().BeFalse();
        CampaignPermissions.CanChangeLogEntry(As(CampaignRole.Owner), archived: true).Should().BeFalse();
    }

    [Fact]
    public void Admin_reads_all_writes_nothing()
    {
        foreach (var table in Enum.GetValues<CampaignTable>())
            foreach (var row in Enum.GetValues<RowOwner>())
            {
                // A non-member admin has no rows of their own.
                if (row == RowOwner.Self) continue;
                CampaignPermissions.Allows(Admin, table, CampaignAction.Read, row, false).Should().BeTrue($"{table} {row}");
                if (table == CampaignTable.Campaign) continue;
                foreach (var action in new[] { CampaignAction.Create, CampaignAction.Change, CampaignAction.Remove })
                    CampaignPermissions.Allows(Admin, table, action, row, false).Should().BeFalse($"{table} {action} {row}");
            }

        CampaignPermissions.CanReadNote(Admin, RowOwner.OtherMember).Should().BeFalse();
        CampaignPermissions.CanReadLogEntry(Admin, hidden: true).Should().BeTrue();
        CampaignPermissions.CanWriteNote(Admin, RowOwner.Self, false).Should().BeFalse();
        CampaignPermissions.CanAddLogEntry(Admin, CampaignLogKind.Roll, false, RowOwner.Self, false).Should().BeFalse();
    }

    [Fact]
    public void Player_adds_only_own_unhidden_roll()
    {
        var v = As(CampaignRole.Player);

        CampaignPermissions.CanAddLogEntry(v, CampaignLogKind.Roll, false, RowOwner.Self, false).Should().BeTrue();
        CampaignPermissions.CanAddLogEntry(v, CampaignLogKind.Roll, true, RowOwner.Self, false).Should().BeFalse();
        CampaignPermissions.CanAddLogEntry(v, CampaignLogKind.Encounter, false, RowOwner.Self, false).Should().BeFalse();
        CampaignPermissions.CanAddLogEntry(v, CampaignLogKind.Roll, false, RowOwner.OtherMember, false).Should().BeFalse();
        CampaignPermissions.CanReadLogEntry(v, hidden: true).Should().BeFalse();
    }

    [Fact]
    public void Player_adds_an_own_unhidden_rest_as_a_roll()
    {
        var v = As(CampaignRole.Player);

        CampaignPermissions.CanAddLogEntry(v, CampaignLogKind.Rest, false, RowOwner.Self, false).Should().BeTrue();
        CampaignPermissions.CanAddLogEntry(v, CampaignLogKind.Rest, true, RowOwner.Self, false).Should().BeFalse();
        CampaignPermissions.CanAddLogEntry(v, CampaignLogKind.Rest, false, RowOwner.OtherMember, false).Should().BeFalse();
    }

    [Fact]
    public void History_is_read_by_any_role_or_admin_and_written_by_dm_of_a_live_campaign()
    {
        foreach (var role in Enum.GetValues<CampaignRole>())
            CampaignPermissions.CanReadHistory(As(role)).Should().BeTrue($"{role} reads");
        CampaignPermissions.CanReadHistory(Admin).Should().BeTrue();
        CampaignPermissions.CanReadHistory(new CampaignViewer(null, false)).Should().BeFalse();

        foreach (var role in Enum.GetValues<CampaignRole>())
        {
            var dm = role is CampaignRole.Owner or CampaignRole.CoDm;
            CampaignPermissions.CanWriteHistory(As(role), archived: false).Should().Be(dm, $"{role} writes");
            CampaignPermissions.CanWriteHistory(As(role), archived: true).Should().BeFalse($"{role} archived");
        }
        CampaignPermissions.CanWriteHistory(Admin, false).Should().BeFalse();
    }
}
