using System.Security.Cryptography;
using System.Text;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Eval.Runner;

namespace DndMcpAICsharpFun.Features.Eval;

/// <summary>
/// Executes the eval runs queued by <see cref="EvalRunService"/>, one at a time, and stores every case as it finishes.
/// On startup it marks rows a crash left <see cref="EvalRunStatus.Running"/> as <see cref="EvalRunStatus.Interrupted"/>.
/// </summary>
internal sealed partial class EvalRunWorker(
    EvalRunService service,
    EvalRunRepository runs,
    EvalReportImporter importer,
    IServiceScopeFactory scopes,
    LangfuseEvalSink langfuse,
    TimeProvider time,
    ILogger<EvalRunWorker> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await StartupAsync(stoppingToken);
            await foreach (var request in service.Requests.ReadAllAsync(stoppingToken))
                await ExecuteRunAsync(request, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // shutting down
        }
    }

    /// <summary>Marks leftover Running rows Interrupted, then imports the old reports when there are no runs at all. Never throws.</summary>
    internal async Task StartupAsync(CancellationToken ct)
    {
        try
        {
            var interrupted = await runs.MarkRunningInterruptedAsync(time.GetUtcNow(), ct);
            if (interrupted > 0)
                LogInterrupted(log, interrupted);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogStartupStepFailed(log, "marking interrupted runs", ex);
        }

        try
        {
            if (!await runs.AnyAsync(ct))
                await importer.ImportAsync(ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogStartupStepFailed(log, "importing old reports", ex);
        }
    }

    internal async Task ExecuteRunAsync(EvalRunRequest request, CancellationToken stopping)
    {
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(request.Token, stopping);
        var status = EvalRunStatus.Completed;
        string? error = null;
        string? hash = null;
        int done = 0, passed = 0, infra = 0, total = 0;
        try
        {
            using var scope = scopes.CreateScope();
            var client = scope.ServiceProvider.GetRequiredService<IEvalTurnClient>();
            var cases = request.Cases;
            total = cases.Count;
            hash = CaseSetHasher.Hash(cases, []);

            await langfuse.StartRunAsync(request.RunId, request.Set, cases, linked.Token);

            await FullChainRunner.RunAsync(cases, 1, client, linked.Token, async (_, count, result) =>
            {
                var outcomes = result.Runs.Select(EvalReport.Label).ToList();
                var infraRuns = result.Runs.Count(s => s.Outcome == RunOutcome.InfraError);
                var row = new EvalCaseResult
                {
                    CaseId = result.Case.Id,
                    Category = result.Case.Category,
                    Tag = result.Case.Tag,
                    Passed = result.Passed,
                    Outcomes = outcomes,
                    TraceId = result.Runs.FirstOrDefault()?.TraceId,
                    Detail = EvalDetailCap.Cap(result.Runs.Select(s => s.Detail ?? new RunDetail([], string.Empty)).ToList()),
                };
                await runs.AddCaseResultAsync(request.RunId, row, CancellationToken.None);
                await langfuse.CaseGradedAsync(request.RunId, request.Set, row, result.Runs.FirstOrDefault()?.RootSpanId, linked.Token);
                done++;
                if (result.Passed)
                    passed++;
                infra += infraRuns;
                service.ReportCase(done, count, result.Passed);
            }, tagFor: c => TagFor(request, c));
        }
        catch (OperationCanceledException) when (linked.IsCancellationRequested)
        {
            status = stopping.IsCancellationRequested ? EvalRunStatus.Interrupted : EvalRunStatus.Cancelled;
            total = done;
        }
        catch (Exception ex)
        {
            status = EvalRunStatus.Failed;
            error = ex.Message;
            // A Cosmere turn's error can hold book text: the log gets its type alone.
            if (EvalSetInfo.Game(request.Set) == GameSystem.Cosmere)
                LogQuietRunFailed(log, request.RunId, (ex.InnerException ?? ex).GetType().Name);
            else
                LogRunFailed(log, request.RunId, ex);
        }
        finally
        {
            langfuse.EndRun(request.RunId);
            try
            {
                await runs.FinishRunAsync(
                    request.RunId, status, passed, status == EvalRunStatus.Completed ? total : done, infra, hash, error,
                    time.GetUtcNow(), CancellationToken.None);
            }
            catch (Exception ex)
            {
                LogFinishFailed(log, request.RunId, ex);
            }
            await service.CompleteAsync(request.RunId, status, error);
        }
    }

    private static EvalTurnTag TagFor(EvalRunRequest request, EvalCase c)
    {
        var game = EvalSetInfo.Game(request.Set);
        var quiet = game == GameSystem.Cosmere;
        // A Cosmere question's id can name a thing of the books, and it goes to the trace: send its hash.
        var id = quiet ? Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(c.Id)))[..12] : c.Id;
        return new EvalTurnTag(
            $"eval-{request.RunId}", id, request.Set.ToString().ToLowerInvariant(),
            quiet ? null : LangfuseEvalSink.ExpectedText(c))
        { Game = game };
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Eval run {RunId} failed ({Error})")]
    private static partial void LogQuietRunFailed(ILogger logger, long runId, string error);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Marked {Count} eval run(s) left Running as Interrupted")]
    private static partial void LogInterrupted(ILogger logger, int count);

    [LoggerMessage(Level = LogLevel.Error, Message = "Eval startup step failed: {Step}")]
    private static partial void LogStartupStepFailed(ILogger logger, string step, Exception ex);

    [LoggerMessage(Level = LogLevel.Error, Message = "Eval run {RunId} failed")]
    private static partial void LogRunFailed(ILogger logger, long runId, Exception ex);

    [LoggerMessage(Level = LogLevel.Error, Message = "Could not store the final state of eval run {RunId}")]
    private static partial void LogFinishFailed(ILogger logger, long runId, Exception ex);
}