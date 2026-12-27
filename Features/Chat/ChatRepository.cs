using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>The end of a conversation; <paramref name="OlderUserTurns"/> are the user's own among the older ones.</summary>
public sealed record RecentHistory(IReadOnlyList<ChatTurn> Turns, int Older, int OlderUserTurns);

/// <summary>Persists and replays chat conversation turns.</summary>
public sealed class ChatRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time)
{
    public async Task AddAsync(ChatTurn turn)
    {
        await using var db = await dbf.CreateDbContextAsync();
        turn.CreatedAt = time.GetUtcNow().UtcDateTime;
        db.ChatTurns.Add(turn);
        await db.SaveChangesAsync();
    }

    /// <summary>The game of the user's newest turn; null without turns.</summary>
    public async Task<GameSystem?> LastGameAsync(long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.ChatTurns.AsNoTracking()
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id)
            .Select(m => (GameSystem?)m.GameSystem)
            .FirstOrDefaultAsync();
    }

    public async Task<List<ChatTurn>> GetHistoryAsync(long userId, GameSystem game, long? campaignId = null, long? heroId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.ChatTurns.AsNoTracking()
            .Where(m => m.UserId == userId && m.GameSystem == game && m.CampaignId == campaignId && m.HeroId == heroId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();
    }

    /// <summary>The newest <paramref name="take"/> turns of a conversation, oldest first, and how many older ones there are.</summary>
    public async Task<RecentHistory> GetRecentHistoryAsync(
        long userId, GameSystem game, int take, long? campaignId = null, long? heroId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var scope = db.ChatTurns.AsNoTracking()
            .Where(m => m.UserId == userId && m.GameSystem == game && m.CampaignId == campaignId && m.HeroId == heroId);
        var turns = await scope.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id).Take(take).ToListAsync();
        turns.Reverse();
        if (turns.Count < take) return new RecentHistory(turns, 0, 0);

        var oldest = turns.Count > 0 ? turns[0] : null;
        var older = oldest is null
            ? scope
            : scope.Where(m => m.CreatedAt < oldest.CreatedAt || m.CreatedAt == oldest.CreatedAt && m.Id < oldest.Id);
        return new RecentHistory(turns, await older.CountAsync(), await older.CountAsync(m => m.Role == "user"));
    }

    /// <summary>Permanently deletes a user's chat turns and notes for the given conversation scope.</summary>
    public async Task DeleteConversationAsync(long userId, GameSystem game, long? campaignId = null, long? heroId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        await db.ChatTurns
            .Where(m => m.UserId == userId && m.GameSystem == game && m.CampaignId == campaignId && m.HeroId == heroId)
            .ExecuteDeleteAsync();
        await db.ChatNotes
            .Where(n => n.UserId == userId && n.GameSystem == game && n.CampaignId == campaignId && n.HeroId == heroId)
            .ExecuteDeleteAsync();
    }

    public async Task<ChatNotes?> GetNotesAsync(long userId, GameSystem game, long? campaignId = null, long? heroId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.ChatNotes.AsNoTracking()
            .FirstOrDefaultAsync(n => n.UserId == userId && n.GameSystem == game && n.CampaignId == campaignId && n.HeroId == heroId);
    }

    /// <summary>Inserts or replaces the scope's single notes row.</summary>
    public async Task SaveNotesAsync(
        long userId, GameSystem game, string notes, int coveredMessages, long? campaignId = null, long? heroId = null)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var row = await db.ChatNotes
            .FirstOrDefaultAsync(n => n.UserId == userId && n.GameSystem == game && n.CampaignId == campaignId && n.HeroId == heroId);
        if (row is null)
        {
            row = new ChatNotes { UserId = userId, GameSystem = game, CampaignId = campaignId, HeroId = heroId };
            db.ChatNotes.Add(row);
        }
        row.Notes = notes;
        row.CoveredMessages = coveredMessages;
        row.UpdatedAt = time.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync();
    }
}