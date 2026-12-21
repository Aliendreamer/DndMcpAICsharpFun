using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>One loadout as the panel shows it.</summary>
public sealed record SpellLoadoutView(long Id, string Name, IReadOnlyList<string> Spells, bool IsActive);

/// <summary>The outcome of a loadout change: <see cref="Error"/> is null on success (<see cref="Id"/> is the loadout), else
/// the refusal message.</summary>
public sealed record LoadoutResult(long? Id, string? Error);

/// <summary>
/// A hero's spell loadouts. Row-level security decides who reads (whoever can read the hero's snapshots) and who writes
/// (the hero's owner while the campaign is live); a refusal reads as <see cref="NotAllowed"/>, never as an error.
/// </summary>
public sealed class HeroSpellLoadoutRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    public const int MaxLoadoutsPerHero = 10;
    public const int MaxSpellsPerLoadout = 100;
    public const int MaxNameLength = 60;

    public const string NameRequired = "Give the loadout a name.";
    public const string NameTooLong = "A loadout name is at most 60 characters.";
    public const string NameTaken = "This hero already has a loadout with that name.";
    public const string TooManyLoadouts = "A hero can have at most 10 loadouts.";
    public const string TooManySpells = "A loadout can hold at most 100 spells.";
    public const string NotAllowed = "You cannot change this hero's loadouts.";
    public const string NotFound = "That loadout does not exist.";
    public const string Busy = "Another change was made at the same time; try again.";

    private const string InsufficientPrivilege = "42501";
    private const string ForeignKeyViolation = "23503";
    private const string UniqueViolation = "23505";

    public static string UnknownSpell(string spell) => $"{spell} is not one of this hero's known spells.";

    private static LoadoutResult Fail(string error) => new(null, error);

    /// <summary>The hero's loadouts, oldest first; empty when the caller cannot see the hero.</summary>
    public async Task<IReadOnlyList<SpellLoadoutView>> ListAsync(long heroId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var rows = await db.HeroSpellLoadouts.AsNoTracking()
            .Where(l => l.HeroId == heroId).OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).ToListAsync(ct);
        return rows.Select(l => new SpellLoadoutView(l.Id, l.Name, l.Spells, l.IsActive)).ToList();
    }

    public Task<LoadoutResult> CreateAsync(long heroId, string name, IReadOnlyList<string> spells, CancellationToken ct) =>
        Guard(heroId, async () =>
        {
            var (trimmed, nameError) = CheckName(name);
            if (nameError is not null) return Fail(nameError);
            await using var db = await dbf.CreateDbContextAsync(ct);
            var (stored, spellError) = await CheckSpellsAsync(db, heroId, spells, ct);
            if (spellError is not null) return Fail(spellError);

            return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear();
                await using var tx = await db.Database.BeginTransactionAsync(ct);
                // One creator per hero at a time, so the count below cannot be raced past the limit.
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({heroId})", ct);
                var names = await db.HeroSpellLoadouts.Where(l => l.HeroId == heroId).Select(l => l.Name).ToListAsync(ct);
                if (names.Count >= MaxLoadoutsPerHero) return Fail(TooManyLoadouts);
                if (names.Any(n => string.Equals(n, trimmed, StringComparison.OrdinalIgnoreCase))) return Fail(NameTaken);

                var row = new HeroSpellLoadout
                {
                    HeroId = heroId, Name = trimmed, Spells = stored, CreatedAt = time.GetUtcNow().UtcDateTime,
                };
                db.HeroSpellLoadouts.Add(row);
                await db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
                return new LoadoutResult(row.Id, null);
            });
        }, ct);

    public Task<LoadoutResult> RenameAsync(long loadoutId, string name, CancellationToken ct) =>
        GuardLoadout(loadoutId, async heroId =>
        {
            var (trimmed, nameError) = CheckName(name);
            if (nameError is not null) return Fail(nameError);
            await using var db = await dbf.CreateDbContextAsync(ct);
            var taken = await db.HeroSpellLoadouts.AnyAsync(
                l => l.HeroId == heroId && l.Id != loadoutId && l.Name.ToLower() == trimmed.ToLower(), ct);
            if (taken) return Fail(NameTaken);
            var n = await db.HeroSpellLoadouts.Where(l => l.Id == loadoutId)
                .ExecuteUpdateAsync(s => s.SetProperty(l => l.Name, trimmed), ct);
            return n == 0 ? Fail(NotAllowed) : new LoadoutResult(loadoutId, null);
        }, ct);

    public Task<LoadoutResult> SetSpellsAsync(long loadoutId, IReadOnlyList<string> spells, CancellationToken ct) =>
        GuardLoadout(loadoutId, async heroId =>
        {
            await using var db = await dbf.CreateDbContextAsync(ct);
            var (stored, spellError) = await CheckSpellsAsync(db, heroId, spells, ct);
            if (spellError is not null) return Fail(spellError);
            var row = await db.HeroSpellLoadouts.FirstOrDefaultAsync(l => l.Id == loadoutId, ct);
            if (row is null) return Fail(NotFound);
            // Unchanged spells write nothing, and 0 rows below would read as a refusal. No Id: nothing to announce.
            if (row.Spells.SequenceEqual(stored)) return new LoadoutResult(null, null);
            row.Spells = stored;
            var n = await db.SaveChangesAsync(ct);
            return n == 0 ? Fail(NotAllowed) : new LoadoutResult(loadoutId, null);
        }, ct);

    public Task<LoadoutResult> DeleteAsync(long loadoutId, CancellationToken ct) =>
        GuardLoadout(loadoutId, async _ =>
        {
            await using var db = await dbf.CreateDbContextAsync(ct);
            var n = await db.HeroSpellLoadouts.Where(l => l.Id == loadoutId).ExecuteDeleteAsync(ct);
            return n == 0 ? Fail(NotAllowed) : new LoadoutResult(loadoutId, null);
        }, ct);

    /// <summary>Makes this loadout the hero's only active one, in one transaction.</summary>
    public Task<LoadoutResult> ActivateAsync(long loadoutId, CancellationToken ct) =>
        GuardLoadout(loadoutId, async heroId =>
        {
            await using var db = await dbf.CreateDbContextAsync(ct);
            return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                await using var tx = await db.Database.BeginTransactionAsync(ct);
                await db.HeroSpellLoadouts.Where(l => l.HeroId == heroId && l.IsActive && l.Id != loadoutId)
                    .ExecuteUpdateAsync(s => s.SetProperty(l => l.IsActive, false), ct);
                var n = await db.HeroSpellLoadouts.Where(l => l.Id == loadoutId)
                    .ExecuteUpdateAsync(s => s.SetProperty(l => l.IsActive, true), ct);
                if (n == 0) return Fail(NotAllowed);
                await tx.CommitAsync(ct);
                return new LoadoutResult(loadoutId, null);
            });
        }, ct);

    /// <summary>Leaves the hero with no active loadout. The result's Id is the loadout switched off (null when none was active).</summary>
    public Task<LoadoutResult> DeactivateAsync(long heroId, CancellationToken ct) =>
        Guard(heroId, async () =>
        {
            await using var db = await dbf.CreateDbContextAsync(ct);
            var active = await db.HeroSpellLoadouts.AsNoTracking().Where(l => l.HeroId == heroId && l.IsActive)
                .Select(l => (long?)l.Id).FirstOrDefaultAsync(ct);
            if (active is null) return new LoadoutResult(null, null); // nothing to switch off: no change, no announcement
            var n = await db.HeroSpellLoadouts.Where(l => l.Id == active).ExecuteUpdateAsync(s => s.SetProperty(l => l.IsActive, false), ct);
            return n == 0 ? Fail(NotAllowed) : new LoadoutResult(active, null);
        }, ct);

    private static (string Name, string? Error) CheckName(string? name)
    {
        var trimmed = (name ?? "").Trim();
        if (trimmed.Length == 0) return ("", NameRequired);
        return trimmed.Length > MaxNameLength ? (trimmed, NameTooLong) : (trimmed, null);
    }

    /// <summary>The spells with the sheet's spelling, or the refusal. Duplicates collapse.</summary>
    private static async Task<(List<string> Stored, string? Error)> CheckSpellsAsync(
        AppDbContext db, long heroId, IReadOnlyList<string> spells, CancellationToken ct)
    {
        var known = await KnownSpellsAsync(db, heroId, ct);
        var stored = new List<string>();
        foreach (var spell in spells)
        {
            var match = known.FirstOrDefault(k => string.Equals(k, spell.Trim(), StringComparison.OrdinalIgnoreCase));
            if (match is null) return ([], UnknownSpell(spell));
            if (!stored.Contains(match)) stored.Add(match);
        }

        return stored.Count > MaxSpellsPerLoadout ? ([], TooManySpells) : (stored, null);
    }

    private static async Task<List<string>> KnownSpellsAsync(AppDbContext db, long heroId, CancellationToken ct)
    {
        var sheet = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == heroId)
            .OrderByDescending(s => s.CreatedAt).Select(s => s.Sheet).FirstOrDefaultAsync(ct);
        return sheet?.SpellsKnown ?? [];
    }

    private async Task<LoadoutResult> GuardLoadout(long loadoutId, Func<long, Task<LoadoutResult>> run, CancellationToken ct)
    {
        long heroId;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            var found = await db.HeroSpellLoadouts.AsNoTracking().Where(l => l.Id == loadoutId)
                .Select(l => (long?)l.HeroId).FirstOrDefaultAsync(ct);
            if (found is null) return Fail(NotFound);
            heroId = found.Value;
        }

        return await Guard(heroId, () => run(heroId), ct);
    }

    /// <summary>Runs a write, turns a database refusal into a message and announces after a successful commit.</summary>
    private async Task<LoadoutResult> Guard(long heroId, Func<Task<LoadoutResult>> write, CancellationToken ct)
    {
        LoadoutResult result;
        try
        {
            result = await write();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Row-level security hid the row, so the update matched nothing.
            return Fail(NotAllowed);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: UniqueViolation } pg)
        {
            return Fail(pg.ConstraintName?.Contains("Active", StringComparison.Ordinal) == true ? Busy : NameTaken);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: InsufficientPrivilege or ForeignKeyViolation })
        {
            return Fail(NotAllowed);
        }
        catch (PostgresException e) when (e.SqlState is UniqueViolation)
        {
            return Fail(e.ConstraintName?.Contains("Active", StringComparison.Ordinal) == true ? Busy : NameTaken);
        }
        catch (PostgresException e) when (e.SqlState is InsufficientPrivilege or ForeignKeyViolation)
        {
            return Fail(NotAllowed);
        }

        if (result.Error is null && result.Id is not null) await AnnounceAsync(heroId, ct);
        return result;
    }

    private async Task AnnounceAsync(long heroId, CancellationToken ct)
    {
        if (live is null) return;
        await using var db = await dbf.CreateDbContextAsync(ct);
        var campaignId = await db.Heroes.AsNoTracking().Where(h => h.Id == heroId)
            .Select(h => h.CampaignId).FirstOrDefaultAsync(ct);
        if (campaignId is { } c) live.CampaignChanged(c, CampaignPart.Party, heroId);
    }
}
