using System.Security.Cryptography;
using System.Text;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Mcp;

/// <summary>Stores personal MCP API keys; the plaintext is returned once at creation and never persisted.</summary>
public sealed class McpApiKeyRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, DbSessionContext session)
{
    public const string KeyPrefix = "dndmcp_";
    private const int PrefixLength = 12;
    public static readonly TimeSpan TouchInterval = TimeSpan.FromMinutes(1);

    public static string Hash(string plaintext) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(plaintext)));

    public async Task<(McpApiKey Key, string Plaintext)> CreateAsync(long userId, string name)
    {
        var plaintext = KeyPrefix + Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var key = new McpApiKey
        {
            UserId = userId,
            Name = name,
            KeyHash = Hash(plaintext),
            Prefix = plaintext[..PrefixLength],
            CreatedAt = time.GetUtcNow(),
        };
        await using var db = await dbf.CreateDbContextAsync();
        db.McpApiKeys.Add(key);
        await db.SaveChangesAsync();
        return (key, plaintext);
    }

    public async Task<IReadOnlyList<McpApiKey>> ListAsync(long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.McpApiKeys.AsNoTracking()
            .Where(k => k.UserId == userId)
            .OrderByDescending(k => k.CreatedAt).ThenByDescending(k => k.Id)
            .ToListAsync();
    }

    public async Task<bool> RevokeAsync(long keyId, long userId)
    {
        await using var db = await dbf.CreateDbContextAsync();
        var now = time.GetUtcNow();
        var rows = await db.McpApiKeys
            .Where(k => k.Id == keyId && k.UserId == userId && k.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(k => k.RevokedAt, now));
        return rows > 0;
    }

    public async Task<McpApiKey?> FindActiveByPlaintextAsync(string plaintext)
    {
        var hash = Hash(plaintext);
        // The caller is not known until the key is found, so the lookup reads across users.
        using var system = session.EnterSystemMode("mcp-key-lookup");
        await using var db = await dbf.CreateDbContextAsync();
        return await db.McpApiKeys.AsNoTracking()
            .FirstOrDefaultAsync(k => k.KeyHash == hash && k.RevokedAt == null);
    }

    public async Task TouchAsync(long keyId)
    {
        using var system = session.EnterSystemMode("mcp-key-touch", quiet: true);
        await using var db = await dbf.CreateDbContextAsync();
        var now = time.GetUtcNow();
        var threshold = now - TouchInterval;
        await db.McpApiKeys
            .Where(k => k.Id == keyId && (k.LastUsedAt == null || k.LastUsedAt <= threshold))
            .ExecuteUpdateAsync(s => s.SetProperty(k => k.LastUsedAt, now));
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}