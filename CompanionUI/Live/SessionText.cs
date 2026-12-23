using System.Globalization;

using DndMcpAICsharpFun.Features.Campaigns.Sessions;

using Microsoft.JSInterop;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The words of sessions, shared by the Sessions tab, the Game table and the "Session" selects.</summary>
public static class SessionText
{
    public const string None = "None";
    public const string SelectLabel = "Session";
    public const string AddPast = "+ Add a past session";
    public const string Empty = "No sessions yet.";
    public const string FutureDate = "Pick today or an earlier day.";
    public const string DeleteConfirm = "Its entries stay where they are.";
    public const string Deleted = "This session was deleted.";
    public const string PickDeleted = "That session was deleted. Pick another one.";
    public const string Gone = "That session was removed or changed, so it couldn't be saved.";
    public const string NothingOpen = "Nothing yet. What you write, roll and fight while the session is open appears here.";
    public const string NothingEnded = "Nothing was recorded in this session.";
    public const string Run = "▶ Run session";
    public const string RunFailed = "Could not start a session.";
    public const string OpenTable = "Open the Game table";
    public const string End = "End session";
    public const string EndConfirm = "End this session?";
    public const string EndFailed = "Could not end the session.";

    /// <summary>A session in a list: "3 · The broken bridge", or "Session 3" without a title.</summary>
    public static string Title(SessionView s) => s.Title.Length == 0 ? $"Session {s.Number}" : $"{s.Number} · {s.Title}";

    /// <summary>A session named by itself, as on the Game table: "Session 3 · The broken bridge".</summary>
    public static string Heading(SessionView s) => s.Title.Length == 0 ? Title(s) : $"Session {Title(s)}";

    public static string Kind(JournalKind kind) => kind == JournalKind.SavedEncounterRating ? "Rating" : kind.ToString();

    public static string Rolls(int count) => $"{count} rolls";
}

/// <summary>Times in the reader's own time zone, which only the browser knows.</summary>
public static class BrowserTimes
{
    public const string Function = "localTimes";
    private const string Format = "yyyy-MM-dd HH:mm";

    /// <summary>The server's zone when the script can't be asked (a prerendered page, a closed browser).</summary>
    public static async Task<IReadOnlyList<DateTime>> ToLocalAsync(IJSRuntime js, IReadOnlyList<DateTime> utc, ILogger log)
    {
        if (utc.Count == 0) return [];
        var asked = utc.Select(t => DateTime.SpecifyKind(t, DateTimeKind.Utc)).ToList();
        try
        {
            var local = await js.InvokeAsync<string[]?>(
                Function, [asked.Select(t => t.ToString("O", CultureInfo.InvariantCulture)).ToArray()]);
            if (local?.Length == asked.Count)
                return local.Select(t => DateTime.ParseExact(t, Format, CultureInfo.InvariantCulture)).ToList();
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException
                                       or OperationCanceledException or FormatException)
        {
            log.LogDebug(ex, "The browser's times could not be read");
        }

        return asked.Select(t => t.ToLocalTime()).ToList();
    }

    /// <summary>The browser's own date; the server's when the script can't be asked.</summary>
    public static async Task<DateOnly> TodayAsync(IJSRuntime js, TimeProvider time, ILogger log)
    {
        try
        {
            var local = await js.InvokeAsync<string>("localDate");
            if (DateOnly.TryParseExact(local, "yyyy-MM-dd", out var date)) return date;
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException
                                       or OperationCanceledException)
        {
            log.LogDebug(ex, "The browser's date could not be read");
        }

        return DateOnly.FromDateTime(time.GetLocalNow().DateTime);
    }
}
