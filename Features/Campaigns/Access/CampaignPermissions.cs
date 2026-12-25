using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Campaigns.Access;

public enum CampaignTable { Campaign, Members, Heroes, Bastions, BastionTurns, Combats }

public enum CampaignAction { Read, Create, Change, Remove }

/// <summary>Whose row is acted on, relative to the viewer.</summary>
public enum RowOwner { Self, CampaignOwner, OtherMember }

/// <summary>
/// Who is asking: a campaign role (<see cref="CampaignRole.Viewer"/> also stands for a public watcher; <c>null</c> for a
/// non-member of a private campaign) and whether the account holds the admin role.
/// </summary>
public sealed record CampaignViewer(CampaignRole? Role, bool IsAdmin);

/// <summary>
/// The campaign permission matrix written as code, one answer per role x table x action. It mirrors the
/// row-level security policies and is checked against the live database by <c>RlsPolicyMatrixTests</c>. Admin reads every
/// campaign (never a private note) and writes nothing; an archived campaign allows no write except a member leaving.
/// The <see cref="CampaignTable.Members"/> Create/Change/Remove rules describe the SECURITY DEFINER functions
/// (invite, respond, release, change role); direct writes to <c>CampaignMembers</c> are refused. They are tested in
/// <c>CampaignMemberServiceTests</c>, not in the matrix.
/// </summary>
public static class CampaignPermissions
{
    public static bool Allows(CampaignViewer v, CampaignTable t, CampaignAction a, RowOwner row, bool archived)
    {
        var role = v.Role;
        var member = role is not null;
        var dm = role is CampaignRole.Owner or CampaignRole.CoDm;
        var plays = role is CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player;
        var mine = row == RowOwner.Self || (row == RowOwner.CampaignOwner && role == CampaignRole.Owner);
        var live = !archived;
        var read = a == CampaignAction.Read;

        switch (t)
        {
            case CampaignTable.Campaign:
                return a switch
                {
                    CampaignAction.Read => member || v.IsAdmin,
                    // Creating a campaign of one's own needs no role.
                    CampaignAction.Create => true,
                    _ => role == CampaignRole.Owner && live,
                };

            case CampaignTable.Members:
                return a switch
                {
                    CampaignAction.Read => dm || v.IsAdmin || (member && mine),
                    CampaignAction.Create or CampaignAction.Change => role == CampaignRole.Owner && live,
                    // The Owner removes others while live; any non-Owner member leaves their own row, archived or not.
                    _ => (role == CampaignRole.Owner && live && row == RowOwner.OtherMember)
                         || (member && mine && role != CampaignRole.Owner),
                };

            case CampaignTable.Heroes:
                if (read) return member || v.IsAdmin || mine;
                // Own heroes (as Owner, Co-DM, Player) and, for a Co-DM, the Owner's party heroes; never another player's.
                return live && ((mine && plays) || (row == RowOwner.CampaignOwner && role == CampaignRole.CoDm));

            case CampaignTable.Bastions:
                return a switch
                {
                    CampaignAction.Read => member || v.IsAdmin || mine,
                    CampaignAction.Create => live && mine && plays,
                    // Owner and Co-DM update any Bastion; a Player only their own (a Viewer cannot keep one in the campaign).
                    CampaignAction.Change => live && (dm || (mine && role == CampaignRole.Player)),
                    // A Viewer cannot remove their own Bastion while it is in the campaign.
                    _ => live && mine && plays,
                };

            case CampaignTable.BastionTurns:
                if (read) return member || v.IsAdmin || mine;
                return live && ((mine && plays) || dm);

            case CampaignTable.Combats:
                return read ? dm || v.IsAdmin : dm && live;

            default:
                throw new ArgumentOutOfRangeException(nameof(t), t, null);
        }
    }

    /// <summary>A note is private to its writer: only the author reads it, and only while Owner, Co-DM or Player. Admins read none.</summary>
    public static bool CanReadNote(CampaignViewer v, RowOwner author)
    {
        var mine = author == RowOwner.Self || (author == RowOwner.CampaignOwner && v.Role == CampaignRole.Owner);
        return mine && v.Role is CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player;
    }

    /// <summary>Notes are written only by their author, who must be Owner, Co-DM or Player, in a live campaign.</summary>
    public static bool CanWriteNote(CampaignViewer v, RowOwner author, bool archived)
    {
        var mine = author == RowOwner.Self || (author == RowOwner.CampaignOwner && v.Role == CampaignRole.Owner);
        return mine && !archived && v.Role is CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player;
    }

    /// <summary>
    /// Hidden entries are readable only by Owner, Co-DM and admin, and one that names a hero also by that hero's owner while
    /// they are in the campaign. Every other role, Viewer members and public watchers included, reads the non-hidden
    /// entries: the owner's ruling, kept on purpose.
    /// </summary>
    public static bool CanReadLogEntry(CampaignViewer v, bool hidden, bool forOwnHero = false) =>
        v.IsAdmin || v.Role is CampaignRole.Owner or CampaignRole.CoDm || (v.Role is not null && (!hidden || forOwnHero));

    /// <summary>Who sees a hero's secret items: its owner, the Owner, the Co-DMs and an admin.</summary>
    public static bool SeesSecrets(CampaignViewer? v, bool ownHero) =>
        ownHero || v is not null && (v.IsAdmin || v.Role is CampaignRole.Owner or CampaignRole.CoDm);

    /// <summary>An entry is always inserted as oneself; a Player adds only a non-hidden Roll or Rest.</summary>
    public static bool CanAddLogEntry(CampaignViewer v, CampaignLogKind kind, bool hidden, RowOwner author, bool archived)
    {
        var mine = author == RowOwner.Self || (author == RowOwner.CampaignOwner && v.Role == CampaignRole.Owner);
        if (!mine || archived) return false;
        return v.Role switch
        {
            CampaignRole.Owner or CampaignRole.CoDm => true,
            CampaignRole.Player => kind is CampaignLogKind.Roll or CampaignLogKind.Rest && !hidden,
            _ => false,
        };
    }

    /// <summary>History is readable by every member, public watchers included, and by admin.</summary>
    public static bool CanReadHistory(CampaignViewer v) => v.IsAdmin || v.Role is not null;

    /// <summary>History is written (added, edited, deleted) by Owner and Co-DM of a live campaign.</summary>
    public static bool CanWriteHistory(CampaignViewer v, bool archived) =>
        !archived && v.Role is CampaignRole.Owner or CampaignRole.CoDm;

    /// <summary>Sessions are read like history: every member, public watchers included, and admin.</summary>
    public static bool CanReadSessions(CampaignViewer v) => v.IsAdmin || v.Role is not null;

    /// <summary>Sessions are run, renamed, added and deleted by Owner and Co-DM of a live campaign.</summary>
    public static bool CanWriteSessions(CampaignViewer v, bool archived) =>
        !archived && v.Role is CampaignRole.Owner or CampaignRole.CoDm;

    /// <summary>The encounters of a session are for the Owner and Co-DMs, as the campaign's encounter list is.</summary>
    public static bool CanReadSessionEncounters(CampaignViewer v) => v.Role is CampaignRole.Owner or CampaignRole.CoDm;

    /// <summary>Encounters are linked and unlinked by Owner and Co-DM of a live campaign.</summary>
    public static bool CanWriteSessionEncounters(CampaignViewer v, bool archived) =>
        !archived && v.Role is CampaignRole.Owner or CampaignRole.CoDm;

    /// <summary>Owner and Co-DM read every map; everyone else who can see the campaign, admins included, only shown ones.</summary>
    public static bool CanReadMap(CampaignViewer v, bool shown) =>
        v.Role is CampaignRole.Owner or CampaignRole.CoDm || (shown && (v.IsAdmin || v.Role is not null));

    /// <summary>
    /// A campaign's maps are written (linked from the writer's own library, switched, taken out) by Owner and Co-DM of a
    /// live campaign. The library itself belongs to one user and knows no campaign roles.
    /// </summary>
    public static bool CanWriteMaps(CampaignViewer v, bool archived) =>
        !archived && v.Role is CampaignRole.Owner or CampaignRole.CoDm;

    /// <summary>Reveal and delete are for Owner and Co-DM of a live campaign.</summary>
    public static bool CanChangeLogEntry(CampaignViewer v, bool archived) =>
        !archived && v.Role is CampaignRole.Owner or CampaignRole.CoDm;
}