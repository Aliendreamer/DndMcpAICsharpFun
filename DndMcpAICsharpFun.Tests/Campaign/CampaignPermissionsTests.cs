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
    public void Viewer_reads_only_everyone_notes()
    {
        var v = As(CampaignRole.Viewer);

        CampaignPermissions.CanReadNote(v, NoteVisibility.Everyone, RowOwner.OtherMember).Should().BeTrue();
        CampaignPermissions.CanReadNote(v, NoteVisibility.Dms, RowOwner.OtherMember).Should().BeFalse();
        CampaignPermissions.CanReadNote(v, NoteVisibility.Private, RowOwner.OtherMember).Should().BeFalse();
    }

    [Fact]
    public void Owner_cannot_read_codm_private_note()
    {
        CampaignPermissions.CanReadNote(As(CampaignRole.Owner), NoteVisibility.Private, RowOwner.OtherMember).Should().BeFalse();
        CampaignPermissions.CanReadNote(As(CampaignRole.Owner), NoteVisibility.Dms, RowOwner.OtherMember).Should().BeTrue();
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

        CampaignPermissions.CanReadNote(Admin, NoteVisibility.Dms, RowOwner.OtherMember).Should().BeTrue();
        CampaignPermissions.CanReadNote(Admin, NoteVisibility.Private, RowOwner.OtherMember).Should().BeFalse();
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
}