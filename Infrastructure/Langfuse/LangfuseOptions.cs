namespace DndMcpAICsharpFun.Infrastructure.Langfuse;

/// <summary>The <c>Langfuse</c> section: where the UI is, how to call its API, and how long traces are kept.</summary>
public sealed class LangfuseOptions
{
    public const string Section = "Langfuse";

    public bool Enabled { get; init; }

    /// <summary>The address a browser uses (for trace links).</summary>
    public string? PublicUrl { get; init; }

    /// <summary>The address the app uses to call the API (inside the compose network).</summary>
    public string? ApiUrl { get; init; }

    public string ProjectId { get; init; } = "devinfra";
    public string? PublicKey { get; init; }
    public string? SecretKey { get; init; }
    public int RetentionDays { get; init; } = 30;

    public bool HasApiKeys => !string.IsNullOrWhiteSpace(PublicKey) && !string.IsNullOrWhiteSpace(SecretKey);

    /// <summary>Both keys and the API address are set: the real API client is used.</summary>
    public bool ApiConfigured => HasApiKeys && !string.IsNullOrWhiteSpace(ApiUrl);

    /// <summary>Link to a trace in the Langfuse UI; null when there is no public address or no trace id.</summary>
    public string? TraceUrl(string? traceId) =>
        string.IsNullOrWhiteSpace(PublicUrl) || string.IsNullOrWhiteSpace(traceId)
            ? null
            : $"{PublicUrl.TrimEnd('/')}/project/{ProjectId}/traces/{traceId}";
}
