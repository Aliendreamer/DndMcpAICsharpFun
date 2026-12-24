using AwesomeAssertions;

using System.Net;
using System.Text;

using DndMcpAICsharpFun.Infrastructure.Langfuse;

using zborek.Langfuse.Client;
using zborek.Langfuse.Models.Core;
using zborek.Langfuse.Models.Dataset;
using zborek.Langfuse.Models.Score;
using zborek.Langfuse.Models.Trace;

namespace DndMcpAICsharpFun.Tests.Langfuse;

public class LangfuseApiTests
{
    private sealed class FakeHandler : HttpMessageHandler
    {
        public readonly List<(HttpMethod Method, string Path, string Body)> Calls = [];
        private readonly Queue<string> _pages;

        public FakeHandler(params string[] pages) => _pages = new(pages);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(ct);
            Calls.Add((request.Method, request.RequestUri!.PathAndQuery, body));
            var json = request.Method == HttpMethod.Get ? _pages.Dequeue() : "{}";
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
        }
    }

    private static LangfuseApi Api(FakeHandler handler, ILangfuseClient sdk) =>
        new(sdk, new HttpClient(handler) { BaseAddress = new Uri("http://langfuse") });

    [Fact]
    public async Task Scores_dataset_lookups_and_old_trace_deletion_go_through_the_api_as_expected()
    {
        await DeleteTracesOlderThan_pages_by_cursor_and_deletes_distinct_ids_once();
        await DeleteTracesOlderThan_with_no_observations_deletes_nothing();
        await Score_goes_through_the_sdk_as_numeric_and_categorical();
        await Score_with_observation_id_puts_it_in_the_request();
        await GetDatasetId_returns_the_sdk_dataset_id_and_null_on_404();
    }

    private static async Task DeleteTracesOlderThan_pages_by_cursor_and_deletes_distinct_ids_once()
    {
        var handler = new FakeHandler(
            """{"data":[{"id":"o1","traceId":"t1"},{"id":"o2","traceId":"t1"},{"id":"o3","traceId":"t2"}],"meta":{"cursor":"c2"}}""",
            """{"data":[{"id":"o4","traceId":"t2"},{"id":"o5","traceId":"t3"}],"meta":{}}""");
        var sdk = Substitute.For<ILangfuseClient>();

        var deleted = await Api(handler, sdk).DeleteTracesOlderThanAsync(DateTimeOffset.UtcNow, CancellationToken.None);

        deleted.Should().Be(3);
        await sdk.Received(1).DeleteTraceManyAsync(
            Arg.Is<DeleteTraceManyRequest>(r => r.TraceIds.SequenceEqual(new[] { "t1", "t2", "t3" })), Arg.Any<CancellationToken>());
        handler.Calls.Should().HaveCount(2);
        handler.Calls[0].Path.Should().Contain("v2/observations").And.Contain("toStartTime=").And.NotContain("cursor=");
        handler.Calls[1].Path.Should().Contain("cursor=c2");
    }

    private static async Task DeleteTracesOlderThan_with_no_observations_deletes_nothing()
    {
        var handler = new FakeHandler("""{"data":[],"meta":{}}""");
        var sdk = Substitute.For<ILangfuseClient>();

        var deleted = await Api(handler, sdk).DeleteTracesOlderThanAsync(DateTimeOffset.UtcNow, CancellationToken.None);

        deleted.Should().Be(0);
        await sdk.DidNotReceive().DeleteTraceManyAsync(Arg.Any<DeleteTraceManyRequest>(), Arg.Any<CancellationToken>());
    }

    private static async Task Score_goes_through_the_sdk_as_numeric_and_categorical()
    {
        var sdk = Substitute.For<ILangfuseClient>();
        var api = Api(new FakeHandler(), sdk);

        await api.ScoreAsync("tr", "passed", 1, CancellationToken.None);
        await api.ScoreAsync("tr", "outcome", "ok", CancellationToken.None);

        await sdk.Received(1).CreateScoreAsync(Arg.Is<ScoreCreateRequest>(r => r.DataType == ScoreDataType.Numeric && r.TraceId == "tr"), Arg.Any<CancellationToken>());
        await sdk.Received(1).CreateScoreAsync(Arg.Is<ScoreCreateRequest>(r => r.DataType == ScoreDataType.Categorical && (string)r.Value == "ok"), Arg.Any<CancellationToken>());
    }

    private static async Task Score_with_observation_id_puts_it_in_the_request()
    {
        var sdk = Substitute.For<ILangfuseClient>();
        var api = Api(new FakeHandler(), sdk);

        await api.ScoreAsync("tr", "passed", 1, CancellationToken.None, "obs1");
        await api.ScoreAsync("tr", "outcome", "ok", CancellationToken.None, "obs1");
        await api.ScoreAsync("tr", "other", 0, CancellationToken.None);

        await sdk.Received(2).CreateScoreAsync(Arg.Is<ScoreCreateRequest>(r => r.ObservationId == "obs1"), Arg.Any<CancellationToken>());
        await sdk.Received(1).CreateScoreAsync(Arg.Is<ScoreCreateRequest>(r => r.Name == "other" && r.ObservationId == null), Arg.Any<CancellationToken>());
    }

    private static async Task GetDatasetId_returns_the_sdk_dataset_id_and_null_on_404()
    {
        var sdk = Substitute.For<ILangfuseClient>();
        sdk.GetDatasetAsync("known", Arg.Any<CancellationToken>()).Returns(new DatasetModel { Id = "d-1", Name = "known" });
        sdk.GetDatasetAsync("missing", Arg.Any<CancellationToken>())
            .Returns<DatasetModel>(_ => throw new LangfuseApiException(404, "{}", "not found"));
        sdk.GetDatasetAsync("broken", Arg.Any<CancellationToken>())
            .Returns<DatasetModel>(_ => throw new LangfuseApiException(500, "{}", "boom"));
        var api = Api(new FakeHandler(), sdk);

        (await api.GetDatasetIdAsync("known", CancellationToken.None)).Should().Be("d-1");
        (await api.GetDatasetIdAsync("missing", CancellationToken.None)).Should().BeNull();
        await api.Invoking(a => a.GetDatasetIdAsync("broken", CancellationToken.None)).Should().ThrowAsync<LangfuseApiException>();
    }
}
