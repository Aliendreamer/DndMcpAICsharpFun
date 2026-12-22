using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>MapLibrary</c> migration against a throwaway database (same approach as
/// <see cref="CampaignMembersMigrationTests"/>): it refuses to drop stored maps, and it can be taken back.
/// </summary>
[Collection("postgres")]
public sealed class MapLibraryMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261222082809_CampaignMaps";
    private const string MigrationUnderTest = "20261222232254_MapLibrary";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly string _databaseName = $"map_library_migration_test_{Guid.NewGuid():N}";

    public async ValueTask InitializeAsync() => await OnServerAsync($"CREATE DATABASE \"{_databaseName}\"");

    public async ValueTask DisposeAsync() =>
        await OnServerAsync($"DROP DATABASE IF EXISTS \"{_databaseName}\" WITH (FORCE)");

    private async Task OnServerAsync(string sql)
    {
        await using var server = new NpgsqlConnection(pg.Container.GetConnectionString());
        await server.OpenAsync();
        await using var command = server.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }

    private AppDbContext NewContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseNpgsql(new NpgsqlConnectionStringBuilder(pg.Container.GetConnectionString())
        {
            Database = _databaseName,
        }.ConnectionString).Options);

    private static async Task<List<string>> ColumnsAsync(AppDbContext db, string table) =>
        await db.Database
            .SqlQuery<string>(
                $"""SELECT column_name AS "Value" FROM information_schema.columns WHERE table_name = {table}""")
            .ToListAsync(Ct);

    [Fact]
    public async Task A_stored_map_stops_the_migration_with_its_own_message_and_stays()
    {
        await using var db = NewContext();
        await db.Database.MigrateAsync(PreviousMigration, Ct);
        var campaign = new DndMcpAICsharpFun.Domain.Campaign(0, 7, "One", "", DateTime.UtcNow);
        db.Campaigns.Add(campaign);
        await db.SaveChangesAsync(Ct);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "CampaignMaps" ("CampaignId", "Name", "ImageKey", "Bytes", "Width", "Height", "Source",
                                        "ShownToPlayers", "OnTable", "CreatedAt", "UpdatedAt")
            VALUES ({campaign.Id}, 'Old crypt', {Guid.NewGuid()}, 1, 1, 1, 'Uploaded', false, false, now(), now())
            """, Ct);

        var act = () => db.Database.MigrateAsync(MigrationUnderTest, Ct);

        (await act.Should().ThrowAsync<PostgresException>()).Which.MessageText
            .Should().StartWith("CampaignMaps holds maps");
        var rows = await db.Database.SqlQuery<int>($"""SELECT count(*)::int AS "Value" FROM "CampaignMaps" """)
            .SingleAsync(Ct);
        rows.Should().Be(1);
        (await ColumnsAsync(db, "Maps")).Should().BeEmpty();
    }

    [Fact]
    public async Task Down_followed_by_Up_works_on_an_empty_database()
    {
        await using var db = NewContext();
        await db.Database.MigrateAsync(MigrationUnderTest, Ct);

        await db.Database.MigrateAsync(PreviousMigration, Ct);
        (await ColumnsAsync(db, "Maps")).Should().BeEmpty();
        (await ColumnsAsync(db, "CampaignMaps")).Should().Contain("ImageKey").And.NotContain("MapId");

        await db.Database.MigrateAsync(MigrationUnderTest, Ct);
        (await ColumnsAsync(db, "CampaignMaps")).Should().Contain("MapId").And.NotContain("ImageKey");
        (await ColumnsAsync(db, "Maps")).Should().Contain("ImageKey");
    }
}
