using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>
/// Notes scoped to a campaign. Row-level security decides who reads a note (its author; Dms notes for Owner and Co-DM;
/// Everyone notes for every role) and only the author, as Owner, Co-DM or Player of a live campaign, writes it.
/// </summary>
public sealed class NoteRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    /// <summary>Who reads a new note unless the author picks otherwise: the DMs for Owner and Co-DM, only the author for a Player.</summary>
    public static NoteVisibility DefaultVisibilityFor(CampaignRole role) =>
        role is CampaignRole.Owner or CampaignRole.CoDm ? NoteVisibility.Dms : NoteVisibility.Private;

    /// <summary>The notes the user may read in the campaign; a Private note is returned only to its author.</summary>
    public async Task<List<Note>> GetByCampaignAsync(long campaignId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Notes.AsNoTracking()
            .Where(n => n.CampaignId == campaignId && (n.Visibility != NoteVisibility.Private || n.UserId == userId))
            .OrderByDescending(n => n.UpdatedAt)
            .ThenByDescending(n => n.Id)
            .ToListAsync();
    }

    /// <summary>The new note's id, or null when the user may not write notes there (Viewer, non-member, archived).</summary>
    public async Task<long?> CreateAsync(long userId, long campaignId, string title, string content, NoteVisibility visibility)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var now = time.GetUtcNow().UtcDateTime;
        var note = new Note
        {
            UserId = userId,
            CampaignId = campaignId,
            Title = title,
            Content = content,
            Visibility = visibility,
            CreatedAt = now,
            UpdatedAt = now,
        };
        db.Notes.Add(note);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.InsufficientPrivilege })
        {
            return null;
        }
        live?.CampaignChanged(campaignId, CampaignPart.Notes);
        return note.Id;
    }

    /// <summary>Only the author edits a note; false when it is not theirs, not visible to them, or the campaign is frozen.</summary>
    public async Task<bool> UpdateAsync(long id, long campaignId, long userId, string title, string content, NoteVisibility visibility)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var now = time.GetUtcNow().UtcDateTime;
        try
        {
            var updated = await db.Notes
                .Where(n => n.Id == id && n.CampaignId == campaignId && n.UserId == userId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(n => n.Title, title)
                    .SetProperty(n => n.Content, content)
                    .SetProperty(n => n.Visibility, visibility)
                    .SetProperty(n => n.UpdatedAt, now)) > 0;
            if (updated) live?.CampaignChanged(campaignId, CampaignPart.Notes);
            return updated;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.InsufficientPrivilege)
        {
            return false;
        }
    }

    /// <summary>Only the author deletes a note; false when nothing was deleted.</summary>
    public async Task<bool> DeleteAsync(long id, long campaignId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        try
        {
            var deleted = await db.Notes
                .Where(n => n.Id == id && n.CampaignId == campaignId && n.UserId == userId)
                .ExecuteDeleteAsync() > 0;
            if (deleted) live?.CampaignChanged(campaignId, CampaignPart.Notes);
            return deleted;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.InsufficientPrivilege)
        {
            return false;
        }
    }
}