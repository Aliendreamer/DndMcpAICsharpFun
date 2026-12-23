using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>
/// Replays the <c>CampaignSessions</c> migration against a throwaway database (same approach as
/// <see cref="CampaignMembersMigrationTests"/>): existing rows get no session, and it can be taken back.
/// </summary>
[Collection("postgres")]
public sealed class CampaignSessionsMigrationTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string PreviousMigration = "20261222232254_MapLibrary";
    private const string MigrationUnderTest = "20261223001215_CampaignSessions";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly string _databaseName = $"campaign_sessions_migration_test_{Guid.NewGuid():N}";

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

    [Fact]
    public async Task Existing_rows_get_no_session_and_Down_followed_by_Up_works()
    {
        await using var db = NewContext();
        await db.Database.MigrateAsync(PreviousMigration, Ct);
        var campaign = new DndMcpAICsharpFun.Domain.Campaign(0, 7, "One", "", DateTime.UtcNow);
        db.Campaigns.Add(campaign);
        await db.SaveChangesAsync(Ct);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Notes" ("UserId", "CampaignId", "Title", "Content", "CreatedAt", "UpdatedAt")
            VALUES (7, {campaign.Id}, 'old', 'x', now(), now())
            """, Ct);

        await db.Database.MigrateAsync(MigrationUnderTest, Ct);
        (await db.Notes.Select(n => n.SessionId).SingleAsync(Ct)).Should().BeNull();

        await db.Database.MigrateAsync(PreviousMigration, Ct);
        await db.Database.MigrateAsync(MigrationUnderTest, Ct);

        (await db.Notes.CountAsync(Ct)).Should().Be(1);
        (await db.CampaignSessions.CountAsync(Ct)).Should().Be(0);
    }
}
