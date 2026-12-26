using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Resolution;

/// <summary>One bonus of a facility as the books give it. <see cref="Text"/> is the book's own words.</summary>
public sealed record BastionBonus(
    string Facility, string Key, string Name, BonusWhen When, string? Option, int? Days, int? Uses, BonusEffect Effect,
    bool OddRollOnly, bool BackOnLongRest, string Text);

/// <summary>What the Bastion facilities of the books give a hero.</summary>
public sealed class BastionBonusBook
{
    private readonly Dictionary<string, BastionBonus> _byKey;

    public BastionBonusBook(IEnumerable<BastionBonus> bonuses)
    {
        All = [.. bonuses.OrderBy(b => b.Facility, StringComparer.Ordinal).ThenBy(b => b.Key, StringComparer.Ordinal)];
        _byKey = All.DistinctBy(b => b.Key).ToDictionary(b => b.Key, StringComparer.Ordinal);
    }

    public static BastionBonusBook Empty { get; } = new([]);

    public IReadOnlyList<BastionBonus> All { get; }

    public BastionBonus? Find(string key) => _byKey.GetValueOrDefault(key);

    /// <summary>The bonuses of the facilities of those names given at <paramref name="when"/>.</summary>
    public IEnumerable<BastionBonus> For(IEnumerable<string> facilities, BonusWhen when)
    {
        var names = facilities.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return All.Where(b => b.When == when && names.Contains(b.Facility));
    }

    /// <summary>A projected row; its <see cref="BastionBonusRow.EffectJson"/> is the whole
    /// <see cref="CanonicalBastionBonus"/>.</summary>
    public static BastionBonus Read(BastionBonusRow row)
    {
        var listed = JsonSerializer.Deserialize<CanonicalBastionBonus>(row.EffectJson)!;
        return new BastionBonus(
            row.Facility, row.Key, row.Name, listed.When, row.Option, row.Days, row.Uses, listed.Effect,
            listed.OddRollOnly, listed.BackOnLongRest, row.Text);
    }
}

public interface IBastionBonusSource
{
    Task<BastionBonusBook> GetAsync(CancellationToken ct);
}

/// <summary>The projected bonuses. Kept in the "levelup" cache, which a book change and a projection empty.</summary>
public sealed class BastionBonusSource(IDbContextFactory<AppDbContext> dbf, IFusionCache cache) : IBastionBonusSource
{
    public async Task<BastionBonusBook> GetAsync(CancellationToken ct) =>
        await cache.GetOrSetAsync<BastionBonusBook>("bastionbonuses", async (ctx, token) =>
        {
            await using var db = await dbf.CreateDbContextAsync(token);
            var rows = await db.BastionBonuses.AsNoTracking().ToListAsync(token);
            // No rows may only mean the rule tables are not rebuilt yet.
            if (rows.Count == 0) ctx.Options.Duration = FeatureUseSource.EmptyDuration;
            return new BastionBonusBook(rows.OrderBy(r => r.SourceBook, StringComparer.Ordinal)
                .Select(BastionBonusBook.Read));
        }, token: ct) ?? BastionBonusBook.Empty;
}