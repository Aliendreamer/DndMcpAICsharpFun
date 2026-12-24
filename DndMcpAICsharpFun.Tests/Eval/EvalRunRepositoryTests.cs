using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Eval;

[Collection("postgres")]
public sealed class EvalRunRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly DateTimeOffset T0 = DateTimeOffset.Parse("2026-01-01T00:00:00Z");
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private EvalRunRepository _repo = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new EvalRunRepository(new TestDb(pg));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> Completed(EvalSet set, DateTimeOffset at, int passed = 8, int total = 10)
    {
        var id = await _repo.CreateRunAsync(set, EvalRunSource.App, "m", null, at, Ct);
        await _repo.FinishRunAsync(id, EvalRunStatus.Completed, passed, total, 0, "h", null, at.AddMinutes(1), Ct);
        return id;
    }

    [Fact]
    public async Task Runs_and_their_cases_are_saved_paged_charted_and_deleted_together()
    {
        foreach (var part in new Func<Task>[]
        {
            Create_add_finish_round_trips_run_and_case_rows,
            MarkRunningInterrupted_flips_only_running_rows_and_returns_count,
            GetPage_is_newest_first_and_pages_in_sql,
            GetSeries_is_oldest_first_completed_only,
            GetSeries_carries_source_and_infra_errors,
            GetFailedCases_returns_only_failed_with_outcome_labels,
            Duplicate_report_file_name_is_rejected_and_ReportImported_reports_it,
            Deleting_a_run_cascades_its_case_rows,
        })
        {
            await InitializeAsync();
            await part();
        }
    }

    private async Task Create_add_finish_round_trips_run_and_case_rows()
    {
        var id = await _repo.CreateRunAsync(EvalSet.Reference, EvalRunSource.App, "qwen", null, T0, Ct);
        await _repo.AddCaseResultAsync(id, new EvalCaseResult
        {
            CaseId = "c1",
            Category = "spell",
            Tag = "t",
            Passed = false,
            Outcomes = ["Fail", "Pass"],
            Detail = "[]",
        }, Ct);
        await _repo.FinishRunAsync(id, EvalRunStatus.Completed, 0, 1, 0, "hash", new string('e', 900), T0.AddMinutes(2), Ct);

        await using var db = pg.NewContext();
        var run = await db.EvalRuns.Include(r => r.Cases).SingleAsync(Ct);
        run.Status.Should().Be(EvalRunStatus.Completed);
        run.Set.Should().Be(EvalSet.Reference);
        run.Model.Should().Be("qwen");
        run.Total.Should().Be(1);
        run.CaseSetHash.Should().Be("hash");
        run.Error!.Length.Should().Be(500);
        run.FinishedAt.Should().Be(T0.AddMinutes(2));
        run.Cases.Should().ContainSingle();
        run.Cases[0].Outcomes.Should().Equal("Fail", "Pass");
        run.Cases[0].Detail.Should().Be("[]");
    }

    private async Task MarkRunningInterrupted_flips_only_running_rows_and_returns_count()
    {
        var running = await _repo.CreateRunAsync(EvalSet.Core, EvalRunSource.App, "m", null, T0, Ct);
        var done = await Completed(EvalSet.Core, T0.AddHours(1));

        var n = await _repo.MarkRunningInterruptedAsync(T0.AddHours(2), Ct);

        n.Should().Be(1);
        await using var db = pg.NewContext();
        var r = await db.EvalRuns.SingleAsync(x => x.Id == running, Ct);
        r.Status.Should().Be(EvalRunStatus.Interrupted);
        r.FinishedAt.Should().Be(T0.AddHours(2));
        (await db.EvalRuns.SingleAsync(x => x.Id == done, Ct)).Status.Should().Be(EvalRunStatus.Completed);
    }

    private async Task GetPage_is_newest_first_and_pages_in_sql()
    {
        for (var i = 0; i < 25; i++)
            await Completed(EvalSet.Reference, T0.AddHours(i));

        var p0 = await _repo.GetPageAsync(0, 20, Ct);
        var p1 = await _repo.GetPageAsync(1, 20, Ct);

        p0.Total.Should().Be(25);
        p0.Items.Should().HaveCount(20);
        p1.Items.Should().HaveCount(5);
        p0.Items.Select(i => i.StartedAt).Should().BeInDescendingOrder();
        p0.Items[0].StartedAt.Should().Be(T0.AddHours(24));
    }

    private async Task GetSeries_is_oldest_first_completed_only()
    {
        await Completed(EvalSet.Reference, T0.AddHours(2), 5, 10);
        await Completed(EvalSet.Crosscheck, T0, 10, 10);
        var failed = await _repo.CreateRunAsync(EvalSet.Reference, EvalRunSource.App, "m", null, T0.AddHours(1), Ct);
        await _repo.FinishRunAsync(failed, EvalRunStatus.Failed, 0, 0, 0, null, "boom", T0.AddHours(1), Ct);

        var s = await _repo.GetSeriesAsync(Ct);

        s.Should().HaveCount(2);
        s[0].Set.Should().Be(EvalSet.Crosscheck);
        s[0].Percent.Should().Be(100);
        s[1].Percent.Should().Be(50);
    }

    private async Task GetSeries_carries_source_and_infra_errors()
    {
        var id = await _repo.CreateRunAsync(EvalSet.Core, EvalRunSource.App, "m", null, T0, Ct);
        await _repo.FinishRunAsync(id, EvalRunStatus.Completed, 8, 10, 3, "h", null, T0.AddMinutes(1), Ct);

        var s = await _repo.GetSeriesAsync(Ct);

        s.Should().ContainSingle().Which.Should().Match<EvalSeriesPoint>(p => p.Source == EvalRunSource.App && p.InfraErrors == 3);
    }

    private async Task GetFailedCases_returns_only_failed_with_outcome_labels()
    {
        var id = await _repo.CreateRunAsync(EvalSet.Core, EvalRunSource.App, "m", null, T0, Ct);
        await _repo.AddCaseResultAsync(id, new EvalCaseResult { CaseId = "ok", Category = "a", Tag = "t", Passed = true, Outcomes = ["Pass"] }, Ct);
        await _repo.AddCaseResultAsync(id, new EvalCaseResult { CaseId = "bad", Category = "b", Tag = "t", Passed = false, Outcomes = ["Fail"] }, Ct);

        var failed = await _repo.GetFailedCasesAsync(id, Ct);

        failed.Should().ContainSingle();
        failed[0].CaseId.Should().Be("bad");
        failed[0].Outcomes.Should().Equal("Fail");
    }

    private async Task Duplicate_report_file_name_is_rejected_and_ReportImported_reports_it()
    {
        static EvalRun Imp() => new()
        {
            Set = EvalSet.Reference,
            Source = EvalRunSource.Imported,
            Status = EvalRunStatus.Completed,
            Model = "m",
            StartedAt = T0,
            ReportFileName = "reference/r1.json",
        };

        (await _repo.ReportImportedAsync("reference/r1.json", Ct)).Should().BeFalse();
        await _repo.AddImportedRunAsync(Imp(), Ct);
        (await _repo.ReportImportedAsync("reference/r1.json", Ct)).Should().BeTrue();
        (await _repo.AnyAsync(Ct)).Should().BeTrue();

        var act = () => _repo.AddImportedRunAsync(Imp(), Ct);
        await act.Should().ThrowAsync<DbUpdateException>();
    }

    private async Task Deleting_a_run_cascades_its_case_rows()
    {
        var id = await _repo.CreateRunAsync(EvalSet.Core, EvalRunSource.App, "m", null, T0, Ct);
        await _repo.AddCaseResultAsync(id, new EvalCaseResult { CaseId = "c", Category = "a", Tag = "t", Passed = true }, Ct);

        await using var db = pg.NewContext();
        await db.EvalRuns.Where(r => r.Id == id).ExecuteDeleteAsync(Ct);

        (await db.EvalCaseResults.CountAsync(Ct)).Should().Be(0);
    }
}