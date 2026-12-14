using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>CampaignMembers</c> migration against a throwaway database frozen at the migration before it
/// (same approach as <see cref="CampaignEditionMigrationTests"/>): every existing campaign gets one accepted Owner
/// row and every existing note becomes a DMs note.
/// </summary>
[Collection("postgres")]
public sealed class CampaignMembersMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261214211932_AppRoleGrants";
    private const string MigrationUnderTest = "CampaignMembers";

    private string _databaseName = null!;
    private string _connectionString = null!;

    public async ValueTask InitializeAsync()
    {
        _databaseName = $"members_migration_test_{Guid.NewGuid():N}";
        await using var admin = new NpgsqlConnection(pg.Container.GetConnectionString());
        await admin.OpenAsync(TestContext.Current.CancellationToken);
        await using var create = admin.CreateCommand();
        create.CommandText = $"CREATE DATABASE \"{_databaseName}\"";
        await create.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);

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

    private AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(_connectionString).Options);

    private static string Target(AppDbContext db) =>
        db.Database.GetMigrations()
            .Single(m => m.EndsWith(MigrationUnderTest, StringComparison.Ordinal));

    private static async Task SeedPreMigrationRowsAsync(AppDbContext db)
    {
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Campaigns" ("UserId", "Name", "Description", "CreatedAt", "Edition", "AllowedBookKeys", "UsesBastions")
            VALUES (7, 'One', '', now(), 0, '[]', false),
                   (8, 'Two', '', now(), 0, '[]', false)
            """);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Notes" ("UserId", "CampaignId", "Title", "Content", "CreatedAt", "UpdatedAt")
            SELECT 7, "Id", 'Old note', 'text', now(), now() FROM "Campaigns" WHERE "Name" = 'One'
            """);
    }

    [Fact]
    public async Task Migration_backfills_one_accepted_owner_row_per_campaign()
    {
        await using (var db = NewContext())
        {
            await db.Database.MigrateAsync(PreviousMigration, TestContext.Current.CancellationToken);
            await SeedPreMigrationRowsAsync(db);
            await db.Database.MigrateAsync(Target(db), TestContext.Current.CancellationToken);
        }

        await using var verify = NewContext();
        var campaigns = await verify.Campaigns.AsNoTracking().ToListAsync(TestContext.Current.CancellationToken);
        var members = await verify.CampaignMembers.AsNoTracking().ToListAsync(TestContext.Current.CancellationToken);

        members.Should().HaveCount(2);
        foreach (var c in campaigns)
        {
            var row = members.Should().ContainSingle(m => m.CampaignId == c.Id).Subject;
            row.Role.Should().Be(CampaignRole.Owner);
            row.Status.Should().Be(MembershipStatus.Accepted);
            row.UserId.Should().Be(c.UserId);
            c.IsPublic.Should().BeFalse();
            c.ArchivedAt.Should().BeNull();
        }
    }

    [Fact]
    public async Task Migration_marks_existing_notes_Dms()
    {
        await using (var db = NewContext())
        {
            await db.Database.MigrateAsync(PreviousMigration, TestContext.Current.CancellationToken);
            await SeedPreMigrationRowsAsync(db);
            await db.Database.MigrateAsync(Target(db), TestContext.Current.CancellationToken);
        }

        await using var verify = NewContext();
        var note = await verify.Notes.AsNoTracking().SingleAsync(TestContext.Current.CancellationToken);
        note.Visibility.Should().Be(NoteVisibility.Dms);
    }

    [Fact]
    public async Task Migration_down_drops_members_and_columns()
    {
        await using (var db = NewContext())
        {
            await db.Database.MigrateAsync(TestContext.Current.CancellationToken);
            await db.Database.MigrateAsync(PreviousMigration, TestContext.Current.CancellationToken);
        }

        await using var verify = NewContext();
        var tables = await verify.Database
            .SqlQuery<string>($"SELECT table_name AS \"Value\" FROM information_schema.tables WHERE table_name = 'CampaignMembers'")
            .ToListAsync(TestContext.Current.CancellationToken);
        var columns = await verify.Database
            .SqlQuery<string>($"""
                SELECT column_name AS "Value" FROM information_schema.columns
                WHERE (table_name = 'Campaigns' AND column_name IN ('IsPublic', 'ArchivedAt'))
                   OR (table_name = 'Notes' AND column_name = 'Visibility')
                """)
            .ToListAsync(TestContext.Current.CancellationToken);

        tables.Should().BeEmpty();
        columns.Should().BeEmpty();
    }

    [Theory]
    [InlineData(NoteVisibility.Private)]
    [InlineData(NoteVisibility.Dms)]
    [InlineData(NoteVisibility.Everyone)]
    public async Task A_saved_note_keeps_the_visibility_it_was_given(NoteVisibility visibility)
    {
        await pg.ResetAsync();
        long id;
        await using (var db = pg.NewContext())
        {
            var note = new Note { UserId = 1, CampaignId = 1, Title = "t", Content = "c", Visibility = visibility, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
            db.Notes.Add(note);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            id = note.Id;
        }

        await using var verify = pg.NewContext();
        (await verify.Notes.AsNoTracking().SingleAsync(n => n.Id == id, TestContext.Current.CancellationToken))
            .Visibility.Should().Be(visibility);
    }

    [Fact]
    public async Task dnd_app_can_insert_campaign_members()
    {
        await pg.ResetAsync();
        var factory = new TestDb(pg);
        await using var db = factory.CreateDbContext();
        using var scope = pg.Session.RunAsUser(3);

        var campaign = new DndMcpAICsharpFun.Domain.Campaign(0, 3, "Granted", "", DateTime.UtcNow);
        db.Campaigns.Add(campaign);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.CampaignMembers.Add(new CampaignMember
        {
            CampaignId = campaign.Id,
            UserId = 3,
            Role = CampaignRole.Owner,
            Status = MembershipStatus.Accepted,
            InvitedAt = DateTime.UtcNow,
        });

        var act = () => db.SaveChangesAsync(TestContext.Current.CancellationToken);
        await act.Should().NotThrowAsync();
    }
}