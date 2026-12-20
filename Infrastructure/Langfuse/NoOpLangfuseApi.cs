namespace DndMcpAICsharpFun.Infrastructure.Langfuse;

/// <summary>Used when no API keys are set: every call does nothing.</summary>
public sealed class NoOpLangfuseApi : ILangfuseApi
{
    public Task ScoreAsync(string traceId, string name, double value, CancellationToken ct, string? observationId = null) => Task.CompletedTask;

    public Task ScoreAsync(string traceId, string name, string category, CancellationToken ct, string? observationId = null) => Task.CompletedTask;

    public Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct) => Task.CompletedTask;

    public Task<string?> GetDatasetIdAsync(string name, CancellationToken ct) => Task.FromResult<string?>(null);

    public Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct) => Task.FromResult(0);
}
