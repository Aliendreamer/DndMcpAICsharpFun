using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Auth;

[Collection("postgres")]
public sealed class ViewAsRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long AdminId = 1;
    private const long PlayerId = 2;
    private const long OtherId = 3;
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero));
    private ViewAsRepository _repo = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        foreach (var (id, name) in new[] { (AdminId, "alice"), (PlayerId, "bob"), (OtherId, "carol") })
            db.Users.Add(new User(id, name)
            {
                KeycloakSubject = $"sub-{id}", Email = $"{name}@example.com", CreatedAt = DateTimeOffset.UtcNow,
            });
        await db.SaveChangesAsync(Ct);
        _repo = new ViewAsRepository(new TestDb(pg), pg.Session, _clock, new ZiggyCreatures.Caching.Fusion.FusionCache(new ZiggyCreatures.Caching.Fusion.FusionCacheOptions()));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    /// <summary>Inserts a record directly (owner login), for rows whose age SQL decides.</summary>
    private async Task<long> SeedAsync(long target, TimeSpan age, ViewEndReason? reason = null, bool dismissed = false)
    {
        await using var db = pg.NewContext();
        var startedAt = DateTimeOffset.UtcNow - age;
        var row = new ViewAsSession
        {
            AdminUserId = AdminId, TargetUserId = target, StartedAt = startedAt,
            EndedAt = reason is null ? null : startedAt.AddMinutes(5), EndReason = reason,
            NoticeDismissedAt = dismissed ? startedAt.AddHours(1) : null,
        };
        db.ViewAsSessions.Add(row);
        await db.SaveChangesAsync(Ct);
        return row.Id;
    }

    private async Task EachOnItsOwnAsync(params Func<Task>[] parts)
    {
        foreach (var part in parts)
        {
            await InitializeAsync();
            await part();
        }
    }

    [Fact]
    public Task Only_an_admin_reads_view_records_and_nobody_writes_one_for_another_or_changes_one() => EachOnItsOwnAsync(
        A_player_cannot_read_view_records,
        The_target_cannot_read_their_own_view_records,
        An_admin_cannot_insert_a_record_for_another_admin,
        A_player_cannot_insert_a_view_record,
        A_direct_update_outside_system_mode_changes_nothing);

    [Fact]
    public Task A_view_is_listed_ends_once_and_expires_at_the_limit() => EachOnItsOwnAsync(
        An_admin_starts_and_lists_a_view,
        End_is_idempotent_and_works_from_a_read_only_session,
        // advances the clock, so it runs last
        An_open_view_past_the_limit_reads_as_time_limit);

    [Fact]
    public Task The_viewed_user_alone_gets_a_notice_of_a_finished_view_until_they_dismiss_that_date() => EachOnItsOwnAsync(
        The_target_gets_the_latest_date_until_dismissed,
        Dismissing_covers_only_the_date_shown,
        An_open_view_past_the_limit_gives_a_notice,
        The_notice_never_returns_the_admin,
        An_open_view_inside_the_limit_gives_no_notice,
        Another_user_gets_no_notice);

    private async Task An_admin_starts_and_lists_a_view()
    {
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);

        var id = await _repo.StartAsync(AdminId, PlayerId, Ct);
        var list = await _repo.RecentAsync(20, Ct);

        list.Should().ContainSingle().Which.Should().BeEquivalentTo(
            new ViewAsListItem(id, "alice", "bob", _clock.GetUtcNow(), null, null));
    }

    private async Task A_player_cannot_read_view_records()
    {
        await SeedAsync(PlayerId, TimeSpan.FromMinutes(1), ViewEndReason.Exit);
        using var scope = pg.Session.RunAsUser(OtherId);

        (await _repo.RecentAsync(20, Ct)).Should().BeEmpty();
    }

    private async Task The_target_cannot_read_their_own_view_records()
    {
        await SeedAsync(PlayerId, TimeSpan.FromMinutes(1), ViewEndReason.Exit);
        using var scope = pg.Session.RunAsUser(PlayerId);
        await using var db = new TestDb(pg).CreateDbContext();

        (await db.ViewAsSessions.CountAsync(Ct)).Should().Be(0);
        (await _repo.RecentAsync(20, Ct)).Should().BeEmpty();
    }

    private async Task An_admin_cannot_insert_a_record_for_another_admin()
    {
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);

        var act = () => _repo.StartAsync(OtherId, PlayerId, Ct);

        await act.Should().ThrowAsync<DbUpdateException>();
        await using var db = pg.NewContext();
        (await db.ViewAsSessions.CountAsync(Ct)).Should().Be(0);
    }

    private async Task A_direct_update_outside_system_mode_changes_nothing()
    {
        var id = await SeedAsync(PlayerId, TimeSpan.FromMinutes(1));

        foreach (var (user, isAdmin) in new[] { (AdminId, true), (PlayerId, false) })
        {
            using var scope = pg.Session.RunAsUser(user, isAdmin);
            await using var db = new TestDb(pg).CreateDbContext();
            var changed = await db.ViewAsSessions.Where(v => v.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(v => v.EndReason, ViewEndReason.Exit), Ct);
            changed.Should().Be(0, $"user {user} is not in system mode");
        }

        await using var owner = pg.NewContext();
        (await owner.ViewAsSessions.SingleAsync(Ct)).EndReason.Should().BeNull();
    }

    private async Task A_player_cannot_insert_a_view_record()
    {
        using var scope = pg.Session.RunAsUser(OtherId);

        var act = () => _repo.StartAsync(OtherId, PlayerId, Ct);

        await act.Should().ThrowAsync<DbUpdateException>();
        await using var db = pg.NewContext();
        (await db.ViewAsSessions.CountAsync(Ct)).Should().Be(0);
    }

    private async Task An_open_view_past_the_limit_reads_as_time_limit()
    {
        using var scope = pg.Session.RunAsUser(AdminId, isAdmin: true);
        await _repo.StartAsync(AdminId, PlayerId, Ct);
        var started = _clock.GetUtcNow();
        _clock.Advance(ViewAsLimits.Limit + TimeSpan.FromMinutes(10));

        var item = (await _repo.RecentAsync(20, Ct)).Single();

        item.EndedAt.Should().Be(started + ViewAsLimits.Limit);
        item.Reason.Should().Be(ViewEndReason.TimeLimit);
    }

    private async Task End_is_idempotent_and_works_from_a_read_only_session()
    {
        long id;
        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            id = await _repo.StartAsync(AdminId, PlayerId, Ct);

        using (pg.Session.RunAsUser(PlayerId, readOnly: true))
        {
            await _repo.EndAsync(id, ViewEndReason.Exit, Ct);
            _clock.Advance(TimeSpan.FromMinutes(1));
            await _repo.EndAsync(id, ViewEndReason.AdminInactive, Ct);
        }

        await using var db = pg.NewContext();
        var row = await db.ViewAsSessions.SingleAsync(Ct);
        row.EndReason.Should().Be(ViewEndReason.Exit);
        row.EndedAt.Should().Be(new DateTimeOffset(2026, 12, 19, 10, 0, 0, TimeSpan.Zero));
    }

    private async Task The_target_gets_the_latest_date_until_dismissed()
    {
        await SeedAsync(PlayerId, TimeSpan.FromDays(3), ViewEndReason.Exit);
        await SeedAsync(PlayerId, TimeSpan.FromDays(1), ViewEndReason.TimeLimit);
        using var scope = pg.Session.RunAsUser(PlayerId);

        var notice = await _repo.PendingNoticeAsync(Ct);

        notice.Should().BeCloseTo(DateTimeOffset.UtcNow - TimeSpan.FromDays(1), TimeSpan.FromMinutes(1));

        await _repo.DismissNoticesAsync(notice!.Value, Ct);

        (await _repo.PendingNoticeAsync(Ct)).Should().BeNull();
    }

    private async Task Dismissing_covers_only_the_date_shown()
    {
        await SeedAsync(PlayerId, TimeSpan.FromDays(3), ViewEndReason.Exit);
        using var scope = pg.Session.RunAsUser(PlayerId);
        var shown = (await _repo.PendingNoticeAsync(Ct))!.Value;

        // A view that finished after the notice was shown, and so was never seen.
        await SeedAsync(PlayerId, TimeSpan.FromDays(1), ViewEndReason.Exit);
        await _repo.DismissNoticesAsync(shown, Ct);

        (await _repo.PendingNoticeAsync(Ct)).Should().BeCloseTo(DateTimeOffset.UtcNow - TimeSpan.FromDays(1), TimeSpan.FromMinutes(1));
    }

    private async Task An_open_view_past_the_limit_gives_a_notice()
    {
        await SeedAsync(PlayerId, TimeSpan.FromMinutes(45));
        using var scope = pg.Session.RunAsUser(PlayerId);

        (await _repo.PendingNoticeAsync(Ct)).Should().NotBeNull();
    }

    private async Task The_notice_never_returns_the_admin()
    {
        await SeedAsync(PlayerId, TimeSpan.FromDays(1), ViewEndReason.Exit);
        using var scope = pg.Session.RunAsUser(PlayerId);
        await using var db = new TestDb(pg).CreateDbContext();

        // The function's whole result is one timestamp: no admin id or name can come out of it.
        var rows = await db.Database.SqlQuery<DateTimeOffset?>($"SELECT app_view_notice() AS \"Value\"").ToListAsync(Ct);

        rows.Should().ContainSingle().Which.Should().NotBeNull();
        (await _repo.RecentAsync(20, Ct)).Should().BeEmpty("a target cannot read the record itself");
    }

    private async Task An_open_view_inside_the_limit_gives_no_notice()
    {
        await SeedAsync(PlayerId, TimeSpan.FromMinutes(5));
        using var scope = pg.Session.RunAsUser(PlayerId);

        (await _repo.PendingNoticeAsync(Ct)).Should().BeNull();
        await _repo.DismissNoticesAsync(DateTimeOffset.UtcNow, Ct);
        await using var db = pg.NewContext();
        (await db.ViewAsSessions.SingleAsync(Ct)).NoticeDismissedAt.Should().BeNull("a running view is not dismissed early");
    }

    private async Task Another_user_gets_no_notice()
    {
        await SeedAsync(PlayerId, TimeSpan.FromDays(1), ViewEndReason.Exit);
        using var scope = pg.Session.RunAsUser(OtherId);

        (await _repo.PendingNoticeAsync(Ct)).Should().BeNull();
    }
}
