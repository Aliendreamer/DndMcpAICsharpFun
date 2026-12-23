using System.Diagnostics;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Infrastructure;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

using OllamaSharp;

namespace DndMcpAICsharpFun.Tests.Embedding;

public sealed class EmbeddingPipelineTests
{
    private static async Task<List<Activity>> EmbedAsync(bool traced, string[] inputs)
    {
        var started = new List<Activity>();
        // The listener hears every test running now; only this one's spans carry this trace.
        using var test = new Activity("embedding test").SetIdFormat(ActivityIdFormat.W3C).Start();
        var trace = test.TraceId;
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == AiTelemetry.SourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = a =>
            {
                if (a.TraceId != trace) return;
                lock (started) started.Add(a);
            },
        };
        ActivitySource.AddActivityListener(listener);

        using var http = new HttpClient(new OllamaEmbeddingServiceTests.EmbedHandler()) { BaseAddress = new Uri("http://ollama.test") };
        var generator = EmbeddingPipeline.Build(new OllamaApiClient(http, "nomic-embed-text"), null, traced);
        var sut = new OllamaEmbeddingService(generator,
            Options.Create(new DndMcpAICsharpFun.Infrastructure.Ollama.OllamaOptions { EmbeddingModel = "nomic-embed-text" }),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<OllamaEmbeddingService>.Instance);
        await sut.EmbedAsync(inputs);
        return started;
    }

    [Fact]
    public async Task Embedding_call_emits_span_with_model_and_operation()
    {
        var spans = await EmbedAsync(traced: true, ["a", "b", "c"]);

        var span = spans.Should().ContainSingle(a => a.OperationName.StartsWith("embeddings")).Subject;
        span.Source.Name.Should().Be(AiTelemetry.SourceName);
        span.GetTagItem("gen_ai.request.model").Should().Be("nomic-embed-text");
        span.GetTagItem("gen_ai.operation.name").Should().Be("embeddings");
        span.GetTagItem("gen_ai.provider.name").Should().Be("ollama");
    }

    [Fact]
    public async Task Untraced_pipeline_emits_no_span()
    {
        var spans = await EmbedAsync(traced: false, ["a"]);

        spans.Should().BeEmpty();
    }
}