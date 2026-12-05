using System.Net;
using System.Text;
using System.Text.Json;

using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Infrastructure.Ollama;

using FluentAssertions;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using OllamaSharp;

namespace DndMcpAICsharpFun.Tests.Embedding;

public sealed class OllamaEmbeddingServiceTests
{
    /// <summary>Captures every /api/embed request body and answers one vector per input (or a canned reply).</summary>
    internal sealed class EmbedHandler(Func<JsonElement, string>? reply = null) : HttpMessageHandler
    {
        public List<JsonElement> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = await request.Content!.ReadAsStringAsync(ct);
            var json = JsonDocument.Parse(body).RootElement.Clone();
            Requests.Add(json);
            var answer = reply?.Invoke(json) ?? DefaultReply(json);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(answer, Encoding.UTF8, "application/json"),
            };
        }

        // Vector = [index-in-request, input length] so tests can tell inputs apart.
        private static string DefaultReply(JsonElement req)
        {
            var inputs = req.GetProperty("input").EnumerateArray().Select(e => e.GetString()!).ToArray();
            var vecs = string.Join(",", inputs.Select((s, i) => $"[{i},{s.Length}]"));
            return $$"""{"model":"m","embeddings":[{{vecs}}]}""";
        }
    }

    internal static OllamaEmbeddingService BuildSut(HttpMessageHandler handler, string model = "nomic-embed-text")
    {
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://ollama.test") };
        return new OllamaEmbeddingService(
            new OllamaApiClient(http, model),
            Options.Create(new OllamaOptions { EmbeddingModel = model }),
            NullLogger<OllamaEmbeddingService>.Instance);
    }

    [Fact]
    public async Task Adapter_sends_same_truncated_batched_inputs_as_before()
    {
        var handler = new EmbedHandler();
        var sut = BuildSut(handler);
        var texts = Enumerable.Range(0, 70).Select(i => i == 0 ? new string('x', 2500) : $"t{i}").ToList();

        await sut.EmbedAsync(texts, TestContext.Current.CancellationToken);

        handler.Requests.Should().HaveCount(2, "64 per batch");
        handler.Requests[0].GetProperty("input").GetArrayLength().Should().Be(64);
        handler.Requests[1].GetProperty("input").GetArrayLength().Should().Be(6);
        handler.Requests[0].GetProperty("input")[0].GetString()!.Length.Should().Be(2000);
        handler.Requests[0].GetProperty("input")[1].GetString().Should().Be("t1");
        handler.Requests.Should().OnlyContain(r => r.GetProperty("model").GetString() == "nomic-embed-text");
        handler.Requests.Should().OnlyContain(r => r.GetProperty("truncate").GetBoolean());
    }

    [Fact]
    public async Task Adapter_returns_vectors_unchanged()
    {
        var handler = new EmbedHandler(_ => """{"model":"m","embeddings":[[1.5,2,3],[4,5,6.25]]}""");
        var sut = BuildSut(handler);

        var result = await sut.EmbedAsync(["a", "b"], TestContext.Current.CancellationToken);

        result.Should().HaveCount(2);
        result[0].Should().Equal(1.5f, 2f, 3f);
        result[1].Should().Equal(4f, 5f, 6.25f);
    }

    [Fact]
    public async Task Null_embeddings_throw_same_message()
    {
        var handler = new EmbedHandler(_ => """{"model":"m"}""");
        var sut = BuildSut(handler);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.EmbedAsync(["a"], TestContext.Current.CancellationToken));

        ex.Message.Should().Be(
            "Ollama returned null embeddings for model 'nomic-embed-text'. Check that the model is loaded and supports embedding.");
    }

    [Fact]
    public async Task HttpRequestException_wraps_as_InvalidOperationException_with_model()
    {
        var sut = BuildSut(new ThrowingHandler());

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.EmbedAsync(["hello"], TestContext.Current.CancellationToken));

        ex.Message.Should().StartWith("Ollama embedding request failed (model: nomic-embed-text): connection refused");
        ex.InnerException.Should().BeOfType<HttpRequestException>();
    }

    [Fact]
    public async Task Cancellation_token_is_forwarded()
    {
        var sut = BuildSut(new EmbedHandler());
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => sut.EmbedAsync(["hello"], cts.Token));
    }

    private sealed class ThrowingHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            throw new HttpRequestException("connection refused");
    }
}
