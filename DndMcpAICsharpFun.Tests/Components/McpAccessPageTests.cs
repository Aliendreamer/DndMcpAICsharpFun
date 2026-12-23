using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The MCP access page over the real repository: the Create key and Confirm revoke buttons.</summary>
[Collection("postgres")]
public sealed class McpAccessPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private GatedDbFactory _db = null!;
    private long _user;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        _user = await new UserRepository(new TestDb(pg), TimeProvider.System).CreateAsync("mira", Ct);
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<McpAccess> Render()
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("mira");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, _user.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new McpApiKeyRepository(_db, TimeProvider.System, pg.Session));
        var cut = _ctx.Render<McpAccess>();
        cut.WaitForAssertion(() => cut.Find(".mcp-key-list").TextContent.Should().Contain("No keys yet."), Wait);
        return cut;
    }

    private async Task<int> KeysAsync()
    {
        using var _ = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.McpApiKeys.CountAsync(Ct);
    }

    private static AngleSharp.Dom.IElement Create(IRenderedComponent<McpAccess> cut) => cut.Find(".mcp-create button");

    [Fact]
    public async Task A_second_press_makes_no_second_key_and_the_button_unlocks()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        cut.Do(() => cut.Find(".mcp-create input").Change("Desktop"));
        var before = _db.Calls;
        var gate = _db.Hold();

        cut.Do(() => Create(cut).Click());
        cut.WaitForAssertion(() => Create(cut).HasAttribute("disabled").Should().BeTrue(), Wait);
        cut.Do(() => Create(cut).Click());
        await cut.InvokeAsync(() => { });
        _db.Calls.Should().Be(before + 1);
        _db.Before = null;
        gate.SetResult();

        cut.WaitForAssertion(() => cut.FindAll(".mcp-key-list .hero-list-item").Should().ContainSingle(), Wait);
        Create(cut).HasAttribute("disabled").Should().BeFalse();
        (await KeysAsync()).Should().Be(1);
    }

    [Fact]
    public async Task A_blank_name_is_refused_with_the_reason()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => cut.Find(".mcp-create p.error").TextContent.Should().Be("Name must be 1 to 100 characters."), Wait);
        (await KeysAsync()).Should().Be(0);
    }

    [Fact]
    public void A_failed_create_keeps_the_key_just_shown_and_what_was_typed()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        cut.Do(() => cut.Find(".mcp-create input").Change("Desktop"));
        cut.Do(() => Create(cut).Click());
        cut.WaitForAssertion(() => cut.Find(".mcp-secret-key"), Wait);
        var shown = cut.Find(".mcp-secret-key").TextContent;
        cut.Do(() => cut.Find(".mcp-create input").Change("Laptop"));
        _db.Fail();

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => cut.Find(".mcp-create p.error").TextContent.Should().Be("The key couldn't be created. Try again."), Wait);
        cut.Find(".mcp-secret-key").TextContent.Should().Be(shown);
        cut.Find(".mcp-create input").GetAttribute("value").Should().Be("Laptop");
        Create(cut).HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public void A_key_is_still_shown_when_the_list_cant_be_read_again()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        cut.Do(() => cut.Find(".mcp-create input").Change("Desktop"));
        var made = 0;
        _db.Before = () => ++made == 1 ? Task.CompletedTask : Task.FromException(new InvalidOperationException("db down"));

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => cut.Find(".mcp-create p.error").TextContent
            .Should().Be("The key was made, but the list couldn't be read again. Reload the page."), Wait);
        cut.Find(".mcp-secret-key").TextContent.Should().StartWith(McpApiKeyRepository.KeyPrefix);
    }

    private IRenderedComponent<McpAccess> RenderWithKeyToRevoke()
    {
        var cut = Render();
        cut.Do(() => cut.Find(".mcp-create input").Change("Desktop"));
        cut.Do(() => Create(cut).Click());
        cut.WaitForAssertion(() => cut.Find(".mcp-row-actions button"), Wait);
        cut.Do(() => cut.Find(".mcp-row-actions button").Click());
        cut.WaitForAssertion(() => cut.Find(".mcp-row-actions .btn-danger"), Wait);
        return cut;
    }

    private static AngleSharp.Dom.IElement Confirm(IRenderedComponent<McpAccess> cut) => cut.Find(".mcp-row-actions .btn-danger");

    private async Task<bool> RevokedAsync()
    {
        using var _ = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        return (await db.McpApiKeys.SingleAsync(Ct)).RevokedAt is not null;
    }

    [Fact]
    public async Task A_second_press_on_confirm_revoke_does_nothing()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = RenderWithKeyToRevoke();
        var before = _db.Calls;
        var gate = _db.Hold();

        var first = Confirm(cut).ClickAsync(new());
        var second = Confirm(cut).ClickAsync(new());
        await cut.InvokeAsync(() => { });
        _db.Calls.Should().Be(before + 1);
        Confirm(cut).HasAttribute("disabled").Should().BeTrue();
        _db.Before = null;
        gate.SetResult();
        await Task.WhenAll(first, second);

        cut.Find(".mcp-key-list").TextContent.Should().Contain("revoked");
        (await RevokedAsync()).Should().BeTrue();
    }

    [Fact]
    public async Task A_failed_revoke_is_said_and_the_key_stays()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = RenderWithKeyToRevoke();
        var calls = 0;
        _db.Before = () => ++calls == 1 ? Task.FromException(new InvalidOperationException("db down")) : Task.CompletedTask;

        await Confirm(cut).ClickAsync(new());

        cut.Find(".mcp-key-list p.error[role=alert]").TextContent.Should().Be("The key couldn't be revoked. Try again.");
        calls.Should().Be(2, "the list is read again");
        cut.Find(".mcp-row-actions button").TextContent.Should().Be("Revoke");
        (await RevokedAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task A_revoke_while_only_looking_shows_the_look_only_bar()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = RenderWithKeyToRevoke();
        var calls = 0;
        _db.Before = () => ++calls == 1 ? Task.FromException(new LookOnlyException()) : Task.CompletedTask;

        await Confirm(cut).ClickAsync(new());

        cut.Markup.Should().Contain(LookOnlyException.Text);
        cut.FindAll(".mcp-key-list p.error[role=alert]").Should().BeEmpty();
        (await RevokedAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task A_create_while_only_looking_shows_the_look_only_line()
    {
        using var _ = pg.Session.RunAsUser(_user);
        var cut = Render();
        cut.Do(() => cut.Find(".mcp-create input").Change("Desktop"));
        _db.Before = () => Task.FromException(new LookOnlyException());

        cut.Do(() => Create(cut).Click());

        cut.WaitForAssertion(() => cut.Find(".mcp-create p.error").TextContent.Should().Be(LookOnlyException.Text), Wait);
        (await KeysAsync()).Should().Be(0);
    }
}
