using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Campaigns.Sessions;

/// <summary>What a row of the journal is; rows of the same moment are ordered in this order.</summary>
public enum JournalKind { History, Note, Encounter, Fight, Roll, SavedEncounterRating, Rest, Gift, Reward, HandOver, Experience, Stash, Day }

/// <summary>
/// One row of a session's journal. <paramref name="Id"/> is the id of the original (for an encounter, the campaign's
/// copy) and <paramref name="At"/> when it was made (for an encounter, when it was put into the session).
/// </summary>
public sealed record JournalItem(
    JournalKind Kind, long Id, DateTime At, string Title, string? Detail, bool FromStory = false,
    // A fight's rounds, as everyone who reads the log may read them.
    IReadOnlyList<CombatRoundLog>? Rounds = null);

/// <summary>
/// What happened in a session, in order. Every source is read as the caller, so each keeps its own rule, and nothing
/// says how much the caller cannot see.
/// </summary>
public sealed class SessionJournal(IDbContextFactory<AppDbContext> dbf, CampaignAccess access)
{
    /// <summary>Null when the session is gone or the caller may not read it.</summary>
    public async Task<IReadOnlyList<JournalItem>?> ReadAsync(long userId, long campaignId, long sessionId, CancellationToken ct)
    {
        if (await access.ForAsync(campaignId, userId, ct) is not { CanSee: true } info) return null;
        await using var db = await dbf.CreateDbContextAsync(ct);
        if (!await db.CampaignSessions.AnyAsync(s => s.Id == sessionId && s.CampaignId == campaignId, ct)) return null;

        var history = await db.CampaignHistoryEntries.AsNoTracking()
            .Where(e => e.CampaignId == campaignId && e.SessionId == sessionId)
            .Select(e => new JournalItem(JournalKind.History, e.Id, e.CreatedAt, e.Title, null))
            .ToListAsync(ct);
        var notes = await db.Notes.AsNoTracking()
            .Where(n => n.CampaignId == campaignId && n.SessionId == sessionId && n.UserId == userId)
            .Select(n => new JournalItem(JournalKind.Note, n.Id, n.CreatedAt, n.Title, null))
            .ToListAsync(ct);
        var encounters = await (
            from link in db.CampaignSessionEncounters.AsNoTracking()
            join copy in db.CampaignEncounters.AsNoTracking() on link.CampaignEncounterId equals copy.Id
            where link.CampaignId == campaignId && link.SessionId == sessionId
            select new { copy.Id, link.AddedAt, copy.Name, copy.Edition, copy.Rated, copy.PartyLevels, copy.TotalXp, copy.Monsters })
            .ToListAsync(ct);
        var seesHidden = CampaignPermissions.CanReadLogEntry(info.Viewer, hidden: true);
        var log = await db.CampaignLogEntries.AsNoTracking()
            .Where(e => e.CampaignId == campaignId && e.SessionId == sessionId && (seesHidden || !e.Hidden
                || db.HeroesOfAnyGame.Any(h => h.Id == e.ForHeroId && h.UserId == userId && h.CampaignId == campaignId)))
            .ToListAsync(ct);
        var names = log.Any(e => e.Kind == CampaignLogKind.Day)
            ? await CampaignLogRepository.NamesAsync(db, campaignId, ct)
            : null;

        return history
            .Concat(notes)
            .Concat(encounters.Select(e => new JournalItem(
                JournalKind.Encounter, e.Id, e.AddedAt, e.Name,
                EncounterLibraryRules.Summary(
                    e.Edition, ListedRating.Of(e.Edition, e.Rated, e.PartyLevels, e.TotalXp, e.Monsters), e.Monsters))))
            .Concat(log.Select(e => FromLog(e, names)).OfType<JournalItem>())
            .OrderBy(i => i.At).ThenBy(i => i.Kind).ThenBy(i => i.Id)
            .ToList();
    }

    private static JournalItem? FromLog(CampaignLogEntry e, IReadOnlyDictionary<long, string>? names)
    {
        if (CampaignLogTexts.Read(e, names) is not { } text) return null;
        var kind = e.Kind switch
        {
            CampaignLogKind.Combat => JournalKind.Fight,
            CampaignLogKind.Roll => JournalKind.Roll,
            CampaignLogKind.Rest => JournalKind.Rest,
            CampaignLogKind.Gift => JournalKind.Gift,
            CampaignLogKind.Reward => JournalKind.Reward,
            CampaignLogKind.HandOver => JournalKind.HandOver,
            CampaignLogKind.Experience => JournalKind.Experience,
            CampaignLogKind.Stash => JournalKind.Stash,
            CampaignLogKind.Day => JournalKind.Day,
            _ => JournalKind.SavedEncounterRating,
        };
        return new JournalItem(kind, e.Id, e.CreatedAt, text.Title, text.Detail, DiceBoxRules.FromStory(e), text.Rounds);
    }
}