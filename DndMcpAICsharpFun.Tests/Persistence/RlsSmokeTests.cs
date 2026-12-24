using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Campaigns;

using Microsoft.EntityFrameworkCore;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

/// <summary>Row-level security basics, seeded as the owner login and read as the runtime login (dnd_app).</summary>
[Collection("postgres")]
public sealed class RlsSmokeTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;
    private const long A = 1, B = 2, Admin = 3;

    private long _campaignId, _practiceHeroId;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Campaigns" ("UserId","Name","Description","CreatedAt","Edition","AllowedBookKeys","UsesBastions","IsPublic")
            VALUES ({A},'Secret','',now(),0,'[]',false,false)
            """, Ct);
        _campaignId = await db.Campaigns.Select(c => c.Id).SingleAsync(Ct);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "CampaignMembers" ("CampaignId","UserId","Role","Status","InvitedAt","RespondedAt")
            VALUES ({_campaignId},{A},'Owner','Accepted',now(),now())
            """, Ct);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Heroes" ("UserId","CampaignId","Name","CreatedAt","Standing")
            VALUES ({A},{_campaignId},'Party One',now(),'Active'), ({A},{_campaignId},'Party Two',now(),'Former')
            """, Ct);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Heroes" ("UserId","CampaignId","Name","CreatedAt","PracticeEdition")
            VALUES ({A},NULL,'Practice',now(),0)
            """, Ct);
        _practiceHeroId = await db.Heroes.Where(h => h.Name == "Practice").Select(h => h.Id).SingleAsync(Ct);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task Practice_hero_is_owner_only()
    {
        using (pg.Session.RunAsUser(B))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Heroes.CountAsync(h => h.Id == _practiceHeroId, Ct)).Should().Be(0);
        }

        using (pg.Session.RunAsUser(Admin, isAdmin: true))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Heroes.CountAsync(h => h.Id == _practiceHeroId, Ct)).Should().Be(0);
            (await db.Heroes.CountAsync(Ct)).Should().Be(2);
        }

        using (pg.Session.RunAsUser(A))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Heroes.CountAsync(Ct)).Should().Be(3);
        }
    }
}