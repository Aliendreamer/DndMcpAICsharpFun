using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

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
    private readonly CampaignWriter _write = new(dbf, live);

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

    public async Task<LoadoutResult> CreateAsync(long heroId, string name, IReadOnlyList<string> spells, CancellationToken ct)
    {
        var (trimmed, nameError) = CheckName(name);
        if (nameError is not null) return Fail(nameError);
        string? error = null;
        return await SettleAsync(heroId, _write.RunInTransactionAsync(
            async db =>
            {
                var (stored, spellError) = await CheckSpellsAsync(db, heroId, spells, ct);
                if (spellError is not null) return Stop(out error, spellError);

                // One creator per hero at a time, so the count below cannot be raced past the limit.
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({heroId})", ct);
                var names = await db.HeroSpellLoadouts.Where(l => l.HeroId == heroId).Select(l => l.Name).ToListAsync(ct);
                if (names.Count >= MaxLoadoutsPerHero) return Stop(out error, TooManyLoadouts);
                if (names.Any(n => string.Equals(n, trimmed, StringComparison.OrdinalIgnoreCase))) return Stop(out error, NameTaken);

                var row = new HeroSpellLoadout
                {
                    HeroId = heroId,
                    Name = trimmed,
                    Spells = stored,
                    CreatedAt = time.GetUtcNow().UtcDateTime,
                };
                db.HeroSpellLoadouts.Add(row);
                await db.SaveChangesAsync(ct);
                return Change.Done(row.Id);
            },
            NoSignal, ct), () => error, ct);
    }

    public Task<LoadoutResult> RenameAsync(long loadoutId, string name, CancellationToken ct) =>
        ForLoadoutAsync(loadoutId, async heroId =>
        {
            var (trimmed, nameError) = CheckName(name);
            if (nameError is not null) return Fail(nameError);
            string? error = null;
            return await SettleAsync(heroId, _write.RunAsync(
                async db =>
                {
                    var taken = await db.HeroSpellLoadouts.AnyAsync(
                        l => l.HeroId == heroId && l.Id != loadoutId && l.Name.ToLower() == trimmed.ToLower(), ct);
                    if (taken) return Stop(out error, NameTaken);
                    var n = await db.HeroSpellLoadouts.Where(l => l.Id == loadoutId)
                        .ExecuteUpdateAsync(s => s.SetProperty(l => l.Name, trimmed), ct);
                    return Change.Rows(n, loadoutId);
                },
                NoSignal, ct), () => error, ct);
        }, ct);

    public Task<LoadoutResult> SetSpellsAsync(long loadoutId, IReadOnlyList<string> spells, CancellationToken ct) =>
        ForLoadoutAsync(loadoutId, heroId =>
        {
            string? error = null;
            return SettleAsync(heroId, _write.RunAsync(
                async db =>
                {
                    var (stored, spellError) = await CheckSpellsAsync(db, heroId, spells, ct);
                    if (spellError is not null) return Stop(out error, spellError);
                    var row = await db.HeroSpellLoadouts.FirstOrDefaultAsync(l => l.Id == loadoutId, ct);
                    if (row is null) return Stop(out error, NotFound);
                    // Unchanged spells write nothing, and 0 rows below would read as a refusal.
                    if (row.Spells.SequenceEqual(stored)) return Change.Nothing<long>();
                    row.Spells = stored;
                    return Change.Rows(await db.SaveChangesAsync(ct), loadoutId);
                },
                NoSignal, ct), () => error, ct);
        }, ct);

    public Task<LoadoutResult> DeleteAsync(long loadoutId, CancellationToken ct) =>
        ForLoadoutAsync(loadoutId, heroId => SettleAsync(heroId, _write.RunAsync(
            async db => Change.Rows(
                await db.HeroSpellLoadouts.Where(l => l.Id == loadoutId).ExecuteDeleteAsync(ct), loadoutId),
            NoSignal, ct), NoError, ct), ct);

    /// <summary>Makes this loadout the hero's only active one, in one transaction.</summary>
    public Task<LoadoutResult> ActivateAsync(long loadoutId, CancellationToken ct) =>
        ForLoadoutAsync(loadoutId, heroId => SettleAsync(heroId, _write.RunInTransactionAsync(
            async db =>
            {
                await db.HeroSpellLoadouts.Where(l => l.HeroId == heroId && l.IsActive && l.Id != loadoutId)
                    .ExecuteUpdateAsync(s => s.SetProperty(l => l.IsActive, false), ct);
                var n = await db.HeroSpellLoadouts.Where(l => l.Id == loadoutId)
                    .ExecuteUpdateAsync(s => s.SetProperty(l => l.IsActive, true), ct);
                return Change.Rows(n, loadoutId);
            },
            NoSignal, ct), NoError, ct), ct);

    /// <summary>Leaves the hero with no active loadout. The result's Id is the loadout switched off (null when none was active).</summary>
    public Task<LoadoutResult> DeactivateAsync(long heroId, CancellationToken ct) =>
        SettleAsync(heroId, _write.RunAsync(
            async db =>
            {
                var active = await db.HeroSpellLoadouts.AsNoTracking().Where(l => l.HeroId == heroId && l.IsActive)
                    .Select(l => (long?)l.Id).FirstOrDefaultAsync(ct);
                if (active is not { } id) return Change.Nothing<long>(); // nothing to switch off: no change, no announcement
                var n = await db.HeroSpellLoadouts.Where(l => l.Id == id)
                    .ExecuteUpdateAsync(s => s.SetProperty(l => l.IsActive, false), ct);
                return Change.Rows(n, id);
            },
            NoSignal, ct), NoError, ct);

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

    private async Task<LoadoutResult> ForLoadoutAsync(long loadoutId, Func<long, Task<LoadoutResult>> run, CancellationToken ct)
    {
        long heroId;
        await using (var db = await dbf.CreateDbContextAsync(ct))
        {
            var found = await db.HeroSpellLoadouts.AsNoTracking().Where(l => l.Id == loadoutId)
                .Select(l => (long?)l.HeroId).FirstOrDefaultAsync(ct);
            if (found is null) return Fail(NotFound);
            heroId = found.Value;
        }

        return await run(heroId);
    }

    /// <summary>The writer tells nobody: the hero's campaign has to be looked up, which happens after the commit.</summary>
    private static IReadOnlyList<LiveSignal> NoSignal(long loadoutId) => LiveSignal.None("announced after a campaign lookup");

    private static string? NoError() => null;

    /// <summary>Ends a change that writes nothing, keeping <paramref name="message"/> to say why.</summary>
    private static Change<long> Stop(out string? error, string message)
    {
        error = message;
        return Change.Nothing<long>();
    }

    /// <summary>The write as the panel reads it, and the announcement of a saved one. <paramref name="error"/> is read after
    /// the write ended: it says why nothing was written, or null when there was nothing to change.</summary>
    private async Task<LoadoutResult> SettleAsync(
        long heroId, Task<WriteResult<long>> write, Func<string?> error, CancellationToken ct)
    {
        switch (await write)
        {
            case Saved<long> saved:
                await AnnounceAsync(heroId, ct);
                return new LoadoutResult(saved.Value, null);
            case NothingToChange:
                return new LoadoutResult(null, error());
            case Conflict conflict:
                return Fail(conflict.Constraint?.Contains("Active", StringComparison.Ordinal) == true ? Busy : NameTaken);
            case Refused { Constraint: HeroInFightException.Constraint }:
                return Fail(HeroInFightException.Text);
            default:
                return Fail(NotAllowed);
        }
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