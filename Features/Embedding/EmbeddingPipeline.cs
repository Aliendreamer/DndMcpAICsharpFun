using DndMcpAICsharpFun.Infrastructure;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Embedding;

/// <summary>
/// The MEAI embedding pipelines over the Ollama client. Telemetry and logging wrap the model call, so every real call
/// is a span; bulk ingestion embeds are only traced when asked (thousands of calls per book).
/// </summary>
public static class EmbeddingPipeline
{
    public static IEmbeddingGenerator<string, Embedding<float>> Build(
        IEmbeddingGenerator<string, Embedding<float>> inner,
        Microsoft.Extensions.Logging.ILoggerFactory? loggerFactory,
        bool traced)
    {
        var builder = inner.AsBuilder();
        if (traced)
        {
            builder.UseOpenTelemetry(loggerFactory, AiTelemetry.SourceName)
                .UseLogging(loggerFactory ?? Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
        }
        return builder.Build();
    }
}
