using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class CampaignWriterTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly DateOnly Day = new(2026, 3, 1);
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();
    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await using (var db = pg.NewContext())
        {
            foreach (var id in new[] { OwnerId, CoDmId, PlayerId, ViewerId, StrangerId, AdminId })
                db.Users.Add(new User(id, $"user{id}")
                {
                    KeycloakSubject = $"sub-{id}", Email = $"user{id}@example.com", CreatedAt = DateTimeOffset.UtcNow,
                });
            await db.SaveChangesAsync(Ct);
        }

        _campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private CampaignWriter Writer(ILiveAnnouncer? live) => new(new TestDb(pg), live);

    private CampaignWriter Writer() => Writer(_live);

    private Task<WriteResult<T>> RunAsync<T>(
        bool inTransaction, Func<AppDbContext, Task<Change<T>>> change,
        Func<T, IReadOnlyList<LiveSignal>>? announce = null, ILiveAnnouncer? live = null)
    {
        var writer = Writer(live ?? _live);
        announce ??= _ => [LiveSignal.Campaign(_campaign, CampaignPart.History)];
        return inTransaction
            ? writer.RunInTransactionAsync(change, announce, Ct)
            : writer.RunAsync(change, announce, Ct);
    }

    private CampaignHistoryEntry Entry(string title = "Session", long? campaign = null) => new()
    {
        CampaignId = campaign ?? _campaign, Title = title, SessionDate = Day, Body = "body",
        CreatedByUserId = OwnerId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
    };

    private static async Task<Change<long>> InsertAsync(AppDbContext db, CampaignHistoryEntry entry)
    {
        db.CampaignHistoryEntries.Add(entry);
        await db.SaveChangesAsync(Ct);
        return Change.Done(entry.Id);
    }

    private async Task<long> SeedEntryAsync()
    {
        await using var db = pg.NewContext();
        var entry = Entry();
        db.CampaignHistoryEntries.Add(entry);
        await db.SaveChangesAsync(Ct);
        return entry.Id;
    }

    private async Task<List<string>> TitlesAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignHistoryEntries.OrderBy(e => e.Id).Select(e => e.Title).ToListAsync(Ct);
    }

    private void ToldNobody()
    {
        _live.Campaigns.Should().BeEmpty();
        _live.Invites.Should().BeEmpty();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Insert_ByAPlayer_IsRefused_AndTellsNobody(bool inTransaction)
    {
        using var _ = pg.Session.RunAsUser(PlayerId);

        var result = await RunAsync(inTransaction, db => InsertAsync(db, Entry()));

        (result is Refused { Constraint: null }).Should().BeTrue();
        (await TitlesAsync()).Should().BeEmpty();
        ToldNobody();
    }

    [Fact]
    public async Task Update_ByAPlayer_IsRefused()
    {
        var id = await SeedEntryAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        var result = await RunAsync(false, async db => Change.Rows(
            await db.CampaignHistoryEntries.Where(e => e.Id == id).ExecuteUpdateAsync(s => s.SetProperty(e => e.Title, "x"), Ct), id));

        (result is Refused).Should().BeTrue();
        (await TitlesAsync()).Should().Equal("Session");
        ToldNobody();
    }

    [Fact]
    public async Task Delete_ByAPlayer_IsRefused()
    {
        var id = await SeedEntryAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        var result = await RunAsync(false, async db => Change.Rows(
            await db.CampaignHistoryEntries.Where(e => e.Id == id).ExecuteDeleteAsync(Ct), id));

        (result is Refused).Should().BeTrue();
        (await TitlesAsync()).Should().Equal("Session");
        ToldNobody();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TrackedUpdate_OfAHiddenRow_IsRefused(bool inTransaction)
    {
        var id = await SeedEntryAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        var result = await RunAsync(inTransaction, async db =>
        {
            var row = Entry();
            row.Id = id;
            db.CampaignHistoryEntries.Attach(row);
            row.Title = "x";
            db.Entry(row).Property(e => e.Title).IsModified = true;
            await db.SaveChangesAsync(Ct);
            return Change.Done(id);
        });

        (result is Refused).Should().BeTrue();
        (await TitlesAsync()).Should().Equal("Session");
        ToldNobody();
    }

    [Theory]
    [InlineData(PostgresErrorCodes.InsufficientPrivilege, false)]
    [InlineData(PostgresErrorCodes.InsufficientPrivilege, true)]
    [InlineData(PostgresErrorCodes.ForeignKeyViolation, false)]
    [InlineData(PostgresErrorCodes.ForeignKeyViolation, true)]
    [InlineData(PostgresErrorCodes.UniqueViolation, false)]
    [InlineData(PostgresErrorCodes.UniqueViolation, true)]
    public async Task EachCode_IsRecognised_BareAndWrapped(string code, bool wrapped)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        var result = await RunAsync<long>(false, _ =>
        {
            var error = new PostgresException("no", "ERROR", "ERROR", code, constraintName: "the_constraint");
            throw wrapped ? new DbUpdateException("save failed", error) : error;
        });

        var expected = code switch
        {
            PostgresErrorCodes.UniqueViolation => result is Conflict { Constraint: "the_constraint" },
            PostgresErrorCodes.ForeignKeyViolation => result is Refused { Constraint: "the_constraint" },
            _ => result is Refused { Constraint: null },
        };
        expected.Should().BeTrue();
        ToldNobody();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DuplicateName_IsAConflict_WithTheConstraint(bool inTransaction)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        Task<WriteResult<long>> SaveAsync() => RunAsync(inTransaction, async db =>
        {
            var row = new SavedEncounter { UserId = OwnerId, Name = "Ambush", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
            db.SavedEncounters.Add(row);
            await db.SaveChangesAsync(Ct);
            return Change.Done(row.Id);
        }, _ => LiveSignal.None("the library is private"));

        ((await SaveAsync()) is Saved<long>).Should().BeTrue();
        var second = await SaveAsync();

        (second is Conflict { Constraint: "IX_SavedEncounters_UserId_Name" }).Should().BeTrue();
        await using var check = pg.NewContext();
        (await check.SavedEncounters.CountAsync(Ct)).Should().Be(1);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MissingParent_IsRefused_WithTheConstraint(bool inTransaction)
    {
        // System mode, so it is the foreign key that says no and not row-level security.
        using var _ = pg.Session.EnterSystemMode("test");

        var result = await RunAsync(inTransaction, db => InsertAsync(db, Entry(campaign: 999_999)));

        (result is Refused { Constraint: "FK_CampaignHistoryEntries_Campaigns_CampaignId" }).Should().BeTrue();
        ToldNobody();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Nothing_IsNotARefusal_AndTellsNobody(bool inTransaction)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        var result = await RunAsync(inTransaction, _ => Task.FromResult(Change.Nothing<long>()));

        (result is NothingToChange).Should().BeTrue();
        ToldNobody();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InATransaction_ARefusalOrNothing_RollsBackWhatWasWritten(bool nothing)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        var result = await RunAsync(true, async db =>
        {
            var written = await InsertAsync(db, Entry());
            return nothing ? Change.Nothing<long>() : Change.Rows(0, written.Value);
        });

        (nothing ? result is NothingToChange : result is Refused).Should().BeTrue();
        (await TitlesAsync()).Should().BeEmpty();
        ToldNobody();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Saved_TellsOnce_AfterTheCommit(bool inTransaction)
    {
        var reader = new ReadingAnnouncer(() =>
        {
            using var db = pg.NewContext();
            return db.CampaignHistoryEntries.Count();
        });
        using var _ = pg.Session.RunAsUser(OwnerId);

        var result = await RunAsync(inTransaction, db => InsertAsync(db, Entry()), live: reader);

        (result is Saved<long> { Value: > 0 }).Should().BeTrue();
        reader.Seen.Should().Equal(1);
    }

    [Fact]
    public async Task Rows_AboveZero_IsSaved_WithTheValue_AndSendsEverySignal()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        var result = await RunAsync(false, _ => Task.FromResult(Change.Rows(2, "value")),
            v => [LiveSignal.Campaign(_campaign, CampaignPart.Notes, 7), LiveSignal.Invites(PlayerId)]);

        (result is Saved<string> { Value: "value" }).Should().BeTrue();
        _live.Campaigns.Should().Equal((_campaign, CampaignPart.Notes, 7L));
        _live.Invites.Should().Equal(PlayerId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FailingAnnounce_KeepsTheSave(bool inTransaction)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        var result = await RunAsync(inTransaction, db => InsertAsync(db, Entry()),
            _ => throw new OperationCanceledException("lookup"));

        (result is Saved<long>).Should().BeTrue();
        (await TitlesAsync()).Should().ContainSingle();
        _live.LookupFailures.Should().ContainSingle();
        ToldNobody();
    }

    [Fact]
    public async Task NoneWithReason_TellsNobody()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        var result = await RunAsync(false, db => InsertAsync(db, Entry()), _ => LiveSignal.None("test"));

        (result is Saved<long>).Should().BeTrue();
        ToldNobody();
        _live.LookupFailures.Should().BeEmpty();
    }

    [Fact]
    public async Task WithoutAnAnnouncer_TheSaveSucceeds_AndNoSignalIsBuilt()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        var result = await Writer(null).RunAsync(db => InsertAsync(db, Entry()),
            _ => throw new InvalidOperationException("not asked"), Ct);

        (result is Saved<long>).Should().BeTrue();
        (await TitlesAsync()).Should().ContainSingle();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LookOnly_PassesThrough(bool inTransaction)
    {
        var id = await SeedEntryAsync();
        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);

        var insert = () => RunAsync(inTransaction, db => InsertAsync(db, Entry()));
        var update = () => RunAsync(inTransaction, async db => Change.Rows(
            await db.CampaignHistoryEntries.Where(e => e.Id == id).ExecuteUpdateAsync(s => s.SetProperty(e => e.Title, "x"), Ct), id));

        await insert.Should().ThrowExactlyAsync<LookOnlyException>();
        await update.Should().ThrowExactlyAsync<LookOnlyException>();
        ToldNobody();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OtherDatabaseError_PassesThrough(bool inTransaction)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        var act = () => RunAsync(inTransaction, db => InsertAsync(db, Entry(title: "")));

        (await act.Should().ThrowAsync<DbUpdateException>()).Which.InnerException.Should().BeOfType<PostgresException>()
            .Which.SqlState.Should().Be(PostgresErrorCodes.CheckViolation);
        ToldNobody();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Cancellation_PassesThrough(bool inTransaction)
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        using var _ = pg.Session.RunAsUser(OwnerId);
        Func<AppDbContext, Task<Change<long>>> change = async db =>
        {
            await db.CampaignHistoryEntries.CountAsync(cancelled.Token);
            return Change.Done(1L);
        };

        var act = () => inTransaction
            ? Writer().RunInTransactionAsync(change, _ => LiveSignal.None("test"), cancelled.Token)
            : Writer().RunAsync(change, _ => LiveSignal.None("test"), cancelled.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task Transaction_IsRepeatedAfterALostConnection()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var tries = 0;

        var result = await RunAsync(true, async db =>
        {
            db.ChangeTracker.Entries().Should().BeEmpty("each try starts clean");
            var written = await InsertAsync(db, Entry());
            // An I/O error inside an NpgsqlException is what Npgsql calls transient.
            if (++tries == 1) throw new NpgsqlException("connection lost", new IOException());
            return written;
        });

        tries.Should().Be(2);
        (result is Saved<long>).Should().BeTrue();
        (await TitlesAsync()).Should().ContainSingle();
        _live.Campaigns.Should().ContainSingle();
    }

    /// <summary>Reads the database on its own connection at the moment it is told.</summary>
    private sealed class ReadingAnnouncer(Func<int> read) : ILiveAnnouncer
    {
        public List<int> Seen { get; } = [];

        public void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null) => Seen.Add(read());

        public void InvitesChanged(long userId) => Seen.Add(read());
    }
}
