namespace DndMcpAICsharpFun.Infrastructure.Langfuse;

/// <summary>Used when no API keys are set: every call does nothing.</summary>
public sealed class NoOpLangfuseApi : ILangfuseApi
{
    public Task ScoreAsync(string traceId, string name, double value, CancellationToken ct) => Task.CompletedTask;

    public Task ScoreAsync(string traceId, string name, string category, CancellationToken ct) => Task.CompletedTask;

    public Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct) => Task.CompletedTask;

    public Task LinkDatasetRunItemAsync(string dataset, string runName, string itemId, string traceId, CancellationToken ct) => Task.CompletedTask;

    public Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct) => Task.FromResult(0);
}
