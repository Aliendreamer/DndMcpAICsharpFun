using System.Net;
using System.Net.Http.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Infrastructure.Chat;
using DndMcpAICsharpFun.Tests.Admin;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Eval;

[Collection("postgres")]
public sealed class EvalRunServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private string _dir = null!;
    private readonly FakeUserStatus _status = new();
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 14, 10, 0, 0, TimeSpan.Zero));
    private EvalRunService _svc = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _dir = Path.Combine(Path.GetTempPath(), "eval-svc-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _svc = Build();
    }

    public ValueTask DisposeAsync()
    {
        if (Directory.Exists(_dir))
            Directory.Delete(_dir, true);
        return ValueTask.CompletedTask;
    }

    private EvalRunService Build()
    {
        var repo = new EvalRunRepository(new TestDb(pg));
        var options = Options.Create(new EvalOptions { CasesDir = _dir, ReportsDir = _dir });
        return new EvalRunService(
            repo, new EvalReportImporter(repo, options, NullLogger<EvalReportImporter>.Instance), _status, options,
            Options.Create(new DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntityExtractionOptions { CanonicalDirectory = _dir }),
            Options.Create(new ChatModelOptions { Model = "test-model" }), _clock, NullLogger<EvalRunService>.Instance);
    }

    private void WriteCases(string file, int count)
    {
        var cases = Enumerable.Range(0, count).Select(i =>
            $$"""{"id":"c{{i}}","category":"rules","prompt":"p{{i}}","expectedTools":["get_entity"],"answerFacts":[{"variants":["x"]}]}""");
        File.WriteAllText(Path.Combine(_dir, file), "[" + string.Join(",", cases) + "]");
    }

    private async Task<List<EvalRun>> Rows()
    {
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.EvalRuns.AsNoTracking().ToListAsync(Ct);
    }

    private async Task EachOnItsOwnAsync(params Func<EvalRunServiceTests, Task>[] parts)
    {
        foreach (var part in parts)
        {
            var fresh = new EvalRunServiceTests(pg);
            await fresh.InitializeAsync();
            await part(fresh);
            await fresh.DisposeAsync();
        }
    }

    [Fact]
    public Task A_start_that_is_refused_or_fails_leaves_no_running_row() => EachOnItsOwnAsync(
        t => t.Inactive_acting_user_is_refused_and_creates_no_row(),
        t => t.Missing_cases_file_is_refused_naming_the_path(),
        t => t.Malformed_cases_file_is_refused_with_a_readable_message_and_creates_no_row(),
        t => t.Second_start_is_refused_while_a_run_is_active_and_creates_no_second_row(),
        t => t.Failure_after_the_row_is_created_marks_that_row_Failed_and_releases_the_gate());

    [Fact]
    public Task A_run_is_started_followed_and_cancelled_by_an_active_user() => EachOnItsOwnAsync(
        t => t.Start_creates_a_Running_row_queues_a_request_and_exposes_progress(),
        t => t.Cancel_cancels_the_request_token(),
        t => t.Cancel_by_an_inactive_user_does_nothing(),
        t => t.Cancel_with_nothing_running_reports_nothing_running(),
        t => { t.Preview_estimates_cases_times_18_seconds(); return Task.CompletedTask; },
        t => t.Changed_fires_on_start_progress_and_completion_and_a_throwing_subscriber_is_ignored());

    private sealed class EvalUser : IEvalUserResolver
    {
        public Task<long?> ResolveTestUserAsync(CancellationToken ct) => Task.FromResult<long?>(1);
    }

    [Fact]
    public async Task The_admin_key_starts_one_run_at_a_time_and_nobody_starts_one_without_it()
    {
        WriteCases("reference.json", 3);
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(_svc);
        builder.Services.AddSingleton<IEvalUserResolver, EvalUser>();
        builder.Services.AddSingleton(NSubstitute.Substitute.For<IEvalTurnRunner>()); // of the addresses beside this one
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.Configure<AdminOptions>(o => o.ApiKey = "key");
        await using var app = builder.Build();
        app.UseMiddleware<AdminApiKeyMiddleware>();
        app.MapGroup("/admin").MapEvalAdmin();
        await app.StartAsync(Ct);
        using var client = app.GetTestClient();
        Task<HttpResponseMessage> Start(string set) => client.PostAsJsonAsync("/admin/eval/runs", new { set }, Ct);

        (await Start("reference")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        client.DefaultRequestHeaders.Add("X-Admin-Api-Key", "key");
        (await Start("nothing")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await Start("0")).StatusCode.Should().Be(HttpStatusCode.BadRequest, "a set has a name");
        (await Rows()).Should().BeEmpty();

        var started = await Start("reference");
        var second = await Start("reference");

        started.StatusCode.Should().Be(HttpStatusCode.Accepted);
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var row = (await Rows()).Should().ContainSingle().Subject;
        (await started.Content.ReadFromJsonAsync<EvalRunStarted>(Ct)).Should().Be(new EvalRunStarted(row.Id, 3));
        row.StartedByUserId.Should().Be(1, "the key acts as the seeded eval user");
    }

    private async Task Inactive_acting_user_is_refused_and_creates_no_row()
    {
        WriteCases("reference.json", 2);
        _status.Inactive.Add(5);

        var r = await _svc.StartAsync(EvalSet.Reference, 5, Ct);

        r.Started.Should().BeFalse();
        r.Message.Should().Be("Your account is no longer active; nothing was started.");
        (await Rows()).Should().BeEmpty();
        _svc.IsRunning.Should().BeFalse();
    }

    private async Task Missing_cases_file_is_refused_naming_the_path()
    {
        var r = await _svc.StartAsync(EvalSet.Reference, 1, Ct);

        r.Started.Should().BeFalse();
        r.Message.Should().Be($"cases file not found: {Path.Combine(_dir, "reference.json")}");
        (await Rows()).Should().BeEmpty();
    }

    private async Task Start_creates_a_Running_row_queues_a_request_and_exposes_progress()
    {
        WriteCases("reference.json", 3);

        var r = await _svc.StartAsync(EvalSet.Reference, 1, Ct);

        r.Started.Should().BeTrue();
        var row = (await Rows()).Should().ContainSingle().Subject;
        row.Id.Should().Be(r.RunId);
        row.Status.Should().Be(EvalRunStatus.Running);
        row.Model.Should().Be("test-model");
        row.Source.Should().Be(EvalRunSource.App);
        row.StartedByUserId.Should().Be(1);
        _svc.IsRunning.Should().BeTrue();
        _svc.Current.Should().NotBeNull();
        _svc.Current!.Done.Should().Be(0);
        _svc.Current.Total.Should().Be(3);
        _svc.Requests.TryRead(out var req).Should().BeTrue();
        req!.RunId.Should().Be(r.RunId);
        req.Set.Should().Be(EvalSet.Reference);
    }

    private async Task Second_start_is_refused_while_a_run_is_active_and_creates_no_second_row()
    {
        WriteCases("reference.json", 1);
        WriteCases("crosscheck.json", 1);
        await _svc.StartAsync(EvalSet.Reference, 1, Ct);

        var second = await _svc.StartAsync(EvalSet.Crosscheck, 1, Ct);

        second.Started.Should().BeFalse();
        second.Message.Should().Be("A run is already in progress.");
        (await Rows()).Should().HaveCount(1);
    }

    private async Task Cancel_cancels_the_request_token()
    {
        WriteCases("reference.json", 1);
        await _svc.StartAsync(EvalSet.Reference, 1, Ct);
        _svc.Requests.TryRead(out var req);

        var cancelled = await _svc.CancelAsync(1);

        cancelled.Should().Be(EvalCancelResult.Cancelled);
        req!.Token.IsCancellationRequested.Should().BeTrue();
    }

    private async Task Cancel_by_an_inactive_user_does_nothing()
    {
        WriteCases("reference.json", 1);
        await _svc.StartAsync(EvalSet.Reference, 1, Ct);
        _svc.Requests.TryRead(out var req);
        _status.Inactive.Add(2);

        var cancelled = await _svc.CancelAsync(2);

        cancelled.Should().Be(EvalCancelResult.UserInactive);
        req!.Token.IsCancellationRequested.Should().BeFalse();
        (await _svc.CancelAsync(1)).Should().Be(EvalCancelResult.Cancelled);
    }

    private async Task Cancel_with_nothing_running_reports_nothing_running()
    {
        (await _svc.CancelAsync(1)).Should().Be(EvalCancelResult.NothingRunning);
    }

    private void Preview_estimates_cases_times_18_seconds()
    {
        WriteCases("reference.json", 4);

        var p = _svc.Preview(EvalSet.Reference);

        p.CaseCount.Should().Be(4);
        p.Estimate.Should().Be(TimeSpan.FromSeconds(72));
        p.Error.Should().BeNull();
        _svc.Preview(EvalSet.Crosscheck).Error.Should().Be($"cases file not found: {Path.Combine(_dir, "crosscheck.json")}");
    }

    private async Task Changed_fires_on_start_progress_and_completion_and_a_throwing_subscriber_is_ignored()
    {
        WriteCases("reference.json", 2);
        var fired = 0;
        _svc.Changed += () => throw new InvalidOperationException("boom");
        _svc.Changed += () => fired++;

        var r = await _svc.StartAsync(EvalSet.Reference, 1, Ct);
        _svc.ReportCase(1, 2, true);
        _svc.Current!.Done.Should().Be(1);
        _svc.Current.Passed.Should().Be(1);
        await _svc.CompleteAsync(r.RunId!.Value, EvalRunStatus.Completed, null);

        fired.Should().Be(3);
        _svc.IsRunning.Should().BeFalse();
        _svc.Current.Should().BeNull();
        _svc.Last.Should().NotBeNull();
        _svc.Last!.Value.Status.Should().Be(EvalRunStatus.Completed);
        _svc.Last.Value.Passed.Should().Be(1);
        _svc.Last.Value.FinishedAt.Should().Be(_clock.GetUtcNow());
        _svc.Requests.TryRead(out _);
        (await _svc.StartAsync(EvalSet.Reference, 1, Ct)).Started.Should().BeTrue();
    }

    private async Task Failure_after_the_row_is_created_marks_that_row_Failed_and_releases_the_gate()
    {
        WriteCases("reference.json", 1);
        var first = await _svc.StartAsync(EvalSet.Reference, 1, Ct);
        // Release the gate without draining the queue, so the next queue write fails after its row exists.
        await _svc.CompleteAsync(first.RunId!.Value, EvalRunStatus.Completed, null);

        var act = () => _svc.StartAsync(EvalSet.Reference, 1, Ct);

        await act.Should().ThrowAsync<InvalidOperationException>();
        var rows = await Rows();
        rows.Should().HaveCount(2);
        var orphan = rows.Single(r => r.Id != first.RunId);
        orphan.Status.Should().Be(EvalRunStatus.Failed);
        orphan.Error.Should().Contain("queue is full");
        orphan.FinishedAt.Should().Be(_clock.GetUtcNow());
        _svc.IsRunning.Should().BeFalse();
        _svc.Current.Should().BeNull();
    }

    private async Task Malformed_cases_file_is_refused_with_a_readable_message_and_creates_no_row()
    {
        File.WriteAllText(Path.Combine(_dir, "reference.json"), "[{\"id\":\"a\"");

        var r = await _svc.StartAsync(EvalSet.Reference, 1, Ct);

        r.Started.Should().BeFalse();
        r.Message.Should().StartWith("cases file is not valid:");
        (await Rows()).Should().BeEmpty();
        _svc.IsRunning.Should().BeFalse();
        _svc.Preview(EvalSet.Reference).Error.Should().StartWith("cases file is not valid:");
    }
}