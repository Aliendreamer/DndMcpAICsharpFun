using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Admin.Maintenance;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class MaintenanceServiceTests
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero));

    private (MaintenanceGate Gate, MaintenanceService Svc) Create()
    {
        var gate = new MaintenanceGate(_clock);
        var scopes = new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>();
        return (gate, new MaintenanceService(gate, scopes, new FakeUserStatus(), NullLogger<MaintenanceService>.Instance));
    }

    [Fact]
    public async Task One_action_runs_at_a_time_for_an_active_admin_and_the_gate_is_always_released()
    {
        await Inactive_acting_admin_is_refused_without_taking_the_gate();
        await Second_action_while_running_returns_busy();
        await Exception_becomes_error_result_and_releases_the_gate();
        await Gate_is_released_when_the_body_is_cancelled();
        await Gate_remembers_the_last_result_and_time();
        await A_throwing_changed_subscriber_does_not_break_the_run();
        await Each_run_gets_its_own_scope_that_is_disposed_afterwards();
    }

    [Fact]
    public void A_results_text_counts_everything_and_cuts_a_long_detail()
    {
        Validation_with_only_needs_review_is_ok_but_a_notice();
        Detail_is_capped_at_200_lines_with_the_full_count_in_the_summary();
    }

    private async Task Inactive_acting_admin_is_refused_without_taking_the_gate()
    {
        var gate = new MaintenanceGate(_clock);
        var status = new FakeUserStatus();
        status.Inactive.Add(7);
        var svc = new MaintenanceService(gate, new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>(),
            status, NullLogger<MaintenanceService>.Instance);
        var ran = false;

        var result = await svc.RunAsync(MaintenanceAction.RebuildBm25, 7, (_, _) =>
        {
            ran = true;
            return Task.FromResult(new MaintenanceResult(true, "x"));
        });

        result.Ok.Should().BeFalse();
        ran.Should().BeFalse();
        gate.IsBusy.Should().BeFalse();
        gate.LastResult.Should().BeNull();
    }

    private async Task Second_action_while_running_returns_busy()
    {
        var (gate, svc) = Create();
        var release = new TaskCompletionSource();
        var started = new TaskCompletionSource();

        var first = svc.RunAsync(MaintenanceAction.RebuildBm25, 1, async (_, _) =>
        {
            started.SetResult();
            await release.Task;
            return new MaintenanceResult(true, "done", null);
        });
        await started.Task;

        gate.IsBusy.Should().BeTrue();
        gate.Current.Should().Be(MaintenanceAction.RebuildBm25);

        var second = await svc.RunAsync(MaintenanceAction.ValidateCanonical, 1, (_, _) => Task.FromResult(new MaintenanceResult(true, "x", null)));
        second.IsBusy.Should().BeTrue();
        second.Ok.Should().BeFalse();

        release.SetResult();
        (await first).Ok.Should().BeTrue();
        gate.IsBusy.Should().BeFalse();
    }

    private async Task Exception_becomes_error_result_and_releases_the_gate()
    {
        var (gate, svc) = Create();

        var result = await svc.RunAsync(MaintenanceAction.ImportFivetools, 1, (_, _) => throw new InvalidOperationException("boom"));

        result.Ok.Should().BeFalse();
        result.IsBusy.Should().BeFalse();
        result.Summary.Should().Contain("boom");
        gate.IsBusy.Should().BeFalse();
    }

    private async Task Gate_is_released_when_the_body_is_cancelled()
    {
        var (gate, svc) = Create();

        var result = await svc.RunAsync(MaintenanceAction.RebuildBm25, 1, (_, _) => throw new OperationCanceledException());

        result.Ok.Should().BeFalse();
        gate.IsBusy.Should().BeFalse();
        (await svc.RunAsync(MaintenanceAction.RebuildBm25, 1, (_, _) => Task.FromResult(new MaintenanceResult(true, "again")))).Ok
            .Should().BeTrue();
    }

    private async Task Gate_remembers_the_last_result_and_time()
    {
        var (gate, svc) = Create();
        gate.LastResult.Should().BeNull();

        await svc.RunAsync(MaintenanceAction.ReconcileRegistry, 1, (_, _) => Task.FromResult(new MaintenanceResult(true, "ok!")));

        gate.LastAction.Should().Be(MaintenanceAction.ReconcileRegistry);
        gate.LastResult!.Summary.Should().Be("ok!");
        gate.LastFinishedAt.Should().Be(_clock.GetUtcNow());
    }

    private async Task A_throwing_changed_subscriber_does_not_break_the_run()
    {
        var (gate, svc) = Create();
        gate.Changed += () => throw new InvalidOperationException("dead circuit");

        var result = await svc.RunAsync(MaintenanceAction.RebuildBm25, 1, (_, _) => Task.FromResult(new MaintenanceResult(true, "fine")));

        result.Ok.Should().BeTrue();
        gate.IsBusy.Should().BeFalse();
    }

    private async Task Each_run_gets_its_own_scope_that_is_disposed_afterwards()
    {
        var services = new ServiceCollection();
        services.AddScoped<ScopedProbe>();
        var gate = new MaintenanceGate(_clock);
        var svc = new MaintenanceService(gate, services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>(),
            new FakeUserStatus(), NullLogger<MaintenanceService>.Instance);
        ScopedProbe? seen = null;

        await svc.RunAsync(MaintenanceAction.RebuildBm25, 1, (sp, _) =>
        {
            seen = sp.GetRequiredService<ScopedProbe>();
            return Task.FromResult(new MaintenanceResult(true, "x"));
        });

        seen!.Disposed.Should().BeTrue();
    }

    private sealed class ScopedProbe : IDisposable
    {
        public bool Disposed { get; private set; }
        public void Dispose() => Disposed = true;
    }

    private void Validation_with_only_needs_review_is_ok_but_a_notice()
    {
        var result = MaintenanceService.DescribeValidation(new CanonicalValidationReport(
            3, 100, [], [], [new CanonicalNeedsReviewWarning("mm.json", 4)]));

        result.Ok.Should().BeTrue();
        result.Notice.Should().BeTrue();
        result.Summary.Should().Contain("1 needing review");
        result.Detail.Should().Contain("mm.json");
    }

    private void Detail_is_capped_at_200_lines_with_the_full_count_in_the_summary()
    {
        var groups = Enumerable.Range(0, 250)
            .Select(i => new DuplicateGroup($"k{i}", "w", ["l"]))
            .ToList();

        var result = MaintenanceService.DescribeDuplicates(new DuplicateReport(250, 250, groups), applied: false);

        result.Summary.Should().Contain("250 duplicate group");
        var lines = result.Detail!.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        lines.Should().HaveCount(201);
        lines[^1].Should().Be("... 50 more not shown");
        result.Detail.Should().Contain("k199").And.NotContain("k200:");
    }
}