using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Infrastructure.Chat;
using DndMcpAICsharpFun.Infrastructure.Langfuse;
using DndMcpAICsharpFun.Tests.Admin;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Eval;

[Collection("postgres")]
public sealed class EvalRunWorkerTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private string _dir = null!;
    private readonly FakeUserStatus _status = new();
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 14, 10, 0, 0, TimeSpan.Zero));
    private EvalRunRepository _repo = null!;
    private EvalRunService _svc = null!;
    private EvalRunWorker _worker = null!;
    private FakeClient _client = null!;
    private readonly ILangfuseApi _langfuse = new NoOpLangfuseApi();
    private ServiceProvider _provider = null!;

    private sealed class FakeClient : IEvalTurnClient
    {
        public Func<string, int, CancellationToken, Task<TurnDto>> OnTurn { get; set; } = (_, _, _) => Task.FromResult(Pass());
        public int Calls;

        public Task<TurnDto> RunAsync(string prompt, CancellationToken ct, IReadOnlyList<(string Role, string Text)>? history = null, EvalTurnTag? tag = null)
        {
            Tags.Add(tag);
            return OnTurn(prompt, Interlocked.Increment(ref Calls), ct);
        }

        public List<EvalTurnTag?> Tags { get; } = [];
    }

    private static TurnDto Pass() => new("m", "x", ["get_entity"], [new ToolCallDto("get_entity", "{}", "r", null)], 5);

    private static TurnDto Fail() => new("m", "nope", ["get_entity"], [new ToolCallDto("get_entity", "{}", "r", null)], 5);

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _dir = Path.Combine(Path.GetTempPath(), "eval-worker-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _client = new FakeClient();
        _repo = new EvalRunRepository(new TestDb(pg));
        var options = Options.Create(new EvalOptions { CasesDir = _dir, ReportsDir = _dir });
        var importer = new EvalReportImporter(_repo, options, NullLogger<EvalReportImporter>.Instance);
        _svc = new EvalRunService(
            _repo, importer, _status, options,
            Options.Create(new EntityExtractionOptions { CanonicalDirectory = _dir }),
            Options.Create(new ChatModelOptions { Model = "test-model" }), _clock, NullLogger<EvalRunService>.Instance);
        var services = new ServiceCollection();
        services.AddSingleton<IEvalTurnClient>(_client);
        _provider = services.BuildServiceProvider();
        _worker = new EvalRunWorker(
            _svc, _repo, importer, _provider.GetRequiredService<IServiceScopeFactory>(),
            new LangfuseEvalSink(_langfuse, NullLogger<LangfuseEvalSink>.Instance), _clock, NullLogger<EvalRunWorker>.Instance);
    }

    public async ValueTask DisposeAsync()
    {
        await _provider.DisposeAsync();
        if (Directory.Exists(_dir))
            Directory.Delete(_dir, true);
    }

    private void WriteCases(int count)
    {
        var cases = Enumerable.Range(0, count).Select(i =>
            $$"""{"id":"c{{i}}","category":"rules","prompt":"p{{i}}","expectedTools":["get_entity"],"answerFacts":[{"variants":["x"]}]}""");
        File.WriteAllText(Path.Combine(_dir, "reference.json"), "[" + string.Join(",", cases) + "]");
    }

    private async Task<EvalRunRequest> StartAsync()
    {
        var r = await _svc.StartAsync(EvalSet.Reference, 1, Ct);
        r.Started.Should().BeTrue(r.Message);
        _svc.Requests.TryRead(out var req).Should().BeTrue();
        return req!;
    }

    private async Task<int> CaseRowCount()
    {
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.EvalCaseResults.CountAsync(Ct);
    }

    private async Task<EvalRun> OnlyRun()
    {
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.EvalRuns.AsNoTracking().Include(r => r.Cases).SingleAsync(Ct);
    }

    private static string ReportJson() =>
        """{"mode":"full","model":"m1","utcTimestamp":"2026-11-25T13:51:04Z","seed":1,"books":[],"caseSetHash":"abc","cases":[{"id":"a","category":"rules","tag":"manual","passes":1,"runs":1,"passed":true,"outcomes":["pass"]}],"passedByCategory":{},"totalByCategory":{},"infraErrors":0}""";

    private async Task EachOnItsOwnAsync(params Func<EvalRunWorkerTests, Task>[] parts)
    {
        foreach (var part in parts)
        {
            var fresh = new EvalRunWorkerTests(pg);
            await fresh.InitializeAsync();
            await part(fresh);
            await fresh.DisposeAsync();
        }
    }

    [Fact]
    public Task A_completed_run_stores_every_case_as_it_finishes_and_its_scores() => EachOnItsOwnAsync(
        t => t.Completed_run_stores_passed_total_and_one_case_row_per_question(),
        t => t.Worker_runs_the_cases_carried_by_the_request_without_reading_the_file_again(),
        t => t.Infra_errors_are_counted_from_the_run_outcomes(),
        t => t.Each_case_is_persisted_as_it_finishes(),
        t => t.Progress_snapshot_counts_done_and_passed_and_clears_after_completion(),
        t => t.Worker_stores_case_trace_id(),
        t => t.Tag_carries_expected_facts_and_root_span_id_reaches_the_scores(),
        t => t.Langfuse_down_logs_once_and_run_completes(),
        t => t.A_Cosmere_run_asks_the_Cosmere_chat_and_tells_Langfuse_nothing_of_the_books());

    private async Task A_Cosmere_run_asks_the_Cosmere_chat_and_tells_Langfuse_nothing_of_the_books()
    {
        Directory.CreateDirectory(Path.Combine(_dir, "cosmere"));
        File.WriteAllText(Path.Combine(_dir, "cosmere", "questions.json"),
            """[{"id":"made.up-name","category":"rules","prompt":"made up question","answerFacts":[{"variants":["made up fact"]}]}]""");
        var api = new LangfuseEvalSinkTests.RecordingApi();
        _worker = new EvalRunWorker(
            _svc, _repo, new EvalReportImporter(_repo, Options.Create(new EvalOptions { CasesDir = _dir, ReportsDir = _dir }), NullLogger<EvalReportImporter>.Instance),
            _provider.GetRequiredService<IServiceScopeFactory>(), new LangfuseEvalSink(api, NullLogger<LangfuseEvalSink>.Instance), _clock, NullLogger<EvalRunWorker>.Instance);
        _client.OnTurn = (_, _, _) => Task.FromResult(Pass() with { TraceId = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa" });
        var started = await _svc.StartAsync(EvalSet.Cosmere, 1, Ct);
        started.Started.Should().BeTrue(started.Message);
        _svc.Requests.TryRead(out var req).Should().BeTrue();

        await _worker.ExecuteRunAsync(req!, Ct);

        var tag = _client.Tags.Single()!;
        tag.Game.Should().Be(GameSystem.Cosmere);
        tag.Expected.Should().BeNull();
        // A question's id can hold a name from the books.
        tag.CaseId.Should().NotContain("made");
        api.Calls.Should().NotBeEmpty().And.OnlyContain(c => c.StartsWith("score:"));
        (await OnlyRun()).Cases.Single().CaseId.Should().Be("made.up-name");
    }

    [Fact]
    public Task A_run_that_is_cancelled_stopped_or_fails_is_marked_so_and_frees_the_next() => EachOnItsOwnAsync(
        t => t.Cancel_after_two_of_five_stores_Cancelled_with_two_case_rows(),
        t => t.Host_shutdown_stores_Interrupted(),
        t => t.Infra_exception_on_preflight_stores_Failed_with_the_message(),
        t => t.Startup_marks_leftover_Running_rows_Interrupted(),
        t => t.Startup_imports_reports_only_when_there_are_no_runs(),
        t => t.Gate_is_released_after_failure_so_the_next_start_is_accepted());

    private async Task Langfuse_down_logs_once_and_run_completes()
    {
        WriteCases(3);
        var api = new LangfuseEvalSinkTests.RecordingApi { Throw = true };
        var log = new LangfuseEvalSinkTests.CountingLogger();
        _worker = new EvalRunWorker(
            _svc, _repo, new EvalReportImporter(_repo, Options.Create(new EvalOptions { CasesDir = _dir, ReportsDir = _dir }), NullLogger<EvalReportImporter>.Instance),
            _provider.GetRequiredService<IServiceScopeFactory>(), new LangfuseEvalSink(api, log), _clock, NullLogger<EvalRunWorker>.Instance);
        _client.OnTurn = (_, _, _) => Task.FromResult(Pass() with { TraceId = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa" });
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        (await OnlyRun()).Status.Should().Be(EvalRunStatus.Completed);
        log.Warnings.Should().Be(1);
        api.Calls.Should().HaveCount(1);
    }

    private async Task Worker_stores_case_trace_id()
    {
        WriteCases(2);
        _client.OnTurn = (prompt, _, _) => Task.FromResult(Pass() with { TraceId = prompt == "p0" ? "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa" : null });
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        var run = await OnlyRun();
        run.Cases.Single(c => c.CaseId == "c0").TraceId.Should().Be("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
        run.Cases.Single(c => c.CaseId == "c1").TraceId.Should().BeNull();
        _client.Tags.Should().OnlyContain(t => t!.Session == $"eval-{req.RunId}" && t.Set == "reference");
    }

    private async Task Tag_carries_expected_facts_and_root_span_id_reaches_the_scores()
    {
        WriteCases(1);
        var api = new LangfuseEvalSinkTests.RecordingApi();
        _worker = new EvalRunWorker(
            _svc, _repo, new EvalReportImporter(_repo, Options.Create(new EvalOptions { CasesDir = _dir, ReportsDir = _dir }), NullLogger<EvalReportImporter>.Instance),
            _provider.GetRequiredService<IServiceScopeFactory>(), new LangfuseEvalSink(api, NullLogger<LangfuseEvalSink>.Instance), _clock, NullLogger<EvalRunWorker>.Instance);
        _client.OnTurn = (_, _, _) => Task.FromResult(Pass() with { TraceId = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", RootSpanId = "bbbbbbbbbbbbbbbb" });
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        _client.Tags.Single()!.Expected.Should().Be("x");
        api.Calls.Should().Contain("score:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa:passed:1@bbbbbbbbbbbbbbbb");
    }

    private async Task Completed_run_stores_passed_total_and_one_case_row_per_question()
    {
        WriteCases(3);
        _client.OnTurn = (prompt, _, _) => Task.FromResult(prompt == "p1" ? Fail() : Pass());
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        var run = await OnlyRun();
        run.Status.Should().Be(EvalRunStatus.Completed);
        run.Passed.Should().Be(2);
        run.Total.Should().Be(3);
        run.InfraErrors.Should().Be(0);
        run.CaseSetHash.Should().NotBeNullOrEmpty();
        run.FinishedAt.Should().Be(_clock.GetUtcNow());
        run.Cases.Should().HaveCount(3);
        var failed = run.Cases.Single(c => !c.Passed);
        failed.CaseId.Should().Be("c1");
        failed.Outcomes.Should().Equal("wrong-answer");
        failed.Detail.Should().NotBeNullOrEmpty();
        _svc.IsRunning.Should().BeFalse();
    }

    private async Task Worker_runs_the_cases_carried_by_the_request_without_reading_the_file_again()
    {
        WriteCases(2);
        var req = await StartAsync();
        File.Delete(Path.Combine(_dir, "reference.json"));

        await _worker.ExecuteRunAsync(req, Ct);

        var run = await OnlyRun();
        run.Status.Should().Be(EvalRunStatus.Completed);
        run.Total.Should().Be(2);
    }

    private async Task Infra_errors_are_counted_from_the_run_outcomes()
    {
        WriteCases(3);
        _client.OnTurn = (prompt, n, _) => n == 1 || prompt != "p2" ? Task.FromResult(Pass()) : throw new InvalidOperationException("flaky");
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        var run = await OnlyRun();
        run.Status.Should().Be(EvalRunStatus.Completed);
        run.InfraErrors.Should().Be(1);
    }

    private async Task Each_case_is_persisted_as_it_finishes()
    {
        WriteCases(3);
        var seen = new List<int>();
        _client.OnTurn = async (_, n, _) =>
        {
            seen.Add(await CaseRowCount());
            return Pass();
        };
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        // Turn 1 is case 0 (the pre-flight), turn 2 is case 1, turn 3 is case 2.
        seen.Should().Equal(0, 1, 2);
        (await CaseRowCount()).Should().Be(3);
    }

    private async Task Cancel_after_two_of_five_stores_Cancelled_with_two_case_rows()
    {
        WriteCases(5);
        _client.OnTurn = async (_, n, ct) =>
        {
            if (n == 3)
            {
                await _svc.CancelAsync(1);
                ct.ThrowIfCancellationRequested();
            }
            return Pass();
        };
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        var run = await OnlyRun();
        run.Status.Should().Be(EvalRunStatus.Cancelled);
        run.Cases.Should().HaveCount(2);
        run.Passed.Should().Be(2);
        run.Total.Should().Be(2);
        _svc.IsRunning.Should().BeFalse();
        _svc.Last!.Value.Status.Should().Be(EvalRunStatus.Cancelled);
    }

    private async Task Host_shutdown_stores_Interrupted()
    {
        WriteCases(3);
        using var stopping = new CancellationTokenSource();
        _client.OnTurn = (_, n, ct) =>
        {
            if (n == 2)
            {
                stopping.Cancel();
                ct.ThrowIfCancellationRequested();
            }
            return Task.FromResult(Pass());
        };
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, stopping.Token);

        var run = await OnlyRun();
        run.Status.Should().Be(EvalRunStatus.Interrupted);
        run.Cases.Should().HaveCount(1);
        _svc.IsRunning.Should().BeFalse();
    }

    private async Task Infra_exception_on_preflight_stores_Failed_with_the_message()
    {
        WriteCases(2);
        _client.OnTurn = (_, _, _) => throw new InvalidOperationException("ollama is down");
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        var run = await OnlyRun();
        run.Status.Should().Be(EvalRunStatus.Failed);
        run.Error.Should().Contain("Pre-flight failed: ollama is down");
        run.Cases.Should().BeEmpty();
    }

    private async Task Startup_marks_leftover_Running_rows_Interrupted()
    {
        var id = await _repo.CreateRunAsync(EvalSet.Core, EvalRunSource.App, "m", 1, _clock.GetUtcNow(), Ct);

        await _worker.StartupAsync(Ct);

        var run = await OnlyRun();
        run.Id.Should().Be(id);
        run.Status.Should().Be(EvalRunStatus.Interrupted);
        run.FinishedAt.Should().Be(_clock.GetUtcNow());
    }

    private async Task Startup_imports_reports_only_when_there_are_no_runs()
    {
        Directory.CreateDirectory(Path.Combine(_dir, "reference"));
        File.WriteAllText(Path.Combine(_dir, "reference", "r1-full.json"), ReportJson());

        await _worker.StartupAsync(Ct);
        await using (var db = new TestDb(pg).CreateDbContext())
            (await db.EvalRuns.CountAsync(Ct)).Should().Be(1);

        await pg.ResetAsync();
        var id = await _repo.CreateRunAsync(EvalSet.Core, EvalRunSource.App, "m", 1, _clock.GetUtcNow(), Ct);
        await _repo.FinishRunAsync(id, EvalRunStatus.Completed, 0, 0, 0, null, null, _clock.GetUtcNow(), Ct);

        await _worker.StartupAsync(Ct);

        await using var db2 = new TestDb(pg).CreateDbContext();
        (await db2.EvalRuns.CountAsync(Ct)).Should().Be(1);
    }

    private async Task Progress_snapshot_counts_done_and_passed_and_clears_after_completion()
    {
        WriteCases(3);
        var snapshots = new List<EvalProgressSnapshot?>();
        _client.OnTurn = (prompt, _, _) =>
        {
            snapshots.Add(_svc.Current);
            return Task.FromResult(prompt == "p0" ? Pass() : Fail());
        };
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        snapshots[1]!.Done.Should().Be(1);
        snapshots[1]!.Passed.Should().Be(1);
        snapshots[2]!.Done.Should().Be(2);
        snapshots[2]!.Passed.Should().Be(1);
        _svc.Current.Should().BeNull();
        _svc.Last!.Value.Status.Should().Be(EvalRunStatus.Completed);
        _svc.Last.Value.Passed.Should().Be(1);
        _svc.Last.Value.Total.Should().Be(3);
    }

    private async Task Gate_is_released_after_failure_so_the_next_start_is_accepted()
    {
        WriteCases(2);
        _client.OnTurn = (_, _, _) => throw new InvalidOperationException("down");
        var req = await StartAsync();

        await _worker.ExecuteRunAsync(req, Ct);

        _svc.IsRunning.Should().BeFalse();
        var next = await _svc.StartAsync(EvalSet.Reference, 1, Ct);
        next.Started.Should().BeTrue();
    }
}