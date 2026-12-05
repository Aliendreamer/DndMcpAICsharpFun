using System.Diagnostics;

using DndMcpAICsharpFun.Infrastructure.Ollama;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Embedding;

public sealed partial class OllamaEmbeddingService(
    IEmbeddingGenerator<string, Embedding<float>> generator,
    IOptions<OllamaOptions> options,
    ILogger<OllamaEmbeddingService> logger) : IEmbeddingService
{
    // About 480 of the model's 512 tokens for our prose; Truncate covers denser text.
    private const int MaxEmbedChars = 2000;
    private const int BatchSize = 64;

    private readonly string _model = options.Value.EmbeddingModel;

    // OllamaSharp's generator adapter reads "truncate" (and keep_alive/dimensions) from AdditionalProperties; without it Truncate is not sent.
    private readonly EmbeddingGenerationOptions _options = new()
    {
        ModelId = options.Value.EmbeddingModel,
        AdditionalProperties = new() { ["truncate"] = true },
    };

    public async Task<IList<float[]>> EmbedAsync(IList<string> texts, CancellationToken ct = default)
    {
        LogEmbedBatchStart(logger, texts.Count, _model);
        var sw = Stopwatch.StartNew();

        var prepared = new string[texts.Count];
        var truncated = 0;
        for (var i = 0; i < texts.Count; i++)
        {
            var t = texts[i] ?? string.Empty;
            if (t.Length > MaxEmbedChars)
            {
                prepared[i] = t[..MaxEmbedChars];
                truncated++;
            }
            else
            {
                prepared[i] = t;
            }
        }
        if (truncated > 0)
            LogTruncated(logger, truncated, texts.Count, MaxEmbedChars);

        try
        {
            var vectors = new List<float[]>(prepared.Length);
            foreach (var batch in prepared.Chunk(BatchSize))
            {
                var generated = await generator.GenerateAsync(batch, _options, ct);
                // OllamaSharp's generator maps a null Embeddings to an empty result; an empty reply to a non-empty batch is the same failure.
                if (generated.Count == 0 && batch.Length > 0)
                    throw new InvalidOperationException(
                        $"Ollama returned null embeddings for model '{_model}'. Check that the model is loaded and supports embedding.");
                foreach (var embedding in generated)
                    vectors.Add(embedding.Vector.ToArray());
            }
            LogEmbedBatchDone(logger, texts.Count, _model, sw.ElapsedMilliseconds);
            return vectors;
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                $"Ollama embedding request failed (model: {_model}): {ex.Message}", ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Embedding {ChunkCount} chunks with {Model}")]
    private static partial void LogEmbedBatchStart(ILogger logger, int chunkCount, string model);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Embedded {ChunkCount} chunks with {Model} in {ElapsedMs}ms")]
    private static partial void LogEmbedBatchDone(ILogger logger, int chunkCount, string model, long elapsedMs);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Truncated {Count}/{Total} inputs to {MaxChars} chars before embedding")]
    private static partial void LogTruncated(ILogger logger, int count, int total, int maxChars);
}