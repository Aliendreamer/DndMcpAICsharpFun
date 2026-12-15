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
            INSERT INTO "Heroes" ("UserId","CampaignId","Name","CreatedAt")
            VALUES ({A},{_campaignId},'Party One',now()), ({A},{_campaignId},'Party Two',now())
            """, Ct);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Heroes" ("UserId","CampaignId","Name","CreatedAt","PracticeEdition")
            VALUES ({A},NULL,'Practice',now(),0)
            """, Ct);
        _practiceHeroId = await db.Heroes.Where(h => h.Name == "Practice").Select(h => h.Id).SingleAsync(Ct);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task Non_member_sees_no_private_campaign()
    {
        using var _ = pg.Session.RunAsUser(B);

        var repo = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        (await repo.GetByIdAsync(_campaignId, B)).Should().BeNull();

        await using var db = new TestDb(pg).CreateDbContext();
        (await db.Campaigns.CountAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public async Task No_scope_sees_nothing()
    {
        await using var db = new TestDb(pg).CreateDbContext();

        (await db.Heroes.CountAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public async Task System_mode_sees_everything()
    {
        using var _ = pg.Session.EnterSystemMode("test");

        await using var db = new TestDb(pg).CreateDbContext();
        (await db.Heroes.CountAsync(Ct)).Should().Be(3);
    }

    [Fact]
    public async Task Admin_reads_but_cannot_update()
    {
        using var _ = pg.Session.RunAsUser(Admin, isAdmin: true);

        await using var db = new TestDb(pg).CreateDbContext();
        (await db.Campaigns.CountAsync(c => c.Id == _campaignId, Ct)).Should().Be(1);
        var changed = await db.Campaigns.Where(c => c.Id == _campaignId)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.Name, "Hijacked"), Ct);
        changed.Should().Be(0);
    }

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