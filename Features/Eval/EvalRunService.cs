using System.Text.Json;
using System.Threading.Channels;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Infrastructure.Chat;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Eval;

/// <summary>
/// Starts, tracks and cancels the one eval run allowed at a time. Holds no scope: a worker reads
/// <see cref="Requests"/>, executes, and reports back through <see cref="ReportCase"/> / <see cref="CompleteAsync"/>.
/// </summary>
internal sealed partial class EvalRunService(
    EvalRunRepository runs,
    EvalReportImporter importer,
    UserStatusCache status,
    IOptions<EvalOptions> options,
    IOptions<EntityExtractionOptions> extraction,
    IOptions<ChatModelOptions> chatModel,
    TimeProvider time,
    ILogger<EvalRunService> log)
{
    private readonly Lock _gate = new();
    private readonly Channel<EvalRunRequest> _requests = Channel.CreateBounded<EvalRunRequest>(
        new BoundedChannelOptions(1) { SingleReader = true });
    private bool _taken;
    private EvalProgressSnapshot? _current;
    private CancellationTokenSource? _cts;
    private (EvalSet Set, EvalRunStatus Status, int Passed, int Total, string? Error, DateTimeOffset FinishedAt)? _last;

    public event Action? Changed;

    public EvalProgressSnapshot? Current { get { lock (_gate) return _current; } }

    public bool IsRunning { get { lock (_gate) return _taken; } }

    public (EvalSet Set, EvalRunStatus Status, int Passed, int Total, string? Error, DateTimeOffset FinishedAt)? Last
    {
        get { lock (_gate) return _last; }
    }

    internal ChannelReader<EvalRunRequest> Requests => _requests.Reader;

    // The Cosmere questions come from the books, so they stay with the books' own files.
    private string CasesPath(EvalSet set) => Path.Combine(
        EvalSetInfo.Game(set) == GameSystem.Cosmere
            ? Path.Combine(extraction.Value.CanonicalDirectory, "cosmere")
            : options.Value.CasesDir,
        EvalSetInfo.CasesFile(set));

    public EvalStartPreview Preview(EvalSet set)
    {
        var path = CasesPath(set);
        if (!File.Exists(path))
            return new EvalStartPreview(0, TimeSpan.Zero, $"cases file not found: {path}");
        var loaded = TryLoadCases(set, path, out var problem);
        if (loaded is null)
            return new EvalStartPreview(0, TimeSpan.Zero, problem);
        var count = loaded.Count;
        return new EvalStartPreview(count, TimeSpan.FromSeconds(count * EvalStartPreview.SecondsPerCase), null);
    }

    private static IReadOnlyList<EvalCase>? TryLoadCases(EvalSet set, string path, out string? problem)
    {
        try
        {
            problem = null;
            return EvalSetInfo.Game(set) == GameSystem.Cosmere ? CosmereCases.Load(path) : ManualCases.Load(path);
        }
        catch (Exception ex) when (ex is InvalidDataException or JsonException or IOException or UnauthorizedAccessException)
        {
            problem = $"cases file is not valid: {ex.Message}";
            return null;
        }
    }

    public async Task<EvalStartResult> StartAsync(EvalSet set, long actingUserId, CancellationToken ct)
    {
        if (!await status.IsActiveAsync(actingUserId, ct))
            return EvalStartResult.Refused("Your account is no longer active; nothing was started.");

        var path = CasesPath(set);
        if (!File.Exists(path))
            return EvalStartResult.Refused($"cases file not found: {path}");

        var loaded = TryLoadCases(set, path, out var problem);
        if (loaded is null)
            return EvalStartResult.Refused(problem!);
        var total = loaded.Count;

        lock (_gate)
        {
            if (_taken)
                return EvalStartResult.Refused("A run is already in progress.");
            _taken = true;
        }

        CancellationTokenSource? cts = null;
        long? createdRunId = null;
        try
        {
            var startedAt = time.GetUtcNow();
            var runId = await runs.CreateRunAsync(set, EvalRunSource.App, chatModel.Value.Model, actingUserId, startedAt, ct);
            createdRunId = runId;
            cts = new CancellationTokenSource();
            lock (_gate)
            {
                _cts = cts;
                _current = new EvalProgressSnapshot(runId, set, 0, total, 0, startedAt);
            }
            if (!_requests.Writer.TryWrite(new EvalRunRequest(runId, set, loaded, cts.Token)))
                throw new InvalidOperationException("The eval worker queue is full.");
            RaiseChanged();
            return new EvalStartResult(true, runId, null);
        }
        catch (Exception ex)
        {
            cts?.Dispose();
            lock (_gate) { _taken = false; _current = null; _cts = null; }
            if (createdRunId is { } orphan)
                await MarkFailedAsync(orphan, ex);
            throw;
        }
    }

    private async Task MarkFailedAsync(long runId, Exception cause)
    {
        try
        {
            await runs.FinishRunAsync(
                runId, EvalRunStatus.Failed, 0, 0, 0, null, cause.Message, time.GetUtcNow(), CancellationToken.None);
        }
        catch (Exception ex)
        {
            LogMarkFailedFailed(log, runId, ex);
        }
    }

    public async Task<EvalCancelResult> CancelAsync(long actingUserId)
    {
        if (!await status.IsActiveAsync(actingUserId, CancellationToken.None))
            return EvalCancelResult.UserInactive;
        lock (_gate)
        {
            if (!_taken || _cts is null)
                return EvalCancelResult.NothingRunning;
            _cts.Cancel();
            return EvalCancelResult.Cancelled;
        }
    }

    public async Task<EvalImportResult?> ImportReportsAsync(long actingUserId, CancellationToken ct)
    {
        if (!await status.IsActiveAsync(actingUserId, ct))
            return null;
        var result = await importer.ImportAsync(ct);
        RaiseChanged();
        return result;
    }

    internal void ReportCase(int done, int total, bool passed)
    {
        lock (_gate)
        {
            if (_current is null)
                return;
            _current = _current with { Done = done, Total = total, Passed = _current.Passed + (passed ? 1 : 0) };
        }
        RaiseChanged();
    }

    internal Task CompleteAsync(long runId, EvalRunStatus runStatus, string? error)
    {
        lock (_gate)
        {
            if (_current is { } c && c.RunId == runId)
            {
                _last = (c.Set, runStatus, c.Passed, c.Total, error, time.GetUtcNow());
                _current = null;
            }
            _cts?.Dispose();
            _cts = null;
            _taken = false;
        }
        RaiseChanged();
        return Task.CompletedTask;
    }

    private void RaiseChanged()
    {
        var handlers = Changed?.GetInvocationList();
        if (handlers is null)
            return;
        foreach (var handler in handlers)
        {
            try { ((Action)handler)(); }
            catch (Exception ex) { LogSubscriberFailed(log, ex); }
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Could not mark eval run {RunId} Failed after its start failed")]
    private static partial void LogMarkFailedFailed(ILogger logger, long runId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "An eval run Changed subscriber threw")]
    private static partial void LogSubscriberFailed(ILogger logger, Exception ex);
}