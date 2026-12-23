using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages.Admin;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Infrastructure.Chat;
using DndMcpAICsharpFun.Infrastructure.Langfuse;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The admin Eval page over the real run service without a worker (no case is ever run): its buttons.</summary>
[Collection("postgres")]
public sealed class AdminEvalPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);

    private readonly BunitContext _ctx = new();
    private readonly string _dir = Directory.CreateTempSubdirectory("eval-page-").FullName;
    private readonly GatedStatus _status = new();
    private GatedDbFactory _db = null!;
    private EvalRunService _service = null!;

    /// <summary>Every user is active unless a test says otherwise; <see cref="Before"/> can hold back or fail the check.</summary>
    private sealed class GatedStatus() : UserStatusCache(null!, null!)
    {
        public Func<Task>? Before { get; set; }
        public bool Active { get; set; } = true;
        public int Calls { get; private set; }

        public override async Task<bool> IsActiveAsync(long userId, CancellationToken ct)
        {
            Calls++;
            if (Before is { } before) await before();
            return Active;
        }
    }

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _db = new GatedDbFactory(new TestDb(pg));
        File.WriteAllText(Path.Combine(_dir, EvalSetInfo.CasesFile(EvalSet.Reference)),
            """[{"id":"c1","category":"rules","prompt":"p","expectedTools":["get_entity"],"answerFacts":[{"variants":["x"]}]}]""");
    }

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        Directory.Delete(_dir, recursive: true);
        return ValueTask.CompletedTask;
    }

    private IRenderedComponent<AdminEval> Render()
    {
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("root");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "1"));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var repo = new EvalRunRepository(_db);
        var options = Options.Create(new EvalOptions { CasesDir = _dir, ReportsDir = _dir });
        _service = new EvalRunService(repo, new EvalReportImporter(repo, options, NullLogger<EvalReportImporter>.Instance), _status,
            options, Options.Create(new ChatModelOptions { Model = "test-model" }), TimeProvider.System, NullLogger<EvalRunService>.Instance);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(_service);
        _ctx.Services.AddSingleton(repo);
        _ctx.Services.AddSingleton(Options.Create(new LangfuseOptions()));
        var cut = _ctx.Render<AdminEval>();
        cut.WaitForAssertion(() => cut.Markup.Should().Contain("No completed runs yet."), Wait);
        return cut;
    }

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<AdminEval> cut, string text) =>
        cut.FindAll("button").Single(b => b.TextContent.Trim() == text);

    private static AngleSharp.Dom.IElement Notice(IRenderedComponent<AdminEval> cut) => cut.Find(".admin-body > .toast");

    [Fact]
    public async Task A_second_press_of_Import_imports_once_and_unlocks()
    {
        var cut = Render();
        var gate = new TaskCompletionSource();
        _status.Before = () => gate.Task;

        cut.Do(() => Button(cut, "Import reports").Click());
        cut.WaitForAssertion(() => Button(cut, "Import reports").HasAttribute("disabled").Should().BeTrue(), Wait);
        Button(cut, "Start run").HasAttribute("disabled").Should().BeTrue();
        cut.Find("select").HasAttribute("disabled").Should().BeTrue();
        cut.Do(() => Button(cut, "Import reports").Click());
        await cut.InvokeAsync(() => { });
        _status.Calls.Should().Be(1);
        gate.SetResult();

        cut.WaitForAssertion(() => Button(cut, "Import reports").HasAttribute("disabled").Should().BeFalse(), Wait);
        cut.Find(".eval-controls span[role=status]").TextContent.Should().NotBeEmpty();
    }

    [Fact]
    public void A_failed_import_is_told_and_unlocks()
    {
        var cut = Render();
        _status.Before = () => Task.FromException(new InvalidOperationException("boom"));

        cut.Do(() => Button(cut, "Import reports").Click());

        cut.WaitForAssertion(() => Notice(cut).TextContent.Should().Be("Could not import reports: boom"), Wait);
        Notice(cut).ClassList.Should().Contain("toast--error");
        Button(cut, "Import reports").HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public void A_refused_start_is_a_warning_and_the_next_action_removes_it()
    {
        var cut = Render();
        _status.Active = false;
        cut.Do(() => Button(cut, "Start run").Click());
        cut.WaitForAssertion(() => Button(cut, "Start"), Wait);

        cut.Do(() => Button(cut, "Start").Click());

        cut.WaitForAssertion(() => Notice(cut).TextContent.Should().Be("Your account is no longer active; nothing was started."), Wait);
        Notice(cut).ClassList.Should().Contain("toast--warn");
        _status.Active = true;
        cut.Do(() => Button(cut, "Import reports").Click());
        cut.WaitForAssertion(() => cut.FindAll(".admin-body > .toast").Should().BeEmpty(), Wait);
    }

    [Fact]
    public async Task A_failed_start_is_told_and_no_run_is_left_behind()
    {
        var cut = Render();
        cut.Do(() => Button(cut, "Start run").Click());
        cut.WaitForAssertion(() => Button(cut, "Start"), Wait);
        _db.Fail();

        cut.Do(() => Button(cut, "Start").Click());

        cut.WaitForAssertion(() => Notice(cut).TextContent.Should().Be("Could not start the run: db down"), Wait);
        Notice(cut).ClassList.Should().Contain("toast--error");
        Button(cut, "Start run").HasAttribute("disabled").Should().BeFalse();
        _service.IsRunning.Should().BeFalse();
        await using var db = new TestDb(pg).CreateDbContext();
        (await db.EvalRuns.CountAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public async Task A_second_press_of_Cancel_run_asks_once()
    {
        var cut = Render();
        // a queued run without a worker: nothing executes it
        (await _service.StartAsync(EvalSet.Reference, 1, Ct)).Started.Should().BeTrue();
        cut.WaitForAssertion(() => Button(cut, "Cancel run"), Wait);
        var before = _status.Calls;
        var gate = new TaskCompletionSource();
        _status.Before = () => gate.Task;

        cut.Do(() => Button(cut, "Cancel run").Click());
        cut.WaitForAssertion(() => Button(cut, "Cancel run").HasAttribute("disabled").Should().BeTrue(), Wait);
        cut.Do(() => Button(cut, "Cancel run").Click());
        await cut.InvokeAsync(() => { });
        _status.Calls.Should().Be(before + 1);
        _status.Active = false;
        gate.SetResult();

        cut.WaitForAssertion(() => Notice(cut).TextContent.Should().Be("Your account is no longer active; nothing was cancelled."), Wait);
        Notice(cut).ClassList.Should().Contain("toast--error");
    }
}
