using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Qdrant;

using Google.Protobuf;

using Grpc.Net.Client;

using Microsoft.Extensions.Options;

using Qdrant.Client;
using Qdrant.Client.Grpc;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

/// <summary>
/// Pins the wire request the dense-search adapter sends. A recording gRPC handler captures the
/// <see cref="QueryPoints"/> so we assert filter, limit, threshold, vector name, payload and
/// rescoring params without a Qdrant server.
/// </summary>
public sealed class QdrantSearchClientAdapterTests
{
    private static byte[] GrpcFrame(byte[] message)
    {
        var frame = new byte[5 + message.Length];
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(frame.AsSpan(1, 4), (uint)message.Length);
        message.CopyTo(frame, 5);
        return frame;
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public string? Path { get; private set; }
        public byte[]? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Path = request.RequestUri!.AbsolutePath;
            var bytes = await request.Content!.ReadAsByteArrayAsync(ct);
            Body = bytes[5..]; // strip the 5-byte gRPC frame header
            var response = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Version = new Version(2, 0),
                Content = new ByteArrayContent(QdrantSearchClientAdapterTests.GrpcFrame(new QueryResponse().ToByteArray())),
            };
            response.Content.Headers.ContentType = new("application/grpc");
            response.TrailingHeaders.Add("grpc-status", "0");
            return response;
        }
    }

    private static (QdrantSearchClientAdapter Adapter, RecordingHandler Handler) Create(QdrantQuantizationOptions q)
    {
        var handler = new RecordingHandler();
        var channel = GrpcChannel.ForAddress("http://localhost:6334", new GrpcChannelOptions { HttpHandler = handler });
        var client = new QdrantClient(new QdrantGrpcClient(channel));
        var options = Options.Create(new QdrantOptions { Quantization = q });
        return (new QdrantSearchClientAdapter(client, options), handler);
    }

    [Fact]
    public async Task A_search_sends_exactly_the_filter_limit_threshold_and_rescoring_it_was_given()
    {
        await SearchAsync_sends_default_vector_query_with_filter_limit_threshold_and_rescore();
        await SearchAsync_without_threshold_or_rescore_omits_them();
    }

    private static async Task SearchAsync_sends_default_vector_query_with_filter_limit_threshold_and_rescore()
    {
        var (adapter, handler) = Create(new QdrantQuantizationOptions { Enabled = true, Rescore = true, Oversampling = 2.5 });
        var filter = new Filter();
        filter.Must.Add(new Condition { Field = new FieldCondition { Key = "version", Match = new Match { Keyword = "2024" } } });

        await adapter.SearchAsync("dnd_blocks", new float[] { 0.1f, 0.2f, 0.3f }, filter, 7, 0.4f, TestContext.Current.CancellationToken);

        handler.Path.Should().EndWith("/Query");
        var req = QueryPoints.Parser.ParseFrom(handler.Body);
        req.CollectionName.Should().Be("dnd_blocks");
        req.Query.Nearest.Dense.Data.Should().Equal(0.1f, 0.2f, 0.3f);
        req.HasUsing.Should().BeFalse("the default (unnamed) vector was searched before");
        req.Limit.Should().Be(7);
        req.ScoreThreshold.Should().BeApproximately(0.4f, 1e-6f);
        req.Filter.Should().BeEquivalentTo(filter);
        req.Params.Quantization.Rescore.Should().BeTrue();
        req.Params.Quantization.Oversampling.Should().BeApproximately(2.5, 1e-9);
        req.Prefetch.Should().BeEmpty();
        req.WithPayload.Enable.Should().BeTrue("payload is returned, as it was with the old SearchAsync");
        req.WithVectors.Enable.Should().BeFalse();
    }

    private static async Task SearchAsync_without_threshold_or_rescore_omits_them()
    {
        var (adapter, handler) = Create(new QdrantQuantizationOptions { Enabled = false });

        await adapter.SearchAsync("dnd_entities", new float[] { 1f }, cancellationToken: TestContext.Current.CancellationToken);

        var req = QueryPoints.Parser.ParseFrom(handler.Body);
        req.HasScoreThreshold.Should().BeFalse();
        req.Filter.Should().BeNull();
        req.Params.Should().BeNull();
        req.Limit.Should().Be(10);
    }
}