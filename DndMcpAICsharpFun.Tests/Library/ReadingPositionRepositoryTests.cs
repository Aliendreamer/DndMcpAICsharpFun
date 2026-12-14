using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Library;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Library;

[Collection("postgres")]
public sealed class ReadingPositionRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private ReadingPositionRepository Repo() => new(new TestDb(pg), _time);

    private async Task<long> NewUserAsync()
    {
        await using var db = pg.NewContext();
        var user = new User(0, $"reader-{Guid.NewGuid():N}");
        db.Users.Add(user);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return user.Id;
    }

    [Fact]
    public async Task Get_is_null_before_any_save()
    {
        var user = await NewUserAsync();
        using var _ = pg.Session.RunAsUser(user);

        (await Repo().GetAsync(user, "phb14", TestContext.Current.CancellationToken)).Should().BeNull();
    }

    [Fact]
    public async Task Save_then_get()
    {
        var user = await NewUserAsync();
        using var _ = pg.Session.RunAsUser(user);
        var repo = Repo();

        await repo.SaveAsync(user, "phb14", 42, TestContext.Current.CancellationToken);

        (await repo.GetAsync(user, "phb14", TestContext.Current.CancellationToken)).Should().Be(42);
    }

    [Fact]
    public async Task Saving_again_replaces()
    {
        var user = await NewUserAsync();
        using var _ = pg.Session.RunAsUser(user);
        var repo = Repo();
        await repo.SaveAsync(user, "phb14", 42, TestContext.Current.CancellationToken);
        _time.Advance(TimeSpan.FromMinutes(5));

        await repo.SaveAsync(user, "phb14", 77, TestContext.Current.CancellationToken);

        await using var db = pg.NewContext();
        var rows = await db.BookReadingPositions.AsNoTracking().ToListAsync(TestContext.Current.CancellationToken);
        rows.Should().ContainSingle();
        rows[0].PdfPage.Should().Be(77);
        rows[0].UpdatedAt.Should().Be(_time.GetUtcNow().UtcDateTime);
    }

    [Fact]
    public async Task Users_do_not_share_positions()
    {
        var a = await NewUserAsync();
        var b = await NewUserAsync();
        var repo = Repo();

        using (pg.Session.RunAsUser(a))
            await repo.SaveAsync(a, "phb14", 10, TestContext.Current.CancellationToken);
        using (pg.Session.RunAsUser(b))
            await repo.SaveAsync(b, "phb14", 20, TestContext.Current.CancellationToken);

        using (pg.Session.RunAsUser(a))
            (await repo.GetAsync(a, "phb14", TestContext.Current.CancellationToken)).Should().Be(10);
        using (pg.Session.RunAsUser(b))
            (await repo.GetAsync(b, "phb14", TestContext.Current.CancellationToken)).Should().Be(20);
    }

    [Fact]
    public async Task Two_saves_at_once_leave_one_row()
    {
        var user = await NewUserAsync();
        using var _ = pg.Session.RunAsUser(user);
        var ct = TestContext.Current.CancellationToken;

        await Task.WhenAll(Repo().SaveAsync(user, "phb14", 5, ct), Repo().SaveAsync(user, "phb14", 6, ct));

        await using var db = pg.NewContext();
        (await db.BookReadingPositions.CountAsync(ct)).Should().Be(1);
    }
}