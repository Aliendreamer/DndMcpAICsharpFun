using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>Persists and replays chat conversation turns.</summary>
public sealed class ChatRepository(IDbContextFactory<AppDbContext> dbf)
{
    public async Task AddAsync(ChatTurn turn)
    {
        await using var db = await dbf.CreateDbContextAsync();
        db.ChatTurns.Add(turn);
        await db.SaveChangesAsync();
    }

    public async Task<List<ChatTurn>> GetHistoryAsync(long userId, long? campaignId = null, long? heroId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.ChatTurns.AsNoTracking()
            .Where(m => m.UserId == userId && m.CampaignId == campaignId && m.HeroId == heroId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();
    }

    /// <summary>Permanently deletes a user's chat turns for the given conversation scope.</summary>
    /// <summary>Permanently deletes a user's chat turns and notes for the given conversation scope.</summary>
    public async Task DeleteConversationAsync(long userId, long? campaignId = null, long? heroId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        await db.ChatTurns
            .Where(m => m.UserId == userId && m.CampaignId == campaignId && m.HeroId == heroId)
            .ExecuteDeleteAsync();
        await db.ChatNotes
            .Where(n => n.UserId == userId && n.CampaignId == campaignId && n.HeroId == heroId)
            .ExecuteDeleteAsync();
    }

    public async Task<ChatNotes?> GetNotesAsync(long userId, long? campaignId = null, long? heroId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.ChatNotes.AsNoTracking()
            .FirstOrDefaultAsync(n => n.UserId == userId && n.CampaignId == campaignId && n.HeroId == heroId);
    }

    /// <summary>Inserts or replaces the scope's single notes row.</summary>
    public async Task SaveNotesAsync(long userId, string notes, int coveredMessages, long? campaignId = null, long? heroId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var row = await db.ChatNotes
            .FirstOrDefaultAsync(n => n.UserId == userId && n.CampaignId == campaignId && n.HeroId == heroId);
        if (row is null)
        {
            row = new ChatNotes { UserId = userId, CampaignId = campaignId, HeroId = heroId };
            db.ChatNotes.Add(row);
        }
        row.Notes = notes;
        row.CoveredMessages = coveredMessages;
        row.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }
}