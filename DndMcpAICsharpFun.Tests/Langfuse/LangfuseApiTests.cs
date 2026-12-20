using AwesomeAssertions;

using System.Net;
using System.Text;

using DndMcpAICsharpFun.Infrastructure.Langfuse;

namespace DndMcpAICsharpFun.Tests.Langfuse;

public class LangfuseApiTests
{
    private sealed class FakeHandler : HttpMessageHandler
    {
        public readonly List<(HttpMethod Method, string Path, string Body)> Calls = [];
        private readonly Queue<string> _pages = new([
            """{"data":[{"id":"t1"},{"id":"t2"}]}""",
            """{"data":[{"id":"t3"}]}""",
            """{"data":[]}""",
        ]);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(ct);
            Calls.Add((request.Method, request.RequestUri!.PathAndQuery, body));
            var json = request.Method == HttpMethod.Get ? _pages.Dequeue() : "{}";
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
        }
    }

    [Fact]
    public async Task DeleteTracesOlderThan_pages_until_none_left()
    {
        var handler = new FakeHandler();
        var api = new LangfuseApi(new HttpClient(handler) { BaseAddress = new Uri("http://langfuse") });

        var deleted = await api.DeleteTracesOlderThanAsync(DateTimeOffset.UtcNow, CancellationToken.None);

        deleted.Should().Be(3);
        var deletes = handler.Calls.Where(c => c.Method == HttpMethod.Delete).ToList();
        deletes.Should().HaveCount(2);
        deletes[0].Body.Should().Contain("t1").And.Contain("t2");
        deletes[1].Body.Should().Contain("t3");
    }

    [Fact]
    public async Task Score_posts_numeric_and_categorical()
    {
        var handler = new FakeHandler();
        var api = new LangfuseApi(new HttpClient(handler) { BaseAddress = new Uri("http://langfuse") });

        await api.ScoreAsync("tr", "passed", 1, CancellationToken.None);
        await api.ScoreAsync("tr", "outcome", "ok", CancellationToken.None);

        handler.Calls[0].Body.Should().Contain("\"NUMERIC\"");
        handler.Calls[1].Body.Should().Contain("\"CATEGORICAL\"").And.Contain("\"ok\"");
    }
}
