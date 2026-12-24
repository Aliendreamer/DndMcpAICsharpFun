using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Resolution;

/// <summary>A use with its entity resolved and <c>Column</c> already turned into <c>ByLevel</c> (unlimited = -1).
/// <paramref name="ClassName"/> is the subclass's class.</summary>
public sealed record FeatureUse(CanonicalFeatureUse Use, EntityType EntityType, string EntityName, string? ClassName);

public interface IFeatureUseSource
{
    Task<IReadOnlyList<FeatureUse>> ListAsync(DndVersion edition, CancellationToken ct);
}

/// <summary>The projected uses of an edition. Kept in the "levelup" cache, which a book change and a projection empty.</summary>
public sealed class FeatureUseSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache, TimeSpan? emptyDuration = null)
    : IFeatureUseSource
{
    public static readonly TimeSpan EmptyDuration = TimeSpan.FromSeconds(30);

    internal static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public async Task<IReadOnlyList<FeatureUse>> ListAsync(DndVersion edition, CancellationToken ct) =>
        await cache.GetOrSetAsync<IReadOnlyList<FeatureUse>>($"featureuses:{edition}", async (ctx, token) =>
        {
            await using var db = await dbf.CreateDbContextAsync(token);
            var name = edition.ToString();
            var rows = await db.FeatureUses.AsNoTracking().Where(u => u.Edition == name).OrderBy(u => u.Key)
                .Select(u => u.UseJson).ToListAsync(token);
            // An empty list may only mean the rule tables are not rebuilt yet.
            if (rows.Count == 0) ctx.Options.Duration = emptyDuration ?? EmptyDuration;
            return [.. rows.Select(json => JsonSerializer.Deserialize<FeatureUse>(json, Json)!)];
        }, token: ct) ?? [];
}
