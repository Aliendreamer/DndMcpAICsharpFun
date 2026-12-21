using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>CampaignHistoryAndPrivateNotes</c> migration against a throwaway database frozen at the migration
/// before it: notes that were shared with the DMs or everyone stay, but only their writer can read them afterwards,
/// and Down then Up round-trips.
/// </summary>
[Collection("postgres")]
public sealed class CampaignHistoryAndPrivateNotesMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;
    private const string PreviousMigration = "20261221120640_AddEncounterPartyHeroes";
    private const string MigrationUnderTest = "CampaignHistoryAndPrivateNotes";
    private const long OwnerId = 1, WriterId = 2, CoDmId = 3;

    private string _databaseName = null!;
    private string _connectionString = null!;

    public async ValueTask InitializeAsync()
    {
        _databaseName = $"private_notes_migration_test_{Guid.NewGuid():N}";
        await using var admin = new NpgsqlConnection(pg.Container.GetConnectionString());
        await admin.OpenAsync(Ct);
        await using var create = admin.CreateCommand();
        create.CommandText = $"CREATE DATABASE \"{_databaseName}\"";
        await create.ExecuteNonQueryAsync(Ct);

        _connectionString = new NpgsqlConnectionStringBuilder(pg.Container.GetConnectionString())
        {
            Database = _databaseName,
        }.ConnectionString;
    }

    public async ValueTask DisposeAsync()
    {
        await using var admin = new NpgsqlConnection(pg.Container.GetConnectionString());
        await admin.OpenAsync();
        await using var drop = admin.CreateCommand();
        drop.CommandText = $"DROP DATABASE IF EXISTS \"{_databaseName}\" WITH (FORCE)";
        await drop.ExecuteNonQueryAsync();
    }

    private AppDbContext OwnerContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(_connectionString).Options);

    private AppDbContext AppContext(DbSessionContext session) =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(new NpgsqlConnectionStringBuilder(_connectionString)
            {
                Username = PostgresFixture.AppRole,
                Password = PostgresFixture.AppRole,
            }.ConnectionString)
            .AddInterceptors(new DbSessionInterceptor(session)).Options);

    private static string Target(AppDbContext db) =>
        db.Database.GetMigrations().Single(m => m.EndsWith(MigrationUnderTest, StringComparison.Ordinal));

    private static async Task SeedNotesAtPreviousSchemaAsync(AppDbContext db)
    {
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Campaigns" ("UserId", "Name", "Description", "CreatedAt", "Edition", "AllowedBookKeys", "UsesBastions", "IsPublic")
            VALUES (1, 'Camp', '', now(), 0, '[]', false, false)
            """, Ct);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "CampaignMembers" ("CampaignId", "UserId", "Role", "Status", "InvitedAt", "RespondedAt")
            SELECT "Id", 1, 'Owner', 'Accepted', now(), now() FROM "Campaigns"
            UNION ALL SELECT "Id", 2, 'Player', 'Accepted', now(), now() FROM "Campaigns"
            UNION ALL SELECT "Id", 3, 'CoDm', 'Accepted', now(), now() FROM "Campaigns"
            """, Ct);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Notes" ("UserId", "CampaignId", "Title", "Content", "CreatedAt", "UpdatedAt", "Visibility")
            SELECT 2, "Id", v, 'text', now(), now(), v
            FROM "Campaigns", (VALUES ('Dms'), ('Everyone'), ('Private')) AS t(v)
            """, Ct);
    }

    private static async Task<int> CountNotesAsync(AppDbContext db) =>
        await db.Database.SqlQuery<int>($"""SELECT count(*)::int AS "Value" FROM "Notes" """).SingleAsync(Ct);

    private static async Task<bool> HasVisibilityColumnAsync(AppDbContext db) =>
        await db.Database.SqlQuery<int>($"""
            SELECT count(*)::int AS "Value" FROM information_schema.columns
            WHERE table_name = 'Notes' AND column_name = 'Visibility'
            """).SingleAsync(Ct) > 0;

    [Fact]
    public async Task Existing_notes_survive_and_only_their_writer_reads_them()
    {
        await using (var db = OwnerContext())
        {
            await db.Database.MigrateAsync(PreviousMigration, Ct);
            await SeedNotesAtPreviousSchemaAsync(db);
            await db.Database.MigrateAsync(Ct);
        }

        var session = new DbSessionContext(NullLogger<DbSessionContext>.Instance);
        await using (var owner = OwnerContext())
            (await CountNotesAsync(owner)).Should().Be(3);

        foreach (var other in new[] { OwnerId, CoDmId })
            using (session.RunAsUser(other))
            {
                await using var db = AppContext(session);
                (await db.Notes.CountAsync(Ct)).Should().Be(0, $"user {other} reads none of the writer's notes");
            }

        using (session.RunAsUser(WriterId))
        {
            await using var db = AppContext(session);
            (await db.Notes.Select(n => n.Title).ToListAsync(Ct)).Should().BeEquivalentTo(["Dms", "Everyone", "Private"]);
        }

        using (session.RunAsUser(OwnerId, isAdmin: true))
        {
            await using var db = AppContext(session);
            (await db.Notes.CountAsync(Ct)).Should().Be(0, "an admin reads no notes");
        }
    }

    [Fact]
    public async Task Down_then_Up_round_trips()
    {
        await using var db = OwnerContext();
        await db.Database.MigrateAsync(PreviousMigration, Ct);
        await SeedNotesAtPreviousSchemaAsync(db);

        await db.Database.MigrateAsync(Target(db), Ct);
        (await HasVisibilityColumnAsync(db)).Should().BeFalse();
        (await CountNotesAsync(db)).Should().Be(3);

        await db.Database.MigrateAsync(PreviousMigration, Ct);
        (await HasVisibilityColumnAsync(db)).Should().BeTrue();
        (await CountNotesAsync(db)).Should().Be(3);
        (await db.Database.SqlQuery<int>($"""SELECT count(*)::int AS "Value" FROM information_schema.tables WHERE table_name = 'CampaignHistoryEntries'""")
            .SingleAsync(Ct)).Should().Be(0);

        await db.Database.MigrateAsync(Target(db), Ct);
        (await HasVisibilityColumnAsync(db)).Should().BeFalse();
        (await CountNotesAsync(db)).Should().Be(3);
    }
}
