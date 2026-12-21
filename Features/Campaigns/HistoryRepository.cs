using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>One page of history entries, newest session first; <paramref name="HasOlder"/> says another page follows.</summary>
public sealed record HistoryPage(IReadOnlyList<CampaignHistoryEntry> Entries, bool HasOlder);

/// <summary>Where the next page starts: after this session date and id in the newest-first order.</summary>
public sealed record HistoryCursor(DateOnly SessionDate, long Id);

/// <summary>
/// The campaign's history: session write-ups the Owner and Co-DMs write and everyone who can see the campaign reads.
/// Row-level security decides who reads and writes; a refusal returns null/false and announces nothing.
/// </summary>
public sealed class HistoryRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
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

    /// <summary>The new entry's id, or null when the text is invalid or the user may not write history there.</summary>
    public async Task<long?> AddAsync(long userId, long campaignId, string title, DateOnly sessionDate, string body)
    {
        if (Validate(title, body) is not null) return null;
        await using var db = await dbf.CreateDbContextAsync();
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
        };
        db.CampaignHistoryEntries.Add(entry);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.InsufficientPrivilege })
        {
            return null;
        }
        live?.CampaignChanged(campaignId, CampaignPart.History);
        return entry.Id;
    }

    /// <summary>False when the text is invalid, the entry is not visible, or the user may not change it.</summary>
    public async Task<bool> UpdateAsync(long id, long campaignId, string title, DateOnly sessionDate, string body)
    {
        if (Validate(title, body) is not null) return false;
        await using var db = await dbf.CreateDbContextAsync();
        var now = time.GetUtcNow().UtcDateTime;
        var trimmed = title.Trim();
        try
        {
            var updated = await db.CampaignHistoryEntries
                .Where(e => e.Id == id && e.CampaignId == campaignId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(e => e.Title, trimmed)
                    .SetProperty(e => e.SessionDate, sessionDate)
                    .SetProperty(e => e.Body, body)
                    .SetProperty(e => e.UpdatedAt, now)) > 0;
            if (updated) live?.CampaignChanged(campaignId, CampaignPart.History);
            return updated;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.InsufficientPrivilege)
        {
            return false;
        }
    }

    /// <summary>False when nothing was deleted (not visible, or the user may not delete it).</summary>
    public async Task<bool> DeleteAsync(long id, long campaignId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        try
        {
            var deleted = await db.CampaignHistoryEntries
                .Where(e => e.Id == id && e.CampaignId == campaignId)
                .ExecuteDeleteAsync() > 0;
            if (deleted) live?.CampaignChanged(campaignId, CampaignPart.History);
            return deleted;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.InsufficientPrivilege)
        {
            return false;
        }
    }
}
