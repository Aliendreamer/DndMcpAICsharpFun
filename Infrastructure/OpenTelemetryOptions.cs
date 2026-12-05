using System.Diagnostics.CodeAnalysis;

namespace DndMcpAICsharpFun.Infrastructure;

[ExcludeFromCodeCoverage]
internal sealed class OpenTelemetryOptions
{
    public bool Enabled { get; init; }
    public string ServiceName { get; init; } = "dnd-mcp-api";

    /// <summary>OTLP gRPC collector endpoint; unset means no OTLP exporter.</summary>
    public string? OtlpEndpoint { get; init; }

    /// <summary>Record prompt and completion text in chat spans. Off by default (player text).</summary>
    public bool AiSensitiveData { get; init; }

    /// <summary>Trace bulk (ingestion) embedding calls too. Off by default: thousands of calls per book.</summary>
    public bool TraceIngestion { get; init; }
}