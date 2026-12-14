using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Admin.Maintenance;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup;

using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class MaintenanceServiceTests
{
    private static MaintenanceService Service(MaintenanceGate gate) =>
        new(gate, null!, null!, null!, null!, null!, null!, NullLogger<MaintenanceService>.Instance);

    [Fact]
    public async Task Second_action_while_running_returns_busy()
    {
        var gate = new MaintenanceGate();
        var svc = Service(gate);
        var release = new TaskCompletionSource();
        var started = new TaskCompletionSource();

        var first = svc.RunAsync(MaintenanceAction.RebuildBm25, async _ =>
        {
            started.SetResult();
            await release.Task;
            return new MaintenanceResult(true, "done", null);
        });
        await started.Task;

        gate.IsBusy.Should().BeTrue();
        gate.Current.Should().Be(MaintenanceAction.RebuildBm25);

        var second = await svc.RunAsync(MaintenanceAction.ValidateCanonical, _ => Task.FromResult(new MaintenanceResult(true, "x", null)));
        second.IsBusy.Should().BeTrue();
        second.Ok.Should().BeFalse();

        release.SetResult();
        (await first).Ok.Should().BeTrue();
        gate.IsBusy.Should().BeFalse();
    }

    [Fact]
    public async Task Exception_becomes_error_result_and_releases_the_gate()
    {
        var gate = new MaintenanceGate();
        var svc = Service(gate);

        var result = await svc.RunAsync(MaintenanceAction.ImportFivetools, _ => throw new InvalidOperationException("boom"));

        result.Ok.Should().BeFalse();
        result.IsBusy.Should().BeFalse();
        result.Summary.Should().Contain("boom");
        gate.IsBusy.Should().BeFalse();
    }

    [Fact]
    public void Result_text_for_each_action()
    {
        MaintenanceService.DescribeDuplicates(new DuplicateReport(0, 0, []), applied: false).Summary
            .Should().Contain("No duplicates");

        var dup = MaintenanceService.DescribeDuplicates(
            new DuplicateReport(1, 2, [new DuplicateGroup("spell:fireball", "w", ["l1", "l2"])]), applied: false);
        dup.Summary.Should().Contain("1 duplicate group").And.Contain("2 losers");
        dup.Detail.Should().Contain("spell:fireball");
        MaintenanceService.DescribeDuplicates(new DuplicateReport(1, 2, []), applied: true).Summary
            .Should().Contain("Compacted");

        var backfill = MaintenanceService.DescribeBackfill(new Dictionary<string, long> { ["phb"] = 3, ["dmg"] = 4 });
        backfill.Summary.Should().Contain("7");
        backfill.Detail.Should().Contain("phb").And.Contain("dmg");

        MaintenanceService.DescribeImport(new FivetoolsImportResult(10, 8, 1, 1, ["mm"])).Summary
            .Should().Contain("8").And.Contain("10");

        MaintenanceService.DescribeReconcile(["a", "b"]).Summary.Should().Contain("2");
        MaintenanceService.DescribeReconcile([]).Summary.Should().Contain("Nothing");

        var clean = MaintenanceService.DescribeValidation(new CanonicalValidationReport(3, 100, [], []));
        clean.Ok.Should().BeTrue();
        var bad = MaintenanceService.DescribeValidation(new CanonicalValidationReport(
            3, 100, [new CanonicalValidationFailure("a.json", "Schema", "bad field")], []));
        bad.Ok.Should().BeFalse();
        bad.Detail.Should().Contain("a.json").And.Contain("bad field");
    }
}