namespace DndMcpAICsharpFun.Infrastructure.Langfuse;

/// <summary>The few Langfuse REST calls the app needs. Methods throw on HTTP failure; callers log.</summary>
public interface ILangfuseApi
{
    Task ScoreAsync(string traceId, string name, double value, CancellationToken ct, string? observationId = null);

    Task ScoreAsync(string traceId, string name, string category, CancellationToken ct, string? observationId = null);

    /// <summary>Creates the dataset when needed, then upserts the item by id.</summary>
    Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct);

    /// <summary>The dataset's Langfuse id, or null when no dataset has that name. Other failures throw.</summary>
    Task<string?> GetDatasetIdAsync(string name, CancellationToken ct);

    /// <summary>Deletes every trace older than the cutoff, paging until none are left. Returns how many.</summary>
    Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct);
}
