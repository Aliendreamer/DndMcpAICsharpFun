using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Tools.ModelEval.Full;
using DndMcpAICsharpFun.Tools.ModelEval.Trend;

using Microsoft.Extensions.AI.Evaluation.Reporting.Storage;

namespace DndMcpAICsharpFun.Tests.ModelEval;

public sealed class TrendRecorderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "trend-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    private TrendSet Set(string name) => TrendSets.For(name, _root);

    private static CaseReport Case(string id) => new(id, "cat", "tag", 1, 1, true, ["pass"], null);

    private static string Write(TrendSet set, DateTime ts) =>
        EvalReportStore.Write(EvalReportTests.Report("qwen3:8b", ts, Case("c1"), Case("c2")), set.ReportsDir);

    private static async Task<List<string>> Executions(TrendSet set)
    {
        var names = new List<string>();
        await foreach (var n in new DiskBasedResultStore(set.StoreDir).GetLatestExecutionNamesAsync(1000, TestContext.Current.CancellationToken))
            names.Add(n);
        return names;
    }

    private static async Task EachOnItsOwnAsync(params Func<TrendRecorderTests, Task>[] parts)
    {
        foreach (var part in parts)
        {
            using var fresh = new TrendRecorderTests();
            await part(fresh);
        }
    }

    [Fact]
    public Task A_report_is_recorded_once_and_a_rebuild_follows_the_report_files() => EachOnItsOwnAsync(
        t => t.Record_WritesOneExecution(),
        t => t.Record_SameReportTwice_NoDuplicate(),
        t => t.Rebuild_LoadsAllInDateOrder_AndIsRepeatable(),
        t => t.Rebuild_SkipsCorruptReport(),
        t => t.Rebuild_RemovesExecutionWhoseReportWasDeleted(),
        t => t.Rebuild_DuplicateCaseIdInCaseFile_StillRebuilds(),
        t => t.Record_CrossSetIsolation());

    private async Task Record_WritesOneExecution()
    {
        var set = Set("reference");
        var path = Write(set, new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc));

        await TrendRecorder.RecordAsync(path, set, TestContext.Current.CancellationToken);

        (await Executions(set)).Should().Equal(Path.GetFileNameWithoutExtension(path));
    }

    private async Task Record_SameReportTwice_NoDuplicate()
    {
        var set = Set("reference");
        var path = Write(set, new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc));

        await TrendRecorder.RecordAsync(path, set, TestContext.Current.CancellationToken);
        await TrendRecorder.RecordAsync(path, set, TestContext.Current.CancellationToken);

        (await Executions(set)).Should().HaveCount(1);
        var results = new List<string>();
        await foreach (var r in new DiskBasedResultStore(set.StoreDir).ReadResultsAsync(Path.GetFileNameWithoutExtension(path), cancellationToken: TestContext.Current.CancellationToken))
            results.Add(r.ScenarioName);
        results.Should().HaveCount(2);
    }

    private async Task Rebuild_LoadsAllInDateOrder_AndIsRepeatable()
    {
        var set = Set("reference");
        Write(set, new DateTime(2026, 11, 3, 10, 0, 0, DateTimeKind.Utc));
        Write(set, new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc));
        Write(set, new DateTime(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc));

        (await TrendRecorder.RebuildAsync(set, TextWriter.Null, TestContext.Current.CancellationToken)).Should().Be(3);
        (await TrendRecorder.RebuildAsync(set, TextWriter.Null, TestContext.Current.CancellationToken)).Should().Be(3);

        var store = new DiskBasedResultStore(set.StoreDir);
        var byExecution = new Dictionary<string, DateTime>();
        await foreach (var name in store.GetLatestExecutionNamesAsync(1000, TestContext.Current.CancellationToken))
            await foreach (var r in store.ReadResultsAsync(name, "c1", cancellationToken: TestContext.Current.CancellationToken))
                byExecution[name] = r.CreationTime;
        byExecution.Should().HaveCount(3);
        foreach (var (name, time) in byExecution)
            time.Should().Be(EvalReportStore.Load(Path.Combine(set.ReportsDir, name + ".json"))!.UtcTimestamp);
    }

    private async Task Rebuild_SkipsCorruptReport()
    {
        var set = Set("reference");
        Write(set, new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc));
        File.WriteAllText(Path.Combine(set.ReportsDir, "20261102-100000-bad-full.json"), "{");
        Write(set, new DateTime(2026, 11, 3, 10, 0, 0, DateTimeKind.Utc));
        var log = new StringWriter();

        (await TrendRecorder.RebuildAsync(set, log, TestContext.Current.CancellationToken)).Should().Be(2);

        log.ToString().Should().Contain("20261102-100000-bad-full.json");
        (await Executions(set)).Should().BeEquivalentTo(
            Directory.GetFiles(set.ReportsDir, "*-qwen3_8b-full.json").Select(Path.GetFileNameWithoutExtension));
    }

    private async Task Rebuild_RemovesExecutionWhoseReportWasDeleted()
    {
        var set = Set("reference");
        var keep = Write(set, new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc));
        var gone = Write(set, new DateTime(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc));
        await TrendRecorder.RebuildAsync(set, TextWriter.Null, TestContext.Current.CancellationToken);
        File.Delete(gone);

        await TrendRecorder.RebuildAsync(set, TextWriter.Null, TestContext.Current.CancellationToken);

        (await Executions(set)).Should().Equal(Path.GetFileNameWithoutExtension(keep));
    }

    private async Task Rebuild_DuplicateCaseIdInCaseFile_StillRebuilds()
    {
        var set = Set("reference");
        Write(set, new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc));
        Directory.CreateDirectory(Path.GetDirectoryName(set.CasesPath)!);
        const string c = "{\"id\":\"c1\",\"category\":\"x\",\"prompt\":\"p\",\"expectedTools\":[],\"answerFacts\":[{\"variants\":[\"a\"]}]}";
        File.WriteAllText(set.CasesPath, $"[{c},{c}]");

        (await TrendRecorder.RebuildAsync(set, TextWriter.Null, TestContext.Current.CancellationToken)).Should().Be(1);
    }

    private async Task Record_CrossSetIsolation()
    {
        var reference = Set("reference");
        var cross = Set("crosscheck");
        var path = Write(cross, new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc));

        await TrendRecorder.RecordAsync(path, cross, TestContext.Current.CancellationToken);

        (await Executions(cross)).Should().HaveCount(1);
        (await Executions(reference)).Should().BeEmpty();
    }
}