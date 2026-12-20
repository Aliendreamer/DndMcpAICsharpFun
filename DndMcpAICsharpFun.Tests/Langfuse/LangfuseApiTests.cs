using AwesomeAssertions;

using System.Net;
using System.Text;

using DndMcpAICsharpFun.Infrastructure.Langfuse;

using zborek.Langfuse.Client;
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
    public async Task DeleteTracesOlderThan_pages_until_none_left()
    {
        var handler = new FakeHandler("""{"data":[{"id":"t1"},{"id":"t2"}]}""", """{"data":[{"id":"t3"}]}""", """{"data":[]}""");
        var sdk = Substitute.For<ILangfuseClient>();

        var deleted = await Api(handler, sdk).DeleteTracesOlderThanAsync(DateTimeOffset.UtcNow, CancellationToken.None);

        deleted.Should().Be(3);
        await sdk.Received(2).DeleteTraceManyAsync(Arg.Any<DeleteTraceManyRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteTracesOlderThan_counts_a_repeated_page_once_and_ends()
    {
        var page = """{"data":[{"id":"t1"},{"id":"t2"}]}""";
        var handler = new FakeHandler(page, page);
        var sdk = Substitute.For<ILangfuseClient>();

        var deleted = await Api(handler, sdk).DeleteTracesOlderThanAsync(DateTimeOffset.UtcNow, CancellationToken.None);

        deleted.Should().Be(2);
        await sdk.Received(1).DeleteTraceManyAsync(Arg.Any<DeleteTraceManyRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Score_goes_through_the_sdk_as_numeric_and_categorical()
    {
        var sdk = Substitute.For<ILangfuseClient>();
        var api = Api(new FakeHandler(), sdk);

        await api.ScoreAsync("tr", "passed", 1, CancellationToken.None);
        await api.ScoreAsync("tr", "outcome", "ok", CancellationToken.None);

        await sdk.Received(1).CreateScoreAsync(Arg.Is<ScoreCreateRequest>(r => r.DataType == ScoreDataType.Numeric && r.TraceId == "tr"), Arg.Any<CancellationToken>());
        await sdk.Received(1).CreateScoreAsync(Arg.Is<ScoreCreateRequest>(r => r.DataType == ScoreDataType.Categorical && (string)r.Value == "ok"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LinkDatasetRunItem_posts_to_the_rest_api()
    {
        var handler = new FakeHandler();
        await Api(handler, Substitute.For<ILangfuseClient>()).LinkDatasetRunItemAsync("ds", "run", "item", "tr", CancellationToken.None);

        handler.Calls.Should().ContainSingle(c => c.Path == "/api/public/dataset-run-items" && c.Body.Contains("\"datasetItemId\":\"item\""));
    }
}
