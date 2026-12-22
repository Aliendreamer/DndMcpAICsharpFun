using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>
/// Notes scoped to a campaign and private to their writer. Row-level security lets only the author, as Owner, Co-DM or
/// Player, read one (admins included read none) and write it while the campaign is live.
/// </summary>
public sealed class NoteRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    // A note is as large as a history entry.
    public const int TitleMax = HistoryRepository.TitleMax;
    public const int ContentMax = HistoryRepository.BodyMax;

    public const string TitleTooLong = HistoryRepository.TitleTooLong;
    public const string ContentTooLong = "Keep the note to 20,000 characters.";

    /// <summary>The sentence telling what to shorten, or null when the lengths are acceptable.</summary>
    public static string? Validate(string title, string content)
    {
        if (title.Length > TitleMax) return TitleTooLong;
        return content.Length > ContentMax ? ContentTooLong : null;
    }

    /// <summary>The user's own notes in the campaign; nobody else's are readable.</summary>
    public async Task<List<Note>> GetByCampaignAsync(long campaignId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Notes.AsNoTracking()
            .Where(n => n.CampaignId == campaignId && n.UserId == userId)
            .OrderByDescending(n => n.UpdatedAt)
            .ThenByDescending(n => n.Id)
            .ToListAsync();
    }

    /// <summary>
    /// The new note's id, or null when the text is too long or the user may not write notes there (Viewer, non-member,
    /// archived).
    /// </summary>
    public async Task<long?> CreateAsync(long userId, long campaignId, string title, string content)
    {
        if (Validate(title, content) is not null) return null;
        var result = await _write.RunAsync(
            async db =>
            {
                var now = time.GetUtcNow().UtcDateTime;
                var note = new Note
                {
                    UserId = userId,
                    CampaignId = campaignId,
                    Title = title,
                    Content = content,
                    CreatedAt = now,
                    UpdatedAt = now,
                };
                db.Notes.Add(note);
                await db.SaveChangesAsync();
                return Change.Done(note.Id);
            },
            _ => Changed(campaignId),
            CancellationToken.None);
        return result is Saved<long> saved ? saved.Value : null;
    }

    /// <summary>
    /// Only the author edits a note; false when the text is too long, the note is not theirs or not visible to them, or the
    /// campaign is frozen.
    /// </summary>
    public async Task<bool> UpdateAsync(long id, long campaignId, long userId, string title, string content)
    {
        if (Validate(title, content) is not null) return false;
        var now = time.GetUtcNow().UtcDateTime;
        return await _write.RunAsync(
            async db => Change.Rows(
                await db.Notes
                    .Where(n => n.Id == id && n.CampaignId == campaignId && n.UserId == userId)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(n => n.Title, title)
                        .SetProperty(n => n.Content, content)
                        .SetProperty(n => n.UpdatedAt, now)),
                true),
            _ => Changed(campaignId),
            CancellationToken.None) is Saved<bool>;
    }

    /// <summary>Only the author deletes a note; false when nothing was deleted.</summary>
    public async Task<bool> DeleteAsync(long id, long campaignId, long userId) =>
        await _write.RunAsync(
            async db => Change.Rows(
                await db.Notes
                    .Where(n => n.Id == id && n.CampaignId == campaignId && n.UserId == userId)
                    .ExecuteDeleteAsync(),
                true),
            _ => Changed(campaignId),
            CancellationToken.None) is Saved<bool>;

    private static IReadOnlyList<LiveSignal> Changed(long campaignId) =>
        [LiveSignal.Campaign(campaignId, CampaignPart.Notes)];
}