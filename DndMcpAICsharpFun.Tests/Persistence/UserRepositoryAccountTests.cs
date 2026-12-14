using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;

using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Persistence;

[Collection("postgres")]
public sealed class UserRepositoryAccountTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

    private readonly FakeTimeProvider _clock = new(Now);
    private UserRepository _repo = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new UserRepository(new TestDb(pg), _clock);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly UserListQuery Everyone = new(null, UserStatusFilter.All, null, 1, 1000);

    private static UserListQuery Query(
        string? search = null, UserStatusFilter status = UserStatusFilter.ActiveAndDisabled,
        IReadOnlySet<string>? only = null, int page = 1, int size = 15) => new(search, status, only, page, size);

    private async Task<long> Seed(string name, string? email = null, UserStatus status = UserStatus.Active)
    {
        var id = await _repo.CreateLinkedAsync($"sub-{name}", name, email, Ct);
        if (status != UserStatus.Active) await _repo.SetStatusAsync(id, status, Now, Now.AddMonths(6), Ct);
        return id;
    }

    [Fact]
    public async Task Page_returns_the_slice_and_the_filtered_total()
    {
        foreach (var n in new[] { "u1", "u2", "u3", "u4", "u5" }) await Seed(n);
        await _repo.EnsureServiceUserAsync("eval", Ct);

        var second = await _repo.ListAccountsPageAsync(Query(page: 2, size: 2), Ct);

        second.Total.Should().Be(5);
        second.Items.Select(u => u.Username).Should().Equal("u3", "u4");
        (await _repo.ListAccountsPageAsync(Query(page: 3, size: 2), Ct)).Items.Select(u => u.Username).Should().Equal("u5");
        (await _repo.ListAccountsPageAsync(Query(page: 0, size: 2), Ct)).Items.Select(u => u.Username).Should().Equal("u1", "u2");
    }

    [Fact]
    public async Task Status_filters_and_the_default_hides_deleted()
    {
        await Seed("act");
        await Seed("dis", status: UserStatus.Disabled);
        await Seed("del", status: UserStatus.Deleted);

        Names(await _repo.ListAccountsPageAsync(Query(), Ct)).Should().Equal("act", "dis");
        Names(await _repo.ListAccountsPageAsync(Query(status: UserStatusFilter.All), Ct)).Should().Equal("act", "del", "dis");
        Names(await _repo.ListAccountsPageAsync(Query(status: UserStatusFilter.Active), Ct)).Should().Equal("act");
        Names(await _repo.ListAccountsPageAsync(Query(status: UserStatusFilter.Disabled), Ct)).Should().Equal("dis");
        Names(await _repo.ListAccountsPageAsync(Query(status: UserStatusFilter.Deleted), Ct)).Should().Equal("del");
    }

    [Fact]
    public async Task Search_matches_username_or_email_case_insensitively_and_percent_is_literal()
    {
        await Seed("Alice", "a@x.test");
        await Seed("bob", "Carol.Smith@x.test");
        await Seed("100%dave", null);
        await Seed("under_score", null);
        await Seed("underXscore", null);

        Names(await _repo.ListAccountsPageAsync(Query("ALI"), Ct)).Should().Equal("Alice");
        Names(await _repo.ListAccountsPageAsync(Query("carol.smith"), Ct)).Should().Equal("bob");
        Names(await _repo.ListAccountsPageAsync(Query("%"), Ct)).Should().Equal("100%dave");
        Names(await _repo.ListAccountsPageAsync(Query("r_s"), Ct)).Should().Equal("under_score");
        Names(await _repo.ListAccountsPageAsync(Query("  bob  "), Ct)).Should().Equal("bob");
        (await _repo.ListAccountsPageAsync(Query("   "), Ct)).Total.Should().Be(5);
    }

    [Fact]
    public async Task OnlySubjects_restricts_to_those_accounts_and_counts_them()
    {
        await Seed("a");
        await Seed("b");
        await Seed("c");

        var page = await _repo.ListAccountsPageAsync(Query(only: new HashSet<string> { "sub-a", "sub-c", "sub-gone" }), Ct);

        page.Items.Select(u => u.Username).Should().Equal("a", "c");
        page.Total.Should().Be(2);
        (await _repo.ListAccountsPageAsync(Query(only: new HashSet<string>()), Ct)).Total.Should().Be(0);
    }

    [Fact]
    public async Task Eval_service_user_is_never_listed()
    {
        await _repo.EnsureServiceUserAsync("eval", Ct);
        await Seed("a");

        (await _repo.ListAccountsPageAsync(Query(status: UserStatusFilter.All, search: "eval"), Ct)).Total.Should().Be(0);
    }

    private static string[] Names(UserAccountPage page) => page.Items.Select(u => u.Username).ToArray();

    [Fact]
    public async Task CreateLinked_then_list_shows_active_account()
    {
        var id = await _repo.CreateLinkedAsync("sub-1", "alice", "a@x.test", Ct);

        var accounts = (await _repo.ListAccountsPageAsync(Everyone, Ct)).Items;

        var alice = accounts.Should().ContainSingle().Subject;
        alice.Id.Should().Be(id);
        alice.Status.Should().Be(UserStatus.Active);
        alice.KeycloakSubject.Should().Be("sub-1");
        alice.CreatedAt.Should().Be(Now);
        alice.LastSignInAt.Should().BeNull();
    }

    [Fact]
    public async Task List_excludes_eval_service_user_and_orders_by_username()
    {
        await _repo.EnsureServiceUserAsync("eval", Ct);
        await _repo.CreateLinkedAsync("s2", "zed", null, Ct);
        await _repo.CreateLinkedAsync("s1", "amy", null, Ct);

        var accounts = (await _repo.ListAccountsPageAsync(Everyone, Ct)).Items;

        accounts.Select(a => a.Username).Should().Equal("amy", "zed");
    }

    [Fact]
    public async Task SetStatus_deleted_sets_dates_and_ListPurgeDue_returns_only_due()
    {
        var due = await _repo.CreateLinkedAsync("s1", "due", null, Ct);
        var later = await _repo.CreateLinkedAsync("s2", "later", null, Ct);
        var active = await _repo.CreateLinkedAsync("s3", "active", null, Ct);
        await _repo.SetStatusAsync(due, UserStatus.Deleted, Now.AddDays(-31), Now.AddDays(-1), Ct);
        await _repo.SetStatusAsync(later, UserStatus.Deleted, Now, Now.AddDays(30), Ct);

        var dueUser = await _repo.GetAsync(due, Ct);
        dueUser!.Status.Should().Be(UserStatus.Deleted);
        dueUser.DeletedAt.Should().Be(Now.AddDays(-31));
        dueUser.PurgeAfter.Should().Be(Now.AddDays(-1));
        (await _repo.GetStatusAsync(active, Ct)).Should().Be(UserStatus.Active);
        (await _repo.GetStatusAsync(long.MaxValue, Ct)).Should().BeNull();

        var purge = await _repo.ListPurgeDueAsync(Now, Ct);

        purge.Select(u => u.Id).Should().Equal(due);
    }

    [Fact]
    public async Task Upsert_sets_last_sign_in_and_keeps_status()
    {
        var first = await _repo.UpsertByKeycloakSubjectAsync("s1", "bob", null, Ct);
        first.Status.Should().Be(UserStatus.Active);
        (await _repo.GetAsync(first.UserId, Ct))!.LastSignInAt.Should().Be(Now);

        _clock.Advance(TimeSpan.FromHours(2));
        var second = await _repo.UpsertByKeycloakSubjectAsync("s1", "bob2", "b@x.test", Ct);

        second.UserId.Should().Be(first.UserId);
        var stored = await _repo.FindBySubjectAsync("s1", Ct);
        stored!.LastSignInAt.Should().Be(Now.AddHours(2));
        stored.Username.Should().Be("bob2");
        stored.Status.Should().Be(UserStatus.Active);
    }

    [Fact]
    public async Task Upsert_of_disabled_user_returns_disabled_status()
    {
        var id = await _repo.CreateLinkedAsync("s1", "carl", null, Ct);
        await _repo.SetStatusAsync(id, UserStatus.Disabled, null, null, Ct);

        var result = await _repo.UpsertByKeycloakSubjectAsync("s1", "carl", null, Ct);

        result.UserId.Should().Be(id);
        result.Status.Should().Be(UserStatus.Disabled);
        (await _repo.GetStatusAsync(id, Ct)).Should().Be(UserStatus.Disabled);
    }

    [Fact]
    public async Task Upsert_of_disabled_user_does_not_stamp_last_sign_in()
    {
        var id = await _repo.CreateLinkedAsync("s1", "carl", null, Ct);
        await _repo.SetStatusAsync(id, UserStatus.Disabled, null, null, Ct);

        await _repo.UpsertByKeycloakSubjectAsync("s1", "carl", null, Ct);

        (await _repo.GetAsync(id, Ct))!.LastSignInAt.Should().BeNull();
    }

    [Fact]
    public async Task Upsert_throttles_the_write_unless_profile_changed_or_stale()
    {
        var id = (await _repo.UpsertByKeycloakSubjectAsync("s1", "carl", "c@x", Ct)).UserId;
        (await _repo.GetAsync(id, Ct))!.LastSignInAt.Should().Be(Now);

        _clock.Advance(TimeSpan.FromMinutes(1));
        await _repo.UpsertByKeycloakSubjectAsync("s1", "carl", "c@x", Ct);
        (await _repo.GetAsync(id, Ct))!.LastSignInAt.Should().Be(Now, "unchanged profile within 5 minutes needs no write");

        await _repo.UpsertByKeycloakSubjectAsync("s1", "carl", "new@x", Ct);
        var changed = (await _repo.GetAsync(id, Ct))!;
        changed.Email.Should().Be("new@x");
        changed.LastSignInAt.Should().Be(Now.AddMinutes(1), "a changed profile is written at once");

        _clock.Advance(TimeSpan.FromMinutes(5));
        await _repo.UpsertByKeycloakSubjectAsync("s1", "carl", "new@x", Ct);
        (await _repo.GetAsync(id, Ct))!.LastSignInAt.Should().Be(Now.AddMinutes(6), "a stale stamp is refreshed");
    }
}