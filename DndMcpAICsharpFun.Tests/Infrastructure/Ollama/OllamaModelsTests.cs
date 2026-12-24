using System.Net;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Ollama;

using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Infrastructure.Ollama;

public sealed class OllamaModelsTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Answers each <c>/api/ps</c> with the next list of names; the last list repeats.</summary>
    private sealed class FakeOllama(params string[][] loaded) : HttpMessageHandler, IHttpClientFactory
    {
        public List<string> Requests { get; } = [];
        public List<string> ClientNames { get; } = [];
        private int _ps;

        public HttpClient CreateClient(string name)
        {
            ClientNames.Add(name);
            return new HttpClient(this, disposeHandler: false) { BaseAddress = new Uri("http://ollama/prefix/") };
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path == "/prefix/api/ps")
            {
                Requests.Add("ps");
                var names = loaded[Math.Min(_ps++, loaded.Length - 1)];
                return Json(JsonSerializer.Serialize(new { models = names.Select(n => new { name = n, model = n }) }));
            }

            path.Should().Be("/prefix/api/generate");
            using var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(ct));
            body.RootElement.GetProperty("keep_alive").GetInt32().Should().Be(0);
            body.RootElement.EnumerateObject().Should().HaveCount(2);
            Requests.Add("unload " + body.RootElement.GetProperty("model").GetString());
            return Json("{\"done\":true}");
        }

        private static HttpResponseMessage Json(string json) => new(HttpStatusCode.OK) { Content = new StringContent(json) };
    }

    private static async Task Run(Task task, FakeTimeProvider clock)
    {
        for (var i = 0; i < 100 && !task.IsCompleted; i++)
        {
            clock.Advance(TimeSpan.FromMilliseconds(500));
            await Task.Delay(1, Ct);
        }
        await task.WaitAsync(TimeSpan.FromSeconds(5), Ct);
    }

    [Fact]
    public async Task Unloading_asks_until_no_model_is_loaded_and_stops_when_cancelled()
    {
        await Unloading_repeats_until_none_is_loaded();
        await With_nothing_loaded_it_asks_once_and_is_done();
        await It_waits_half_a_second_before_asking_again_and_stops_when_cancelled();
    }

    private static async Task Unloading_repeats_until_none_is_loaded()
    {
        var ollama = new FakeOllama(["qwen3:8b", "mxbai-embed-large"], ["qwen3:8b"], []);
        var clock = new FakeTimeProvider();

        await Run(new OllamaModels(ollama, clock).UnloadAllAsync(Ct), clock);

        ollama.Requests.Should().Equal("ps", "unload qwen3:8b", "unload mxbai-embed-large", "ps", "unload qwen3:8b", "ps");
        ollama.ClientNames.Should().OnlyContain(n => n == OllamaModels.ClientName);
    }

    private static async Task With_nothing_loaded_it_asks_once_and_is_done()
    {
        var ollama = new FakeOllama([[]]);

        await new OllamaModels(ollama, new FakeTimeProvider()).UnloadAllAsync(Ct).WaitAsync(TimeSpan.FromSeconds(5), Ct);

        ollama.Requests.Should().Equal("ps");
    }

    private static async Task It_waits_half_a_second_before_asking_again_and_stops_when_cancelled()
    {
        var ollama = new FakeOllama(["qwen3:8b"]);
        var clock = new FakeTimeProvider();
        using var cancel = new CancellationTokenSource();

        var unloading = new OllamaModels(ollama, clock).UnloadAllAsync(cancel.Token);
        clock.Advance(TimeSpan.FromMilliseconds(499));

        unloading.IsCompleted.Should().BeFalse();
        ollama.Requests.Should().Equal("ps", "unload qwen3:8b");

        await cancel.CancelAsync();
        await FluentActions.Awaiting(() => unloading.WaitAsync(TimeSpan.FromSeconds(5), Ct))
            .Should().ThrowAsync<OperationCanceledException>();
    }
}
