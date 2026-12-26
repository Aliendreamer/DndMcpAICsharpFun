using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The DM corrects a hero: who may, when, what is saved and who reads it.</summary>
[Collection("postgres")]
public sealed class HeroCorrectionTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly DateOnly Day = new(2026, 12, 26);
    private readonly RecordingAnnouncer _live = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        foreach (var id in new[] { OwnerId, CoDmId, PlayerId, ViewerId, StrangerId, AdminId })
            db.Users.Add(new User(id, $"user{id}")
            {
                KeycloakSubject = $"sub-{id}", Email = $"user{id}@example.com", CreatedAt = DateTimeOffset.UtcNow,
            });
        await db.SaveChangesAsync(Ct);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private HeroRepository Heroes() => new(new TestDb(pg), TimeProvider.System, pg.Gate, _live);

    private static CharacterSheet Sheet(int strength = 15, bool ring = true) => new()
    {
        MaxHitPoints = 20,
        CurrentHitPoints = 9,
        Strength = strength,
        Equipment = ring ? [new EquipmentLine("Rope"), new EquipmentLine("Ring of Might", Secret: true)] : ["Rope"],
    };

    private async Task<(long Hero, long Version)> HeroAsync(long campaignId, long owner = PlayerId)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, "Aria", DateTime.UtcNow) { UserId = owner };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var version = new HeroSnapshot(0, hero.Id, 1, "Before", 1, DateTime.UtcNow, Sheet());
        db.HeroSnapshots.Add(version);
        await db.SaveChangesAsync(Ct);
        return (hero.Id, version.Id);
    }

    private async Task<CorrectionResult> CorrectAsync(
        long user, (long Hero, long Version) hero, CharacterSheet? sheet = null, HpCorrection? hp = null,
        string reason = "typo", bool admin = false)
    {
        using var _ = pg.Session.RunAsUser(user, isAdmin: admin);
        return await Heroes().CorrectAsync(
            hero.Hero, hero.Version, sheet ?? Sheet(16), hp ?? new HpCorrection(9, 0, 14, 0), reason, Day, Ct);
    }

    private async Task<(int Versions, int Hp, List<CampaignHistoryEntry> Entries)> StoredAsync(long hero)
    {
        await using var db = pg.NewContext();
        return (
            await db.HeroSnapshots.CountAsync(s => s.HeroId == hero, Ct),
            (await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == hero, Ct)).CurrentHp,
            await db.CampaignHistoryEntries.AsNoTracking().OrderBy(e => e.Id).ToListAsync(Ct));
    }

    [Fact]
    public async Task The_version_the_hit_points_and_the_entries_are_saved_together_and_announced()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c);

        (await CorrectAsync(OwnerId, hero, Sheet(15), new HpCorrection(9, 0, 9, 0))).Should().Be(CorrectionResult.NothingChanged);
        (await StoredAsync(hero.Hero)).Versions.Should().Be(1);
        _live.Campaigns.Should().BeEmpty();

        var sheet = Sheet(16, ring: false);
        sheet.Languages.Add("Elvish");
        (await CorrectAsync(OwnerId, hero, sheet)).Should().Be(CorrectionResult.Changed);

        using var _ = new AssertionScope();
        var (versions, hp, entries) = await StoredAsync(hero.Hero);
        (versions, hp).Should().Be((2, 14));
        entries.Select(e => (e.Kind, e.Secret, e.HeroId, e.Title, e.SessionDate, e.CreatedByUserId)).Should().Equal(
            (HistoryKind.Correction, false, hero.Hero, "Correction: Aria", Day, OwnerId),
            (HistoryKind.Correction, true, hero.Hero, "Correction: Aria", Day, OwnerId));
        entries[0].Body.Should().Be("Languages: + Elvish");
        entries[1].Body.Should().Contain("Ring of Might").And.Contain("Strength: 15 → 16")
            .And.Contain("Current hit points: 9 → 14").And.Contain("Reason: typo");
        _live.Campaigns.Should().Equal((c, CampaignPart.Party, hero.Hero), (c, CampaignPart.History, null));
        (await LabelsAsync(hero.Hero)).Should().Equal("Before", "Correction");
    }

    private async Task<List<string>> LabelsAsync(long hero)
    {
        await using var db = pg.NewContext();
        return await db.HeroSnapshots.Where(s => s.HeroId == hero).OrderBy(s => s.CreatedAt)
            .Select(s => s.SessionLabel).ToListAsync(Ct);
    }

    [Fact]
    public async Task A_players_older_editor_never_saves_over_a_correction()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c);
        // Only the secret ring goes: everyone sees the version, and nothing says it was a correction.
        (await CorrectAsync(OwnerId, hero, Sheet(15, ring: false), new HpCorrection(9, 0, 9, 0))).Should().Be(CorrectionResult.Changed);
        (await LabelsAsync(hero.Hero)).Should().Equal("Before", "");

        using var _ = pg.Session.RunAsUser(PlayerId);
        Task SaveAsync(long from) => Heroes().SaveSnapshotAsync(PlayerId, hero.Hero, 2, "", Sheet(17), editedFrom: from);

        await FluentActions.Awaiting(() => SaveAsync(hero.Version)).Should().ThrowAsync<HeroCorrectedException>();
        (await StoredAsync(hero.Hero)).Versions.Should().Be(2);
        await using var db = new TestDb(pg).CreateDbContext();
        var newest = await db.HeroSnapshots.Where(s => s.HeroId == hero.Hero).MaxAsync(s => s.Id, Ct);
        await SaveAsync(newest);
        (await StoredAsync(hero.Hero)).Versions.Should().Be(3);
    }

    [Fact]
    public async Task The_hit_points_are_compared_as_the_page_shows_them()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c);
        // Exhaustion 4 (2014) halves the maximum of 20; the stored 18 stays.
        await using (var db = pg.NewContext())
        {
            await db.HeroStates.Where(s => s.HeroId == hero.Hero).ExecuteUpdateAsync(
                s => s.SetProperty(x => x.Exhaustion, 4).SetProperty(x => x.CurrentHp, 18), Ct);
        }

        (await CorrectAsync(OwnerId, hero, Sheet(15), new HpCorrection(10, 0, 8, 0))).Should().Be(CorrectionResult.Changed);

        (await StoredAsync(hero.Hero)).Entries.Should().Contain(e => e.Body.Contains("Current hit points: 10 → 8"));
    }

    [Fact]
    public async Task Only_the_owner_and_co_dms_correct_and_only_the_heroes_of_others()
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        var players = await HeroAsync(c);
        var owners = await HeroAsync(c, OwnerId);

        using var _ = new AssertionScope();
        foreach (var user in new[] { PlayerId, ViewerId, StrangerId, AdminId })
            (await CorrectAsync(user, players, admin: user == AdminId)).Should().Be(CorrectionResult.NotAllowed, $"user {user}");
        (await CorrectAsync(OwnerId, owners)).Should().Be(CorrectionResult.NotAllowed, "the Owner's own hero");
        (await CorrectAsync(CoDmId, owners)).Should().Be(CorrectionResult.Changed, "a Co-DM, the Owner's hero");
        (await CorrectAsync(OwnerId, players)).Should().Be(CorrectionResult.Changed);

        // The database says so too, past the page: a player's call, and a Co-DM's plain save of the Owner's hero.
        using (pg.Session.RunAsUser(PlayerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Database.SqlQuery<string>($"""
                SELECT app_correct_hero({owners.Hero}, {owners.Version}, '{"{}"}', 1, NULL, NULL, {Day}, 't', 'b', NULL) AS "Value"
                """).SingleAsync(Ct)).Should().Be(nameof(CorrectionResult.NotAllowed));
        }

        using (pg.Session.RunAsUser(CoDmId))
        {
            await FluentActions.Awaiting(() => Heroes().SaveSnapshotAsync(CoDmId, owners.Hero, 0, "", Sheet(18)))
                .Should().ThrowAsync<UnauthorizedAccessException>();
            await using var db = new TestDb(pg).CreateDbContext();
            db.HeroSnapshots.Add(new HeroSnapshot(0, owners.Hero, 0, "", 1, DateTime.UtcNow, Sheet(18)));
            await FluentActions.Awaiting(() => db.SaveChangesAsync(Ct)).Should().ThrowAsync<DbUpdateException>();
        }
    }

    [Fact]
    public async Task A_correction_waits_for_the_session_and_the_fight_and_never_overwrites()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c);
        var archived = await HeroAsync(await SeedCampaignAsync(pg, isPublic: false, archived: true));
        await using var db = pg.NewContext();

        using var _ = new AssertionScope();
        (await CorrectAsync(OwnerId, archived)).Should().Be(CorrectionResult.NotAllowed, "archived");
        (await CorrectAsync(OwnerId, (hero.Hero, hero.Version - 1))).Should().Be(CorrectionResult.Stale);
        (await CorrectAsync(OwnerId, hero, hp: new HpCorrection(12, 0, 14, 0))).Should().Be(CorrectionResult.Stale, "damaged since");
        (await CorrectAsync(OwnerId, hero, hp: new HpCorrection(9, 0, 21, 0))).Should().Be(CorrectionResult.BadHp);

        var session = new CampaignSession { CampaignId = c, StartedAt = DateTime.UtcNow, CreatedByUserId = OwnerId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        db.CampaignSessions.Add(session);
        await db.SaveChangesAsync(Ct);
        (await CorrectAsync(OwnerId, hero)).Should().Be(CorrectionResult.InSession);
        await db.CampaignSessions.ExecuteUpdateAsync(s => s.SetProperty(x => x.EndedAt, DateTime.UtcNow), Ct);

        var combat = new global::DndMcpAICsharpFun.Features.Combat.Combat { CampaignId = c, Name = "Ambush", Status = CombatStatus.Active, Edition = DndVersion.Edition2014, CreatedAt = DateTime.UtcNow };
        db.Combats.Add(combat);
        await db.SaveChangesAsync(Ct);
        (await CorrectAsync(OwnerId, hero)).Should().Be(CorrectionResult.InFight);
        await db.Combats.ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, CombatStatus.Ended), Ct);
        (await StoredAsync(hero.Hero)).Should().BeEquivalentTo((1, 9, new List<CampaignHistoryEntry>()));

        await db.Database.ExecuteSqlAsync($"""
            SELECT set_config('app.mode', 'system', false);
            UPDATE "Heroes" SET "Standing" = 'Dead' WHERE "Id" = {hero.Hero};
            """, Ct);
        (await CorrectAsync(OwnerId, hero)).Should().Be(CorrectionResult.Dead);
        (await CorrectAsync(OwnerId, hero, hp: new HpCorrection(9, 0, 9, 0))).Should().Be(CorrectionResult.Changed, "the sheet of the dead");
        (await StoredAsync(hero.Hero)).Hp.Should().Be(9);
    }

    [Fact]
    public async Task Nobody_changes_an_automatic_entry_and_a_secret_one_is_read_by_few()
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        var hero = await HeroAsync(c);
        var sheet = Sheet(16, ring: false);
        sheet.Languages.Add("Elvish"); // something for everyone to read
        (await CorrectAsync(CoDmId, hero, sheet)).Should().Be(CorrectionResult.Changed);

        async Task<List<bool>> ReadAsync(long user, bool admin = false)
        {
            using var _ = pg.Session.RunAsUser(user, isAdmin: admin);
            await using var db = new TestDb(pg).CreateDbContext();
            return await db.CampaignHistoryEntries.OrderBy(e => e.Id).Select(e => e.Secret).ToListAsync(Ct);
        }

        using var _ = new AssertionScope();
        foreach (var (user, secrets) in new[] { (OwnerId, true), (CoDmId, true), (PlayerId, true), (ViewerId, false), (StrangerId, false) })
            (await ReadAsync(user)).Should().Equal(secrets ? [false, true] : [false], $"user {user}");
        (await ReadAsync(AdminId, admin: true)).Should().Equal(false, true);

        using (pg.Session.RunAsUser(OwnerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.CampaignHistoryEntries.ExecuteUpdateAsync(s => s.SetProperty(e => e.Body, "x"), Ct)).Should().Be(0);
            (await db.CampaignHistoryEntries.ExecuteDeleteAsync(Ct)).Should().Be(0);
            db.CampaignHistoryEntries.Add(new CampaignHistoryEntry
            {
                CampaignId = c, Title = "Made up", CreatedByUserId = OwnerId, Kind = HistoryKind.Correction,
                CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
            });
            await FluentActions.Awaiting(() => db.SaveChangesAsync(Ct)).Should().ThrowAsync<DbUpdateException>();
        }

        // The hero goes, the entries stay; its player reads the secret one no more.
        await using (var db = pg.NewContext())
        {
            await db.HeroSnapshots.Where(s => s.HeroId == hero.Hero).ExecuteDeleteAsync(Ct);
            await db.Heroes.Where(h => h.Id == hero.Hero).ExecuteDeleteAsync(Ct);
        }

        (await ReadAsync(PlayerId)).Should().Equal(false);
        (await ReadAsync(OwnerId)).Should().Equal(false, true);
    }
}
