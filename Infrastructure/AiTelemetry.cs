using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Infrastructure;

/// <summary>
/// Telemetry for model calls: one source/meter name, and the standard pipeline pieces. MEAI's
/// <c>FunctionInvokingChatClient</c> takes its <see cref="System.Diagnostics.ActivitySource"/> from the client it wraps
/// (<c>GetService&lt;ActivitySource&gt;()</c>), so the OpenTelemetry client must sit INSIDE function invocation;
/// otherwise there are no per-tool spans.
/// </summary>
public static class AiTelemetry
{
    public const string SourceName = "DndMcpAICsharpFun.AI";

    /// <summary>
    /// Adds the trace/metric client and Debug-level call logging. Call it after UseFunctionInvocation (or with no
    /// function invocation at all) so it is the inner client; prompt and completion text is only recorded when
    /// <paramref name="sensitiveData"/> is on.
    /// </summary>
    public static ChatClientBuilder UseAiTelemetry(this ChatClientBuilder builder, ILoggerFactory? loggerFactory, bool sensitiveData) =>
        builder
            .UseOpenTelemetry(loggerFactory, SourceName, c => c.EnableSensitiveData = sensitiveData)
            .UseLogging(loggerFactory ?? Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
}
