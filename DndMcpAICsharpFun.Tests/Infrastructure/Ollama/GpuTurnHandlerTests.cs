using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Ollama;

namespace DndMcpAICsharpFun.Tests.Infrastructure.Ollama;

public sealed class GpuTurnHandlerTests
{
    private static readonly TimeSpan Soon = TimeSpan.FromSeconds(5);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed class Fake(Func<CancellationToken, Task<HttpResponseMessage>>? respond = null) : HttpMessageHandler
    {
        private int _calls;
        public int Calls => _calls;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Interlocked.Increment(ref _calls);
            return respond?.Invoke(ct) ?? Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }

    private static HttpMessageInvoker Invoker(GpuTurn turn, Fake fake) => new(new GpuTurnHandler(turn) { InnerHandler = fake });

    private static Task<HttpResponseMessage> Send(HttpMessageInvoker invoker, string url) =>
        invoker.SendAsync(new HttpRequestMessage(HttpMethod.Post, url), Ct);

    [Theory]
    [InlineData("http://ollama:11434/api/chat", true)]
    [InlineData("http://ollama:11434/api/generate", true)]
    [InlineData("http://ollama:11434/api/embed", true)]
    [InlineData("http://ollama:11434/api/embeddings", true)]
    [InlineData("http://ollama:11434/v1/chat/completions", true)]
    [InlineData("http://host/ollama/api/chat", true)]
    [InlineData("http://host/ollama/v1/embeddings", true)]
    [InlineData("http://ollama:11434/api/tags", false)]
    [InlineData("http://ollama:11434/api/ps", false)]
    [InlineData("http://ollama:11434/api/version", false)]
    [InlineData("http://ollama:11434/api/chatter", false)]
    [InlineData("http://ollama:11434/xapi/chat", false)]
    [InlineData("http://ollama:11434/api/tags?next=/api/chat", false)]
    public async Task Only_paths_that_load_a_model_wait(string url, bool waits)
    {
        var turn = new GpuTurn();
        var drawing = await turn.CloseAsync(Ct);
        var fake = new Fake();
        using var invoker = Invoker(turn, fake);

        var sending = Send(invoker, url);

        sending.IsCompleted.Should().Be(!waits);
        fake.Calls.Should().Be(waits ? 0 : 1);
        drawing.Dispose();
        (await sending.WaitAsync(Soon, Ct)).Dispose();
        fake.Calls.Should().Be(1);
    }

    [Fact]
    public async Task The_turn_is_held_until_the_response_is_there_and_no_longer()
    {
        var turn = new GpuTurn();
        var headers = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var fake = new Fake(_ => headers.Task);
        using var invoker = Invoker(turn, fake);
        var sending = Send(invoker, "http://ollama/api/chat");

        var closing = turn.CloseAsync(Ct);
        closing.IsCompleted.Should().BeFalse();

        headers.SetResult(new HttpResponseMessage(HttpStatusCode.OK));
        using var response = await sending.WaitAsync(Soon, Ct);
        (await closing.WaitAsync(Soon, Ct)).Dispose();
    }

    [Fact]
    public async Task A_failed_request_gives_the_turn_back()
    {
        var turn = new GpuTurn();
        var fake = new Fake(_ => throw new HttpRequestException("refused"));
        using var invoker = Invoker(turn, fake);

        await FluentActions.Awaiting(() => Send(invoker, "http://ollama/api/chat")).Should().ThrowAsync<HttpRequestException>();

        (await turn.CloseAsync(Ct).WaitAsync(Soon, Ct)).Dispose();
    }
}
