using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>What a person is asked about the open session.</summary>
public enum JoinOffer
{
    None,
    /// <summary>"Join" or "Not today".</summary>
    Ask,
    /// <summary>One small "Join".</summary>
    JoinAgain,
    /// <summary>A sentence, no button.</summary>
    TakenOut,
    /// <summary>A DM who was taken out: one small "Join", which puts them in as they could anybody.</summary>
    PutSelfIn,
    /// <summary>A joined player on the Game table: "Not today" and other heroes.</summary>
    Change,
}

/// <summary>The dot of an avatar; a person who is not in the session has none.</summary>
public enum AttendanceDot { None, Online, Offline }

/// <summary>What the pages show of who is in the session.</summary>
public static class AttendanceRules
{
    /// <summary>How many avatar colours app.css has (<c>avatar--0</c> and up).</summary>
    public const int Colours = 6;

    public static JoinOffer Offer(CampaignRole role, AttendanceState? state) =>
        role is not (CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player) ? JoinOffer.None
        : state switch
        {
            null => JoinOffer.Ask,
            AttendanceState.NotToday or AttendanceState.Left => JoinOffer.JoinAgain,
            AttendanceState.TakenOut => role == CampaignRole.Player ? JoinOffer.TakenOut : JoinOffer.PutSelfIn,
            AttendanceState.Joined when role == CampaignRole.Player => JoinOffer.Change,
            _ => JoinOffer.None,
        };

    /// <summary>
    /// Who has an avatar: every Player, and a DM who joined. A DM who was taken out stays, so that it can be undone.
    /// </summary>
    public static bool InLine(CampaignRole role, AttendanceState? state) =>
        role == CampaignRole.Player
        || (role is CampaignRole.Owner or CampaignRole.CoDm
            && state is AttendanceState.Joined or AttendanceState.TakenOut);

    public static AttendanceDot Dot(AttendanceState? state, bool online) =>
        state != AttendanceState.Joined ? AttendanceDot.None
        : online ? AttendanceDot.Online
        : AttendanceDot.Offline;

    /// <summary>The first letter as shown (a whole text element), upper case.</summary>
    public static string Letter(string name)
    {
        var text = name.Trim();
        return text.Length == 0 ? "?" : StringInfo.GetNextTextElement(text).ToUpper(CultureInfo.InvariantCulture);
    }

    public static int Colour(long userId) => (int)((ulong)userId % Colours);
}

/// <summary>The words of who joins a session.</summary>
public static class AttendanceText
{
    public const string Join = "Join";
    public const string NotToday = "Not today";
    public const string ChangeHeroes = "Change heroes";
    public const string Save = "Save";
    public const string Cancel = "Cancel";
    public const string YouAreIn = "You're in this session.";
    public const string YouAreTakenOut = "The DM marked you as not in this session.";
    public const string HeroesLabel = "Your heroes in this session";
    public const string LineLabel = "Who is in this session";
    public const string TakeOut = "Take out";
    public const string PutIn = "Put in";
    public const string Close = "Close";
    public const string SessionGone = "That session has ended.";
    public const string NotAllowed = "You can't change that.";
    public const string Failed = "Could not save. Try again.";
    public const string NobodyJoined = "No hero has joined yet.";

    public static string Running(SessionView session) => $"{SessionText.Heading(session)} is running.";

    public static string JoinWith(string hero) => $"Join with {hero}";

    public static string Joining(IEnumerable<string> heroes) => $"Joining: {string.Join(", ", heroes)}";

    /// <summary>The line under the name of someone who is not in the session; null for who is.</summary>
    public static string? Away(AttendanceState? state) => state switch
    {
        AttendanceState.Joined => null,
        AttendanceState.NotToday => "not today",
        AttendanceState.TakenOut => "taken out",
        AttendanceState.Left => "not in",
        _ => "no answer",
    };

    /// <summary>The state in words, for a screen reader.</summary>
    public static string Status(AttendanceState? state, bool online) => AttendanceRules.Dot(state, online) switch
    {
        AttendanceDot.Online => "in the session, online",
        AttendanceDot.Offline => "in the session, offline",
        _ => $"not in the session, {Away(state)}",
    };

    /// <summary>The sentence of a refused save; null when it was saved.</summary>
    public static string? Refusal(AttendanceResult result) => result switch
    {
        AttendanceResult.Saved => null,
        AttendanceResult.SessionGone => SessionGone,
        AttendanceResult.TakenOut => YouAreTakenOut,
        _ => NotAllowed,
    };
}