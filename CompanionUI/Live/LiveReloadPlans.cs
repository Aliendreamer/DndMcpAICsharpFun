using DndMcpAICsharpFun.Features.Live;

// Every plan names every part, with no "_": a new CampaignPart does not build until each page says what it reads again
// (CS8509). Only the warning about numbers that are no part at all is off.
#pragma warning disable CS8524

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>
/// What the campaign page reads again for one live change. A catch-up (no part) reads everything. Sessions is the list of
/// sessions; Journal is the open session's journal, which shows rows of most parts.
/// </summary>
public readonly record struct CampaignPagePlan(
    bool Access, bool Campaign, bool Members, bool Heroes, bool Notes, bool Bastions, bool History = false,
    bool Sessions = false, bool Journal = false, bool Attendance = false, bool Stash = false)
{
    // Attendance: a moved hero or a gone member is taken out by the database, which cannot announce, so Party and Members count.
    public static CampaignPagePlan For(LiveChange change) => change.Part is not { } part ? new(true, true, true, true, true, true, true, true, true, true, true) : part switch
    {
        // A role change may open or close History, Notes and the stash's buttons.
        CampaignPart.Members => new(true, false, true, true, true, true, true, true, true, true, true),
        CampaignPart.Settings => new(true, true, false, true, false, true), // heroes: the add-hero picker follows the edition
        CampaignPart.Deleted => new(true, false, false, false, false, false),
        CampaignPart.Party => new(false, false, false, true, false, true, Attendance: true), // a level-up changes the Bastion slot counts
        CampaignPart.Notes => new(false, false, false, false, true, false, Journal: true),
        CampaignPart.Bastions => new(false, false, false, false, false, true),
        CampaignPart.History => new(false, false, false, false, false, false, true, Journal: true),
        // Linking and deleting a session change what history entries and notes say about theirs.
        CampaignPart.Sessions => new(false, false, false, false, true, false, true, true, true, true),
        CampaignPart.Attendance => new(false, false, false, false, false, false, Attendance: true),
        CampaignPart.Combat => new(false, false, false, true, false, false, Journal: true), // the hero cards show the fight's hit points
        CampaignPart.Log or CampaignPart.Rolls or CampaignPart.Encounters =>
            new(false, false, false, false, false, false, Journal: true),
        CampaignPart.Maps => default,
        CampaignPart.Stash => new(false, false, false, false, false, false, Stash: true),
        // The head's day, the turns that are due, the open session's days and the log's line in its journal.
        CampaignPart.Day => new(false, true, false, false, false, true, Sessions: true, Journal: true),
    };
}

/// <summary>What the Game table reads again for one live change.</summary>
public readonly record struct TablePlan(
    bool Access, bool Campaign, bool Log, bool Tracker, bool Rolls = false, bool Encounters = false, bool Map = false,
    bool Session = false, bool Hero = false, bool Attendance = false)
{
    // Encounters: the DM's start list of the campaign's encounters. Rolls: the box and history for a roll, and the picker's heroes and role for a settings, member or party change.
    // Attendance: the question, the avatars and the start list's names; see CampaignPagePlan for Members and Party.
    public static TablePlan For(LiveChange change) => change.Part is not { } part ? new(true, true, true, true, true, true, true, true, true, true) : part switch
    {
        // A role change opens or closes the hidden maps, and the heroes offered.
        CampaignPart.Members => new(true, false, true, true, true, Map: true, Session: true, Hero: true, Attendance: true),
        CampaignPart.Settings => new(true, true, false, false, true, Map: true), // the public switch opens or closes the shown map
        CampaignPart.Deleted => new(true, false, false, false),
        CampaignPart.Log => new(false, false, true, false, true), // a revealed or deleted Roll entry changes the box too
        CampaignPart.Combat => new(false, false, false, true, Hero: true), // the fight holds the hit points and stops rests
        CampaignPart.Rolls => new(false, false, true, false, true), // the Log tab lists Roll entries
        // A hero's state or sheet: the Hero tab, the dice box's picker and what the fight panels show of a hero.
        CampaignPart.Party => new(false, false, false, true, true, Hero: true, Attendance: true),
        CampaignPart.Encounters => new(false, false, false, false, false, true), // one added, removed or defeated
        CampaignPart.Maps => new(false, false, false, false, Map: true),
        CampaignPart.Sessions => new(false, false, false, false, Session: true, Attendance: true),
        CampaignPart.Attendance => new(false, false, false, false, Attendance: true),
        CampaignPart.Notes or CampaignPart.Bastions or CampaignPart.History or CampaignPart.Stash => default,
        // The head's day, the log's line, and on the Hero tab the bonuses that end by day.
        CampaignPart.Day => new(false, true, true, false, Hero: true),
    };
}

/// <summary>What the Maps tab reads again for one live change.</summary>
public readonly record struct MapsPagePlan(bool Access, bool Maps)
{
    public static MapsPagePlan For(LiveChange change) => change.Part is not { } part ? new(true, true) : part switch
    {
        CampaignPart.Members => new(true, true), // a role change or an archiving changes the controls and the hidden maps
        CampaignPart.Settings => new(true, true), // the public switch opens or closes the shown maps
        CampaignPart.Deleted => new(true, false),
        CampaignPart.Maps => new(false, true),
        CampaignPart.Party or CampaignPart.Notes or CampaignPart.Log or CampaignPart.Combat or CampaignPart.Bastions
            or CampaignPart.Rolls or CampaignPart.Encounters or CampaignPart.History or CampaignPart.Sessions
            or CampaignPart.Attendance or CampaignPart.Stash or CampaignPart.Day => default,
    };
}

/// <summary>What the Encounters tab reads again for one live change.</summary>
public readonly record struct EncountersTabPlan(bool Access, bool Encounters)
{
    public static EncountersTabPlan For(LiveChange change) => change.Part is not { } part ? new(true, true) : part switch
    {
        CampaignPart.Members => new(true, true), // a role change opens or closes the tab, and names who added a row
        CampaignPart.Settings => new(true, false),
        CampaignPart.Deleted => new(true, false),
        // Party: who an open reward can go to. Combat: a fight that starts takes its reward's buttons away.
        CampaignPart.Encounters or CampaignPart.Party or CampaignPart.Combat => new(false, true),
        CampaignPart.Notes or CampaignPart.Log or CampaignPart.Bastions or CampaignPart.Rolls or CampaignPart.History
            or CampaignPart.Maps or CampaignPart.Sessions or CampaignPart.Attendance or CampaignPart.Stash
            or CampaignPart.Day => default,
    };
}

/// <summary>
/// What a hero page reads again. A Party change counts when it names this hero (or no hero). Now is the current state
/// alone; a Reload reads it too.
/// </summary>
public readonly record struct HeroPagePlan(bool Access, bool Reload, bool Now = false)
{
    public static HeroPagePlan For(LiveChange change, long heroId) => change.Part is not { } part ? new(true, true) : part switch
    {
        CampaignPart.Members => new(true, true),
        CampaignPart.Settings => new(true, true),
        CampaignPart.Deleted => new(true, false),
        CampaignPart.Party => change.ItemId is null || change.ItemId == heroId ? new(false, true) : default,
        CampaignPart.Bastions => new(false, true), // the Bastion links of the hero
        CampaignPart.Combat => new(false, false, Now: true), // a running fight holds the hit points
        CampaignPart.Day => new(false, false, Now: true), // what ends by day
        CampaignPart.Notes or CampaignPart.Log or CampaignPart.Rolls or CampaignPart.Encounters or CampaignPart.History
            or CampaignPart.Maps or CampaignPart.Sessions or CampaignPart.Attendance or CampaignPart.Stash => default,
    };
}

/// <summary>What a Bastion page reads again. A Bastions change counts when it names this Bastion (or none).</summary>
public readonly record struct BastionPagePlan(bool Access, bool Reload)
{
    public static BastionPagePlan For(LiveChange change, long bastionId) => change.Part is not { } part ? new(true, true) : part switch
    {
        CampaignPart.Members => new(true, true),
        CampaignPart.Settings => new(true, true),
        CampaignPart.Deleted => new(true, false),
        CampaignPart.Bastions => change.ItemId is null || change.ItemId == bastionId ? new(false, true) : default,
        CampaignPart.Party => new(false, true), // a linked hero's level feeds the plan
        CampaignPart.Day => new(false, true), // turns become due by day
        CampaignPart.Notes or CampaignPart.Log or CampaignPart.Combat or CampaignPart.Rolls or CampaignPart.Encounters
            or CampaignPart.History or CampaignPart.Maps or CampaignPart.Sessions or CampaignPart.Attendance
            or CampaignPart.Stash => default,
    };
}