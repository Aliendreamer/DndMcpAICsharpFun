using System.Globalization;

using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Stories;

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
    public const string Start = "▶ Start session";
    public const string Continue = "▶ Continue session";
    public const string RunFailed = "Could not start a session.";
    public const string OpenTable = "Open the Game table";
    public const string End = "End session";
    public const string EndConfirm = "End this session?";
    public const string EndFailed = "Could not end the session.";
    public const string FromStory = "From a story";
    public const string FromStoryAction = "+ From a story";
    public const string CloseStory = "Close the story";
    public const string StoryLabel = "Story";
    public const string StoryExample = "#session 2026-12-20 The mill at night";
    public const string ReadStory = "Read";
    public const string SaveStory = "Save";
    public const string NewInstead = "New session instead";
    public const string Again = "again";
    public const string SameText = "This text was saved here before. Tick \"again\" to save it once more.";
    public const string StoryChanged = "The campaign changed meanwhile. Check the preview and save again.";
    public const string StoryAsks = "Something in the story asks. Correct the text first.";
    public const string StoryNotAllowed = "You can't save a story in this campaign.";
    public const string FindTags = "Find the tags";
    public const string CancelTags = "Cancel";
    public const string BackToText = "Back to my text";
    public const string TagTyped = "You changed the text meanwhile, so nothing was replaced.";
    public const string TagTooMany = "You're sending messages too quickly. Please wait a moment.";
    public const string TagTooSlow = "Finding the tags took too long. Try again.";
    public const string TagUnavailable = "The tags can't be found right now. Try again in a moment.";
    public const string TagCheck = "Check it before saving: everyone who can open the campaign reads the title and #history.";
    public const string TagTooLong = "With the tags the text is too long: cut it, or go back to your text.";

    public static string TagProgress(int part, int of) => $"part {part} of {of}";

    public static string Unclear(int count) => count == 1 ? "1 thing was not clear." : $"{count} things were not clear.";

    public static string Unsorted(int count) => count == 1
        ? "1 paragraph was not sorted and is a private note."
        : $"{count} paragraphs were not sorted and are private notes.";

    public const string StashFull = "The party's stash can't hold that much.";
    public const string Rounds = "Rounds";
    public const string DmOnly = "DM only";

    public static string RoundsOf(string fight) => $"Rounds of {fight}";

    public static string Round(int round) => $"Round {round}";

    /// <summary>One change of a hero as its tick says it.</summary>
    public static string Change(string hero, string before, string after) =>
        before.Length == 0 ? $"{hero}: {after}" : $"{hero}: {before} → {after}";

    public static string Refused(string hero) => $"{hero}: not saved.";

    public static string ToStash(string after) => $"Stash: {after}";

    public static string IntoOpen(SessionView open) => $"Goes into the open session: {Title(open)}";

    public static string NewSession(DateOnly date, string title) =>
        title.Length == 0 ? $"A new session on {date:yyyy-MM-dd}" : $"A new session on {date:yyyy-MM-dd}: {title}";

    public static string State(StoryLineState state) => state == StoryLineState.NotSaved ? "Not saved" : state.ToString();

    /// <summary>A session in a list: "3 · The broken bridge", or "Session 3" without a title.</summary>
    public static string Title(SessionView s) => s.Title.Length == 0 ? $"Session {s.Number}" : $"{s.Number} · {s.Title}";

    /// <summary>A session named by itself, as on the Game table: "Session 3 · The broken bridge".</summary>
    public static string Heading(SessionView s) => s.Title.Length == 0 ? Title(s) : $"Session {Title(s)}";

    public static string Kind(JournalKind kind) => kind switch
    {
        JournalKind.SavedEncounterRating => "Rating",
        JournalKind.HandOver => "Hand-over",
        _ => kind.ToString(),
    };

    public static string Rolls(int count) => $"{count} rolls";
}

/// <summary>
/// The sessions a "Session" select offers: the newest page, the open one, and the one the edited row is in. Empty (no
/// select) when the campaign has none.
/// </summary>
public sealed record SessionChoices(IReadOnlyList<SessionView> Sessions, long? OpenId)
{
    public static readonly SessionChoices Empty = new([], null);

    public bool Has(long? id) => id is null || Sessions.Any(s => s.Id == id);

    public static async Task<SessionChoices> ReadAsync(
        SessionRepository repo, long campaignId, long? also, CancellationToken ct)
    {
        var sessions = (await repo.ListPageAsync(campaignId, null, ct)).Sessions.ToList();
        var open = sessions.FirstOrDefault(s => s.EndedAt is null) ?? await repo.OpenAsync(campaignId, ct);
        if (open is not null && sessions.All(s => s.Id != open.Id)) sessions.Add(open);
        if (also is { } id && sessions.All(s => s.Id != id) && await repo.GetAsync(campaignId, id, ct) is { } extra)
            sessions.Add(extra);
        return new SessionChoices([.. sessions.OrderByDescending(s => s.Number)], open?.Id);
    }
}

/// <summary>What one form's "Session" select holds: until the user picks, it shows what the form would get by itself.</summary>
public sealed class SessionChoice
{
    public bool Picked { get; private set; }

    public long? Id { get; private set; }

    public long? Shown(long? otherwise) => Picked ? Id : otherwise;

    public void Pick(long? id)
    {
        Picked = true;
        Id = id;
    }

    public void Reset()
    {
        Picked = false;
        Id = null;
    }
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