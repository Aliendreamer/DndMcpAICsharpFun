using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>
/// The campaign's shared log of dice rolls and encounter resolutions, behind the access gate: every entry is inserted
/// as the caller, hidden entries are read only by Owner, Co-DM and admin, and reveal/delete are Owner and Co-DM only.
/// </summary>
public sealed class CampaignLogRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null,
    DbSessionContext? session = null)
{
    /// <summary>The fixed system-mode reason for the table actor's roll writes.</summary>
    private const string TableRollReason = "table roll";

    // ---- table rolls: written by the table actor for no user, in quiet system mode; the actor checked the role ----

    /// <summary>Adds a table roll's final result as a revealed <c>Roll</c> entry written for <paramref name="userId"/>;
    /// for the table actor only (system mode). Does not announce: the actor does, after this commits.</summary>
    public async Task<long> AddTableRollAsync(long campaignId, long userId, PoolResult result, RollLogPayload payload, string label)
    {
        using var _ = SystemMode();
        await using var db = await dbf.CreateDbContextAsync();
        var entry = new CampaignLogEntry
        {
            CampaignId = campaignId,
            UserId = userId,
            Kind = CampaignLogKind.Roll,
            Label = label,
            Hidden = false,
            CreatedAt = time.GetUtcNow().UtcDateTime,
            PayloadJson = JsonSerializer.Serialize(PayloadWithResult(payload, result, rerolled: false)),
        };
        db.CampaignLogEntries.Add(entry);
        await db.SaveChangesAsync();
        return entry.Id;
    }

    /// <summary>Replaces a table roll's result with a reroll's and marks it rerolled; only a <c>Roll</c> entry of that campaign
    /// changes. For the table actor only (system mode); does not announce.</summary>
    public async Task<bool> UpdateTableRollAsync(long entryId, long campaignId, PoolResult result, RollLogPayload payload)
    {
        using var _ = SystemMode();
        await using var db = await dbf.CreateDbContextAsync();
        var json = JsonSerializer.Serialize(PayloadWithResult(payload, result, rerolled: true));
        var changed = await db.CampaignLogEntries
            .Where(x => x.Id == entryId && x.CampaignId == campaignId && x.Kind == CampaignLogKind.Roll)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.PayloadJson, json));
        return changed > 0;
    }

    /// <summary>The campaign's latest rolls, newest first, as the caller (row-level security applies); empty without access.</summary>
    public async Task<IReadOnlyList<CampaignLogEntry>> GetRollsAsync(long campaignId, long userId, int take = 50)
    {
        if (await access.ForAsync(campaignId, userId) is not { CanSee: true } info) return [];
        var canSeeHidden = CampaignPermissions.CanReadLogEntry(info.Viewer, hidden: true);
        await using var db = await dbf.CreateDbContextAsync();
        return await db.CampaignLogEntries.AsNoTracking()
            .Where(x => x.CampaignId == campaignId && x.Kind == CampaignLogKind.Roll && (canSeeHidden || !x.Hidden))
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(take)
            .ToListAsync();
    }

    private IDisposable SystemMode() =>
        (session ?? throw new InvalidOperationException(
            $"{nameof(CampaignLogRepository)} needs a {nameof(DbSessionContext)} for table rolls"))
        .EnterSystemMode(TableRollReason, quiet: true);

    /// <summary>The payload with the dice, bonus and total of <paramref name="result"/>, and the old fields filled so
    /// readers that know only those keep working.</summary>
    public static RollLogPayload PayloadWithResult(RollLogPayload payload, PoolResult result, bool rerolled)
    {
        var bonus = result.Bonus switch { 0 => string.Empty, > 0 => $"+{result.Bonus}", _ => result.Bonus.ToString() };
        var parts = result.Pool.Counts
            .OrderBy(c => c.Key != DicePool.D20).ThenBy(c => c.Key)
            .Select(c => c.Value == 1 ? $"d{c.Key}" : $"{c.Value}d{c.Key}");
        var expression = string.Join("+", parts) + bonus;
        var faces = string.Join(",", result.Dice.Select(d => d.Kept ? d.Face.ToString() : $"({d.Face})"));
        return payload with
        {
            Expression = expression,
            Breakdown = $"{expression} → [{faces}]{bonus}{BuffText(result)} = {result.Total}",
            Total = result.Total,
            Dice = result.Dice.Select(d => d.Face).ToList(),
            Kept = result.Dice.Where(d => d.Kept).Select(d => d.Face).ToList(),
            Mode = result.Pool.Mode.ToString(),
            Pool = result.Dice.Select(d => new RolledDieLog(d.Size, d.Face, d.Kept)).ToList(),
            Bonus = result.Bonus,
            Rerolled = rerolled,
            Buffs = result.Buffs?.Select(b => new BuffDieLog(b.Buff, b.Face)).ToList(),
        };
    }

    private static string BuffText(PoolResult result) =>
        result.Buffs is { Count: > 0 } buffs ? string.Concat(buffs.Select(b => $" + {RollBuffs.Text(b.Buff, b.Face)}")) : string.Empty;

    public async Task<long> AddRollAsync(long userId, long campaignId, RollResult roll, string? label, bool hidden = false)
    {
        var payload = new RollLogPayload(
            FormatExpression(roll.Expression),
            roll.Breakdown,
            roll.Total,
            roll.Dice,
            roll.Kept,
            roll.Expression.Mode.ToString());

        return await AddAsync(userId, campaignId, CampaignLogKind.Roll, JsonSerializer.Serialize(payload), label, hidden);
    }

    public async Task<long> AddEncounterAsync(long userId, long campaignId, EncounterLogPayload payload, string? label, bool hidden)
    {
        return await AddAsync(userId, campaignId, CampaignLogKind.Encounter, JsonSerializer.Serialize(payload), label, hidden);
    }

    public async Task<long> AddCombatAsync(long userId, long campaignId, CombatLogPayload payload, string? label)
    {
        return await AddAsync(userId, campaignId, CampaignLogKind.Combat, JsonSerializer.Serialize(payload), label, hidden: false);
    }

    /// <summary>The campaign's log, newest first, whoever wrote it: what the caller's role may read (row-level security hides
    /// the hidden entries from Players, Viewers and watchers); empty when the caller has no role in the campaign.</summary>
    public async Task<List<CampaignLogEntry>> GetByCampaignAsync(long campaignId, long userId)
    {
        if (await access.ForAsync(campaignId, userId) is not { CanSee: true } info) return [];
        await using var db = await dbf.CreateDbContextAsync();
        var entries = await db.CampaignLogEntries.AsNoTracking()
            .Where(x => x.CampaignId == campaignId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
        return entries.Where(e => CampaignPermissions.CanReadLogEntry(info.Viewer, e.Hidden)).ToList();
    }

    /// <summary>Reveals a hidden entry; Owner and Co-DM of a live campaign only (others change nothing).</summary>
    public async Task RevealAsync(long id, long campaignId, long userId)
    {
        if (!await CanChangeAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        var revealed = await db.CampaignLogEntries
            .Where(x => x.Id == id && x.CampaignId == campaignId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Hidden, false));
        if (revealed > 0) live?.CampaignChanged(campaignId, CampaignPart.Log);
    }

    /// <summary>Deletes an entry; Owner and Co-DM of a live campaign only (others change nothing).</summary>
    public async Task DeleteAsync(long id, long campaignId, long userId)
    {
        if (!await CanChangeAsync(campaignId, userId)) return;
        await using var db = await dbf.CreateDbContextAsync();
        var deleted = await db.CampaignLogEntries
            .Where(x => x.Id == id && x.CampaignId == campaignId)
            .ExecuteDeleteAsync();
        if (deleted > 0) live?.CampaignChanged(campaignId, CampaignPart.Log);
    }

    private async Task<bool> CanChangeAsync(long campaignId, long userId) =>
        await access.ForAsync(campaignId, userId) is { } info && CampaignPermissions.CanChangeLogEntry(info.Viewer, info.IsArchived);

    /// <summary>Adds an entry as the caller; 0 when the caller's role may not (a Player adds only their own non-hidden roll,
    /// a Viewer nothing, nobody in an archived campaign).</summary>
    private async Task<long> AddAsync(long userId, long campaignId, CampaignLogKind kind, string payloadJson, string? label, bool hidden)
    {
        if (await access.ForAsync(campaignId, userId) is not { } info
            || !CampaignPermissions.CanAddLogEntry(info.Viewer, kind, hidden, RowOwner.Self, info.IsArchived))
            return 0;
        await using var db = await dbf.CreateDbContextAsync();
        var entry = new CampaignLogEntry
        {
            CampaignId = campaignId,
            UserId = userId,
            Kind = kind,
            Label = label,
            Hidden = hidden,
            CreatedAt = time.GetUtcNow().UtcDateTime,
            PayloadJson = payloadJson,
        };
        db.CampaignLogEntries.Add(entry);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.InsufficientPrivilege })
        {
            return 0;
        }
        live?.CampaignChanged(campaignId, CampaignPart.Log);
        return entry.Id;
    }

    private static string FormatExpression(DiceExpression e)
    {
        var prefix = e.Count == 1 ? $"d{e.Die}" : $"{e.Count}d{e.Die}";
        var modifier = e.Modifier switch
        {
            0 => string.Empty,
            > 0 => $"+{e.Modifier}",
            _ => e.Modifier.ToString(),
        };
        return prefix + modifier;
    }
}