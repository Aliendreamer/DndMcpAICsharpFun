using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>One page of history entries, newest session first; <paramref name="HasOlder"/> says another page follows.</summary>
public sealed record HistoryPage(IReadOnlyList<CampaignHistoryEntry> Entries, bool HasOlder);

/// <summary>How a save of an edited entry ended; <c>Refused</c> also covers an entry that is gone.</summary>
public enum HistorySave { Saved, Stale, Refused }

/// <summary>Where the next page starts: after this session date and id in the newest-first order.</summary>
public sealed record HistoryCursor(DateOnly SessionDate, long Id);

/// <summary>
/// The campaign's history: session write-ups the Owner and Co-DMs write and everyone who can see the campaign reads.
/// Row-level security decides who reads and writes; a refusal returns null/false and announces nothing.
/// </summary>
public sealed class HistoryRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    public const int PageSize = 20;
    public const int TitleMax = 120;
    public const int BodyMax = 20000;

    public const string TitleMissing = "Give the entry a title.";
    public const string TitleTooLong = "Keep the title to 120 characters.";
    public const string BodyTooLong = "Keep the text to 20,000 characters.";

    /// <summary>The sentence telling what to fix, or null when the title and text are acceptable.</summary>
    public static string? Validate(string title, string body)
    {
        var t = title?.Trim() ?? "";
        if (t.Length == 0) return TitleMissing;
        if (t.Length > TitleMax) return TitleTooLong;
        if ((body?.Length ?? 0) > BodyMax) return BodyTooLong;
        return null;
    }

    /// <summary>Up to <see cref="PageSize"/> entries older than <paramref name="before"/> (the newest when null).</summary>
    public async Task<HistoryPage> ListPageAsync(long campaignId, HistoryCursor? before)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var query = db.CampaignHistoryEntries.AsNoTracking().Where(e => e.CampaignId == campaignId);
        if (before is not null)
        {
            var date = before.SessionDate;
            var id = before.Id;
            query = query.Where(e => e.SessionDate < date || (e.SessionDate == date && e.Id < id));
        }

        var rows = await query
            .OrderByDescending(e => e.SessionDate)
            .ThenByDescending(e => e.Id)
            .Take(PageSize + 1)
            .ToListAsync();
        return new HistoryPage(rows.Take(PageSize).ToList(), rows.Count > PageSize);
    }

    /// <summary>The usernames of the entries' writers, for a page that shows them to members.</summary>
    public async Task<IReadOnlyDictionary<long, string>> WriterNamesAsync(IEnumerable<CampaignHistoryEntry> entries)
    {
        var ids = entries.Where(e => e.CreatedByUserId is not null).Select(e => e.CreatedByUserId!.Value).Distinct()
            .ToList();
        if (ids.Count == 0) return new Dictionary<long, string>();
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Users.AsNoTracking().Where(u => ids.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.Username);
    }

    /// <summary>The new entry's id, or null when the text is invalid or the user may not write history there.</summary>
    public async Task<long?> AddAsync(
        long userId, long campaignId, string title, DateOnly sessionDate, string body, SessionPick? session = null)
    {
        if (Validate(title, body) is not null) return null;

        async Task<Change<long>> Insert(AppDbContext db)
        {
            var now = time.GetUtcNow().UtcDateTime;
            var entry = new CampaignHistoryEntry
            {
                CampaignId = campaignId,
                Title = title.Trim(),
                SessionDate = sessionDate,
                Body = body,
                CreatedByUserId = userId,
                CreatedAt = now,
                UpdatedAt = now,
                SessionId = session?.SessionId,
            };
            db.CampaignHistoryEntries.Add(entry);
            await db.SaveChangesAsync();
            // The database gave the empty session the open one; "none" was picked.
            if (session is { SessionId: null })
                await db.CampaignHistoryEntries.Where(e => e.Id == entry.Id)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.SessionId, (long?)null));
            return Change.Done(entry.Id);
        }

        IReadOnlyList<LiveSignal> Announce(long _) => Changed(campaignId, session?.SessionId is not null);

        var result = session is null
            ? await _write.RunAsync(Insert, Announce, CancellationToken.None)
            : await _write.RunInTransactionAsync(Insert, Announce, CancellationToken.None);
        return result is Saved<long> saved ? saved.Value : null;
    }

    /// <summary>The entry as it is now, or null when it is gone or not visible.</summary>
    public async Task<CampaignHistoryEntry?> GetAsync(long id, long campaignId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.CampaignHistoryEntries.AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == id && e.CampaignId == campaignId);
    }

    /// <summary>
    /// Saves over the version the form was opened with (<paramref name="openedAt"/>, its <c>UpdatedAt</c> as read). An
    /// entry saved by someone else since is <see cref="HistorySave.Stale"/> and nothing is written.
    /// </summary>
    public async Task<HistorySave> UpdateAsync(
        long id, long campaignId, DateTime openedAt, string title, DateOnly sessionDate, string body,
        SessionPick? session = null)
    {
        if (Validate(title, body) is not null) return HistorySave.Refused;
        var stale = false;
        var now = time.GetUtcNow().UtcDateTime;
        var trimmed = title.Trim();

        // The value says whether the entry moved to another session.
        async Task<Change<bool>> Save(AppDbContext db)
        {
            var row = db.CampaignHistoryEntries.Where(e => e.Id == id && e.CampaignId == campaignId);
            var moves = session is not null
                && await row.AnyAsync(e => e.SessionId != session.SessionId);
            // The version is part of the write, so of two savers only one wins.
            var changed = await row.Where(e => e.UpdatedAt == openedAt).ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Title, trimmed)
                .SetProperty(e => e.SessionDate, sessionDate)
                .SetProperty(e => e.Body, body)
                .SetProperty(e => e.UpdatedAt, now));
            stale = changed == 0 && await row.AnyAsync(e => e.UpdatedAt != openedAt);
            if (changed > 0 && session is not null)
                await row.ExecuteUpdateAsync(s => s.SetProperty(e => e.SessionId, session.SessionId));
            return Change.Rows(changed, moves);
        }

        IReadOnlyList<LiveSignal> Announce(bool moved) => Changed(campaignId, moved);

        var result = session is null
            ? await _write.RunAsync(Save, Announce, CancellationToken.None)
            : await _write.RunInTransactionAsync(Save, Announce, CancellationToken.None);
        if (result is Saved<bool>) return HistorySave.Saved;
        return stale ? HistorySave.Stale : HistorySave.Refused;
    }

    /// <summary>False when nothing was deleted (not visible, or the user may not delete it).</summary>
    public async Task<bool> DeleteAsync(long id, long campaignId) =>
        await _write.RunAsync(
            async db => Change.Rows(
                await db.CampaignHistoryEntries
                    .Where(e => e.Id == id && e.CampaignId == campaignId)
                    .ExecuteDeleteAsync(),
                true),
            _ => Changed(campaignId),
            CancellationToken.None) is Saved<bool>;


    private static IReadOnlyList<LiveSignal> Changed(long campaignId, bool session = false) =>
        session
            ? [LiveSignal.Campaign(campaignId, CampaignPart.History), LiveSignal.Campaign(campaignId, CampaignPart.Sessions)]
            : [LiveSignal.Campaign(campaignId, CampaignPart.History)];
}
