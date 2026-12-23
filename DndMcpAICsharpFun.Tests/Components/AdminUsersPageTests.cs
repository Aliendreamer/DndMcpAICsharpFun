using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages.Admin;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.Admin;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Tests.Admin;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using NSubstitute.ExceptionExtensions;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The admin Users page over the real service with a substitute Keycloak: its buttons that change accounts.</summary>
[Collection("postgres")]
public sealed class AdminUsersPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly IKeycloakAdminClient _kc = Substitute.For<IKeycloakAdminClient>();
    private long _admin;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var repo = new UserRepository(new TestDb(pg), TimeProvider.System);
        _admin = await repo.CreateLinkedAsync("kc-admin", "root", null, Ct);
        await repo.CreateLinkedAsync("kc-alice", "alice", "a@x.test", Ct);
        _kc.GetRealmRoleMemberIdsAsync(KeycloakSignIn.AdminRole, Arg.Any<CancellationToken>()).Returns(new HashSet<string>());
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<AdminUsers> Render()
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("root");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, _admin.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var db = new TestDb(pg);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new UserAdminService(new UserRepository(db, TimeProvider.System), _kc, new FakeUserStatus(),
            new FusionCache(new FusionCacheOptions()), TimeProvider.System, NullLogger<UserAdminService>.Instance));
        _ctx.Services.AddSingleton(new ViewAsRepository(db, pg.Session, TimeProvider.System, new FusionCache(new FusionCacheOptions())));
        var cut = _ctx.Render<AdminUsers>();
        cut.WaitForAssertion(() => cut.Find(".admin-table").TextContent.Should().Contain("alice"), Wait);
        return cut;
    }

    private static AngleSharp.Dom.IElement Reset(IRenderedComponent<AdminUsers> cut) =>
        cut.FindAll("tr").Single(r => r.TextContent.Contains("alice"))
            .QuerySelectorAll("button").Single(b => b.TextContent.Trim() == "Send reset email");

    private static string Toast(IRenderedComponent<AdminUsers> cut) => cut.Find(".toast").TextContent;

    // Looked up and typed on the renderer's thread: a render between the two would drop the text.
    private static async Task FillNewUserAsync(IRenderedComponent<AdminUsers> cut)
    {
        await cut.InvokeAsync(() => cut.Find(".admin-toolbar button").Click());
        cut.WaitForAssertion(() => cut.FindAll(".admin-form input").Should().HaveCount(2), Wait);
        await cut.InvokeAsync(() => cut.FindAll(".admin-form input")[0].Input("bob"));
        await cut.InvokeAsync(() => cut.FindAll(".admin-form input")[1].Input("b@x.test"));
        cut.WaitForAssertion(() => cut.Find(".admin-form .btn--primary").HasAttribute("disabled").Should().BeFalse(), Wait);
    }

    [Fact]
    public async Task A_second_press_of_a_row_action_runs_it_once_and_unlocks()
    {
        var gate = new TaskCompletionSource();
        _kc.SendUpdatePasswordEmailAsync("kc-alice", Arg.Any<CancellationToken>()).Returns(gate.Task);
        var cut = Render();

        cut.Do(() => Reset(cut).Click());
        cut.WaitForAssertion(() => Reset(cut).HasAttribute("disabled").Should().BeTrue(), Wait);
        cut.Do(() => Reset(cut).Click());
        await cut.InvokeAsync(() => { });
        gate.SetResult();

        cut.WaitForAssertion(() => Toast(cut).Should().Be("Reset email sent to alice."), Wait);
        await _kc.Received(1).SendUpdatePasswordEmailAsync("kc-alice", Arg.Any<CancellationToken>());
        Reset(cut).HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public void An_unreachable_Keycloak_is_told_and_the_button_unlocks()
    {
        _kc.SendUpdatePasswordEmailAsync("kc-alice", Arg.Any<CancellationToken>()).ThrowsAsync(new KeycloakAdminException("down"));
        var cut = Render();

        cut.Do(() => Reset(cut).Click());

        cut.WaitForAssertion(() => Toast(cut).Should().Be("down"), Wait);
        Reset(cut).HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public void An_unexpected_failure_is_told_and_the_button_unlocks()
    {
        _kc.SendUpdatePasswordEmailAsync("kc-alice", Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("boom"));
        var cut = Render();

        cut.Do(() => Reset(cut).Click());

        cut.WaitForAssertion(() => Toast(cut).Should().Be("The action failed."), Wait);
        Reset(cut).HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_second_press_of_Create_makes_one_user_and_the_dialog_closes()
    {
        var gate = new TaskCompletionSource<string>();
        _kc.CreateUserAsync("bob", "b@x.test", Arg.Any<CancellationToken>()).Returns(gate.Task);
        var cut = Render();
        await FillNewUserAsync(cut);
        AngleSharp.Dom.IElement Create() => cut.Find(".admin-form .btn--primary");

        Create().Click();
        cut.WaitForAssertion(() => Create().HasAttribute("disabled").Should().BeTrue(), Wait);
        Create().Click();
        await cut.InvokeAsync(() => { });
        gate.SetResult("kc-bob");

        cut.WaitForAssertion(() => cut.Find(".admin-table").TextContent.Should().Contain("bob"), Wait);
        cut.FindAll(".admin-form").Should().BeEmpty();
        await _kc.Received(1).CreateUserAsync("bob", "b@x.test", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_failed_create_keeps_what_was_typed()
    {
        _kc.CreateUserAsync("bob", "b@x.test", Arg.Any<CancellationToken>()).ThrowsAsync(new KeycloakAdminException("down"));
        var cut = Render();
        await FillNewUserAsync(cut);

        cut.Do(() => cut.Find(".admin-form .btn--primary").Click());

        cut.WaitForAssertion(() => Toast(cut).Should().Be("down"), Wait);
        cut.FindAll(".admin-form input")[0].GetAttribute("value").Should().Be("bob");
        cut.Find(".admin-form .btn--primary").HasAttribute("disabled").Should().BeFalse();
    }
}
