using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Stash;

public sealed record StashLine(long Id, string Name, int Quantity);

public sealed record StashView(Coins Coins, IReadOnlyList<StashLine> Items, bool CanChange);

/// <summary>What goes into the stash.</summary>
public sealed record StashItem(string Name, int Quantity);

public enum StashResult
{
    Done, NotAllowed, NotEnough, TooMany, BadAmount, InFight, HeroNotActive, Unreadable, Changed, PurseFull,
}

/// <summary>What the Party tab reads and writes of the stash.</summary>
public interface IStashSource
{
    Task<StashView?> ReadAsync(long campaignId, CancellationToken ct);
    Task<StashResult> PutAsync(long campaignId, Coins coins, IReadOnlyList<StashItem> items, CancellationToken ct);
    Task<StashResult> TakeAsync(long campaignId, Coins coins, long? itemId, int quantity, CancellationToken ct);
    Task<StashResult> HandOutAsync(
        long campaignId, long heroId, Coins coins, long? itemId, int quantity, CancellationToken ct);
}

/// <summary>
/// A campaign's party stash. Row-level security says who reads it and who writes it. Every write holds the stash's row
/// until it ends, so two of them never move the same thing; it writes its log entry in the same transaction. A look-only
/// session throws <c>LookOnlyException</c>.
/// </summary>
public sealed class StashRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider clock, ILiveAnnouncer? live = null) : IStashSource
{
    private readonly CampaignWriter _write = new(dbf, live);

    private sealed record Rights(bool Reads, bool Changes);

    /// <summary>Null for who is not a member (a watcher of a public campaign is not one) and not an admin.</summary>
    public async Task<StashView?> ReadAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var rights = await RightsAsync(db, campaignId, ct);
        if (!rights.Reads) return null;

        var coins = (await db.CampaignStashes.AsNoTracking()
            .FirstOrDefaultAsync(s => s.CampaignId == campaignId, ct))?.Coins ?? new Coins();
        var items = await db.CampaignStashItems.AsNoTracking().Where(i => i.CampaignId == campaignId)
            .OrderBy(i => i.Id).Select(i => new StashLine(i.Id, i.Name, i.Quantity)).ToListAsync(ct);
        return new StashView(coins, items, rights.Changes);
    }

    public async Task<StashResult> PutAsync(
        long campaignId, Coins coins, IReadOnlyList<StashItem> items, CancellationToken ct) =>
        await WriteAsync(campaignId, null, async db =>
        {
            var put = await PutInAsync(db, campaignId, coins, items, ct);
            if (put != StashResult.Done) return put;
            List<StashItem> named = [.. items.Select(i => i with { Name = i.Name.Trim() })];
            await LogAsync(db, campaignId, new StashLogPayload(StashMove.In, coins, named, null), ct);
            return StashResult.Done;
        }, ct);

    public async Task<StashResult> TakeAsync(
        long campaignId, Coins coins, long? itemId, int quantity, CancellationToken ct)
    {
        if (!Moves(coins, itemId, quantity)) return StashResult.BadAmount;
        return await WriteAsync(campaignId, null, async db =>
        {
            if (await LockStashAsync(db, campaignId, ct) is not { } stash) return StashResult.NotAllowed;
            var (refusal, taken) = await TakeOutAsync(db, stash, coins, itemId, quantity, ct);
            if (refusal != StashResult.Done) return refusal;
            await LogAsync(db, campaignId, new StashLogPayload(StashMove.Out, coins, taken, null), ct);
            return StashResult.Done;
        }, ct);
    }

    /// <summary>The order of the locks: the campaign's fight lock (7007), the stash's row, then the hero's.</summary>
    public async Task<StashResult> HandOutAsync(
        long campaignId, long heroId, Coins coins, long? itemId, int quantity, CancellationToken ct)
    {
        if (!Moves(coins, itemId, quantity)) return StashResult.BadAmount;
        return await WriteAsync(campaignId, heroId, async db =>
        {
            await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7007, {(int)campaignId})", ct);
            if (await LockStashAsync(db, campaignId, ct) is not { } stash) return StashResult.NotAllowed;
            var (refusal, taken) = await TakeOutAsync(db, stash, coins, itemId, quantity, ct);
            if (refusal != StashResult.Done) return refusal;

            var row = await HeroStateAccess.LockAsync(db, heroId, ct);
            var hero = await HeroStateAccess.HeroAsync(db, heroId, ct);
            if (row is null || hero is null || hero.CampaignId != campaignId) return StashResult.NotAllowed;
            if (hero.Standing != HeroStanding.Active) return StashResult.HeroNotActive;
            if (await HeroStateAccess.InFightAsync(db, heroId, ct)) return StashResult.InFight;
            if (hero.Sheet.Unreadable) return StashResult.Unreadable;

            // Adding coins asks the books for nothing.
            var books = new HeroBooks(new Dictionary<string, int?>(), [], hero.Edition);
            var next = row;
            foreach (var coin in Enum.GetValues<Coin>().Where(c => coins.Of(c) > 0))
            {
                var (changed, full) = HeroStateRules.Apply(
                    hero.Sheet, next, new HeroStep.AddCoins(coin, coins.Of(coin)), books);
                if (full != StepRefusal.None) return StashResult.PurseFull;
                next = changed;
            }

            await HeroStateAccess.SaveAsync(db, row, next, clock, ct);
            if (taken.Count > 0)
            {
                var received = await ReceiveAsync(db, heroId, taken, ct);
                if (received != StashResult.Done) return received;
            }

            await LogAsync(db, campaignId, new StashLogPayload(StashMove.ToHero, coins, taken, hero.Name), ct);
            return StashResult.Done;
        }, ct);
    }

    /// <summary>
    /// Puts coins and items into the stash inside the caller's transaction, without a log entry. An item joins the line
    /// of its name. Anything but <see cref="StashResult.Done"/> has written no coin and no item.
    /// </summary>
    internal static async Task<StashResult> PutInAsync(
        AppDbContext db, long campaignId, Coins coins, IReadOnlyList<StashItem> items, CancellationToken ct)
    {
        var bad = items.Any(i => string.IsNullOrWhiteSpace(i.Name)
            || i.Name.Trim().Length > CampaignStashItem.MaxName
            || i.Quantity is < 1 or > CampaignStashItem.MaxQuantity);
        if (bad || Negative(coins) || (coins == new Coins() && items.Count == 0)) return StashResult.BadAmount;
        if (await LockStashAsync(db, campaignId, ct) is not { } stash) return StashResult.NotAllowed;

        var sum = stash.Coins;
        foreach (var coin in Enum.GetValues<Coin>())
        {
            var total = (long)sum.Of(coin) + coins.Of(coin);
            if (total > Coins.Max) return StashResult.TooMany;
            sum = sum.With(coin, (int)total);
        }

        // The database's clock: a caller's transaction brings none.
        var now = await db.Database.SqlQuery<DateTime>($"""SELECT clock_timestamp() AS "Value" """).SingleAsync(ct);
        var lines = await db.CampaignStashItems.AsTracking().Where(i => i.CampaignId == campaignId)
            .OrderBy(i => i.Id).ToListAsync(ct);
        var added = new List<CampaignStashItem>();
        var quantities = lines.ToDictionary(l => l, l => l.Quantity);
        foreach (var item in items)
        {
            var name = item.Name.Trim();
            var line = lines.Concat(added)
                .FirstOrDefault(l => string.Equals(l.Name, name, StringComparison.OrdinalIgnoreCase));
            if (line is null)
            {
                line = new CampaignStashItem { CampaignId = campaignId, Name = name, AddedAt = now };
                added.Add(line);
                quantities[line] = 0;
            }

            quantities[line] += item.Quantity;
            if (quantities[line] > CampaignStashItem.MaxQuantity) return StashResult.TooMany;
        }

        if (added.Count > 0 && lines.Count + added.Count > CampaignStashItem.MaxLines) return StashResult.TooMany;

        foreach (var (line, quantity) in quantities) line.Quantity = quantity;
        db.CampaignStashItems.AddRange(added);
        stash.Coins = sum;
        stash.UpdatedAt = now;
        await db.SaveChangesAsync(ct);
        return StashResult.Done;
    }

    private static bool Negative(Coins coins) => Enum.GetValues<Coin>().Any(c => coins.Of(c) < 0);

    /// <summary>Whether a take or a hand-out names something to move.</summary>
    private static bool Moves(Coins coins, long? itemId, int quantity) =>
        !Negative(coins) && (itemId is null ? coins != new Coins() : quantity > 0);

    private static Task<Rights> RightsAsync(AppDbContext db, long campaignId, CancellationToken ct) =>
        db.Database.SqlQuery<Rights>($"""
            SELECT app_is_admin() OR app_campaign_belongs({campaignId}) AS "Reads",
                   NOT app_campaign_archived({campaignId})
                   AND COALESCE(app_campaign_role({campaignId}) IN ('Owner','CoDm'), false) AS "Changes"
            """).SingleAsync(ct);

    /// <summary>The stash's row, made if there is none and held until the transaction ends; null for who may not change
    /// the stash.</summary>
    private static async Task<CampaignStash?> LockStashAsync(AppDbContext db, long campaignId, CancellationToken ct)
    {
        // Asked first: a refused insert would end the caller's transaction.
        if (!(await RightsAsync(db, campaignId, ct)).Changes) return null;
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "CampaignStashes" ("CampaignId", "UpdatedAt", "Coins_Copper", "Coins_Silver",
                   "Coins_Electrum", "Coins_Gold", "Coins_Platinum")
            VALUES ({campaignId}, clock_timestamp(), 0, 0, 0, 0, 0) ON CONFLICT DO NOTHING
            """, ct);
        var rows = await db.CampaignStashes
            .FromSql($"""SELECT * FROM "CampaignStashes" WHERE "CampaignId" = {campaignId} FOR UPDATE""")
            .AsTracking().ToListAsync(ct);
        return rows.SingleOrDefault();
    }

    /// <summary>Takes coins and a quantity of one line off the locked stash; nothing is taken unless all of it is there.
    /// </summary>
    private async Task<(StashResult Result, IReadOnlyList<StashItem> Items)> TakeOutAsync(
        AppDbContext db, CampaignStash stash, Coins coins, long? itemId, int quantity, CancellationToken ct)
    {
        var line = itemId is { } id
            ? await db.CampaignStashItems.AsTracking()
                .FirstOrDefaultAsync(i => i.Id == id && i.CampaignId == stash.CampaignId, ct)
            : null;
        if (itemId is not null && (line is null || line.Quantity < quantity)) return (StashResult.NotEnough, []);
        if (Enum.GetValues<Coin>().Any(c => coins.Of(c) > stash.Coins.Of(c))) return (StashResult.NotEnough, []);

        var left = stash.Coins;
        foreach (var coin in Enum.GetValues<Coin>()) left = left.With(coin, left.Of(coin) - coins.Of(coin));
        stash.Coins = left;
        stash.UpdatedAt = clock.GetUtcNow().UtcDateTime;
        List<StashItem> taken = [];
        if (line is not null)
        {
            taken.Add(new StashItem(line.Name, quantity));
            if (line.Quantity == quantity) db.CampaignStashItems.Remove(line);
            else line.Quantity -= quantity;
        }

        await db.SaveChangesAsync(ct);
        return (StashResult.Done, taken);
    }

    /// <summary>The items on the hero's sheet, through the checked database function.</summary>
    private static async Task<StashResult> ReceiveAsync(
        AppDbContext db, long heroId, IReadOnlyList<StashItem> items, CancellationToken ct)
    {
        var newest = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == heroId)
            .OrderByDescending(s => s.CreatedAt).Select(s => s.Id).FirstOrDefaultAsync(ct);
        var lines = JsonSerializer.Serialize(items.Select(i => new { i.Name, i.Quantity, Secret = false }));
        var answer = Enum.Parse<GiftResult>(await db.Database
            .SqlQuery<string>($"""SELECT app_hero_receive({heroId}, {newest}, {lines}::jsonb, 0) AS "Value" """)
            .SingleAsync(ct));
        return answer switch
        {
            GiftResult.Given => StashResult.Done,
            GiftResult.InFight => StashResult.InFight,
            GiftResult.Changed => StashResult.Changed,
            GiftResult.Unreadable => StashResult.Unreadable,
            _ => StashResult.NotAllowed,
        };
    }

    private async Task LogAsync(AppDbContext db, long campaignId, StashLogPayload payload, CancellationToken ct)
    {
        db.CampaignLogEntries.Add(new CampaignLogEntry
        {
            CampaignId = campaignId,
            UserId = await db.Database.SqlQuery<long>($"""SELECT app_user_id() AS "Value" """).SingleAsync(ct),
            Kind = CampaignLogKind.Stash,
            CreatedAt = clock.GetUtcNow().UtcDateTime,
            PayloadJson = JsonSerializer.Serialize(payload),
        });
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Runs the move in one transaction, kept only when it is <see cref="StashResult.Done"/>.</summary>
    /// <param name="heroId">The hero that got something, told too.</param>
    private async Task<StashResult> WriteAsync(
        long campaignId, long? heroId, Func<AppDbContext, Task<StashResult>> move, CancellationToken ct)
    {
        var refused = StashResult.NotAllowed;
        var written = await _write.RunOnceInTransactionAsync(async db =>
        {
            refused = await move(db);
            return refused == StashResult.Done ? Change.Done(true) : Change.Nothing<bool>();
        }, _ =>
        {
            List<LiveSignal> signals =
            [
                LiveSignal.Campaign(campaignId, CampaignPart.Stash),
                LiveSignal.Campaign(campaignId, CampaignPart.Log),
            ];
            if (heroId is { } id) signals.Add(LiveSignal.Campaign(campaignId, CampaignPart.Party, id));
            return signals;
        }, ct);

        return written switch
        {
            Saved<bool> => StashResult.Done,
            NothingToChange => refused,
            _ => StashResult.NotAllowed,
        };
    }
}