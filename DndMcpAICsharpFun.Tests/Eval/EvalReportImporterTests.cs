using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Eval;

[Collection("postgres")]
public sealed class EvalReportImporterTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private string _dir = null!;
    private EvalReportImporter _importer = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _dir = Path.Combine(Path.GetTempPath(), "eval-import-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _importer = Build(_dir);
    }

    public ValueTask DisposeAsync()
    {
        if (Directory.Exists(_dir))
            Directory.Delete(_dir, true);
        return ValueTask.CompletedTask;
    }

    private EvalReportImporter Build(string reportsDir) => new(
        new EvalRunRepository(new TestDb(pg)),
        Options.Create(new EvalOptions { ReportsDir = reportsDir }),
        NullLogger<EvalReportImporter>.Instance);

    private static string CaseJson(string id, bool passed) =>
        $$"""{"id":"{{id}}","category":"rules","tag":"manual","passes":{{(passed ? 3 : 0)}},"runs":3,"passed":{{(passed ? "true" : "false")}},"outcomes":["{{(passed ? "pass" : "wrong-answer")}}","pass","pass"]}""";

    private static string ReportJson(string model, string stamp, params string[] cases) =>
        $$"""{"mode":"full","model":"{{model}}","utcTimestamp":"{{stamp}}","seed":42,"books":["phb14"],"caseSetHash":"abc","cases":[{{string.Join(",", cases)}}],"passedByCategory":{},"totalByCategory":{},"infraErrors":1}""";

    private void Write(string relative, string content)
    {
        var path = Path.Combine(_dir, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    private async Task EachOnItsOwnAsync(params Func<EvalReportImporterTests, Task>[] parts)
    {
        foreach (var part in parts)
        {
            var fresh = new EvalReportImporterTests(pg);
            await fresh.InitializeAsync();
            await part(fresh);
            await fresh.DisposeAsync();
        }
    }

    [Fact]
    public Task Old_reports_are_imported_once_and_an_unreadable_one_does_not_stop_the_rest() => EachOnItsOwnAsync(
        t => t.Imports_reference_crosscheck_and_core_reports_with_the_right_set(),
        t => t.Second_import_imports_nothing_and_reports_every_file_skipped(),
        t => t.Concurrent_imports_import_each_report_once_and_report_none_unreadable(),
        t => t.A_corrupt_file_is_counted_unreadable_and_does_not_stop_the_rest(),
        t => t.Aieval_subfolder_and_non_json_files_are_ignored(),
        t => t.Imported_run_totals_count_passed_cases_not_runs(),
        t => t.A_full_report_with_a_case_missing_outcomes_is_unreadable_and_the_valid_file_still_imports(),
        t => t.Missing_reports_dir_returns_zeros());

    private async Task Imports_reference_crosscheck_and_core_reports_with_the_right_set()
    {
        Write("reference/r1-full.json", ReportJson("m1", "2026-11-25T13:51:04Z", CaseJson("a", true)));
        Write("crosscheck/c1-full.json", ReportJson("m2", "2026-11-26T13:51:04Z", CaseJson("b", true)));
        Write("core1-full.json", ReportJson("m3", "2026-11-03T13:51:04Z", CaseJson("c", true)));

        var result = await _importer.ImportAsync(Ct);

        result.Should().Be(new EvalImportResult(3, 0, 0));
        await using var db = pg.NewContext();
        var runs = await db.EvalRuns.Include(r => r.Cases).ToListAsync(Ct);
        runs.Should().HaveCount(3);
        var reference = runs.Single(r => r.Set == EvalSet.Reference);
        reference.ReportFileName.Should().Be("reference/r1-full.json");
        reference.Source.Should().Be(EvalRunSource.Imported);
        reference.Status.Should().Be(EvalRunStatus.Completed);
        reference.Model.Should().Be("m1");
        reference.StartedAt.Should().Be(DateTimeOffset.Parse("2026-11-25T13:51:04Z"));
        reference.FinishedAt.Should().Be(reference.StartedAt);
        reference.InfraErrors.Should().Be(1);
        reference.CaseSetHash.Should().Be("abc");
        reference.Cases.Should().ContainSingle().Which.Outcomes.Should().Equal("pass", "pass", "pass");
        runs.Single(r => r.Set == EvalSet.Crosscheck).ReportFileName.Should().Be("crosscheck/c1-full.json");
        runs.Single(r => r.Set == EvalSet.Core).ReportFileName.Should().Be("core1-full.json");
    }

    private async Task Second_import_imports_nothing_and_reports_every_file_skipped()
    {
        Write("reference/r1-full.json", ReportJson("m1", "2026-11-25T13:51:04Z", CaseJson("a", true)));
        Write("core1-full.json", ReportJson("m3", "2026-11-03T13:51:04Z", CaseJson("c", true)));
        await _importer.ImportAsync(Ct);

        var second = await _importer.ImportAsync(Ct);

        second.Should().Be(new EvalImportResult(0, 2, 0));
        await using var db = pg.NewContext();
        (await db.EvalRuns.CountAsync(Ct)).Should().Be(2);
    }

    private async Task Concurrent_imports_import_each_report_once_and_report_none_unreadable()
    {
        for (var i = 0; i < 6; i++)
            Write($"reference/r{i}-full.json", ReportJson("m1", $"2026-11-{10 + i}T13:51:04Z", CaseJson("a", true)));

        var results = await Task.WhenAll(_importer.ImportAsync(Ct), _importer.ImportAsync(Ct));

        results.Sum(r => r.Imported).Should().Be(6);
        results.Sum(r => r.Unreadable).Should().Be(0);
        await using var db = pg.NewContext();
        (await db.EvalRuns.CountAsync(Ct)).Should().Be(6);
    }

    private async Task A_corrupt_file_is_counted_unreadable_and_does_not_stop_the_rest()
    {
        Write("reference/a-bad-full.json", "{ not json");
        Write("reference/b-notfull.json", ReportJson("m1", "2026-11-25T13:51:04Z", CaseJson("a", true)).Replace("\"full\"", "\"quick\""));
        Write("reference/c-good-full.json", ReportJson("m1", "2026-11-25T13:51:04Z", CaseJson("a", true)));

        var result = await _importer.ImportAsync(Ct);

        result.Should().Be(new EvalImportResult(1, 0, 2));
    }

    private async Task Aieval_subfolder_and_non_json_files_are_ignored()
    {
        Write("aieval/x-full.json", ReportJson("m1", "2026-11-25T13:51:04Z", CaseJson("a", true)));
        Write(".claude/y-full.json", ReportJson("m1", "2026-11-25T13:51:04Z", CaseJson("a", true)));
        Write("reference/notes.txt", "hello");
        Write("notes.md", "hello");

        var result = await _importer.ImportAsync(Ct);

        result.Should().Be(new EvalImportResult(0, 0, 0));
    }

    private async Task Imported_run_totals_count_passed_cases_not_runs()
    {
        Write("reference/r1-full.json", ReportJson("m1", "2026-11-25T13:51:04Z",
            CaseJson("a", true), CaseJson("b", true), CaseJson("c", false)));

        await _importer.ImportAsync(Ct);

        await using var db = pg.NewContext();
        var run = await db.EvalRuns.SingleAsync(Ct);
        run.Passed.Should().Be(2);
        run.Total.Should().Be(3);
    }

    private async Task A_full_report_with_a_case_missing_outcomes_is_unreadable_and_the_valid_file_still_imports()
    {
        Write("reference/a-bad-full.json", ReportJson("m1", "2026-11-25T13:51:04Z",
            """{"id":"x","category":"rules","tag":"manual","passes":0,"runs":3,"passed":false}"""));
        Write("reference/b-nomodel-full.json", ReportJson("m1", "2026-11-25T13:51:04Z", CaseJson("a", true))
            .Replace("\"model\":\"m1\",", ""));
        Write("reference/c-notime-full.json", ReportJson("m1", "2026-11-25T13:51:04Z", CaseJson("a", true))
            .Replace("\"utcTimestamp\":\"2026-11-25T13:51:04Z\",", ""));
        Write("reference/d-good-full.json", ReportJson("m1", "2026-11-25T13:51:04Z", CaseJson("a", true)));

        var result = await _importer.ImportAsync(Ct);

        result.Should().Be(new EvalImportResult(1, 0, 3));
    }

    private async Task Missing_reports_dir_returns_zeros()
    {
        var importer = Build(Path.Combine(_dir, "does-not-exist"));

        var result = await importer.ImportAsync(Ct);

        result.Should().Be(new EvalImportResult(0, 0, 0));
    }
}