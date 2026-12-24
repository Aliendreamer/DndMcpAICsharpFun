using System.Net;

using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Ollama;
using DndMcpAICsharpFun.Tests.Di;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Infrastructure.Ollama;

/// <summary>Which clients of the real container wait for the graphics card.</summary>
public sealed class GpuTurnWiringTests
{
    private static readonly TimeSpan Soon = TimeSpan.FromSeconds(5);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed class Fake : HttpMessageHandler
    {
        private int _calls;
        public int Calls => _calls;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Interlocked.Increment(ref _calls);
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }

    private static ServiceProvider Build(Fake fake, TimeProvider? clock = null, string? provider = null)
    {
        var config = new ConfigurationBuilder()
            .AddConfiguration(FullContainerScopeValidationTests.BuildMinimalConfig())
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["McpClient:Url"] = "http://localhost/mcp",
                ["ChatModel:Provider"] = provider,
            })
            .Build();
        var services = FullContainerScopeValidationTests.BuildServiceCollection(config);
        services.AddSingleton<IConfiguration>(config);
        if (clock is not null) services.AddSingleton(clock);
        services.ConfigureAll<HttpClientFactoryOptions>(o =>
            o.HttpMessageHandlerBuilderActions.Add(b => b.PrimaryHandler = fake));
        return services.BuildServiceProvider();
    }

    private static Task<HttpResponseMessage> Post(HttpClient client) =>
        client.PostAsync("http://localhost/api/chat", new StringContent("{}"), Ct);

    [Fact]
    public async Task Every_client_that_loads_a_model_waits_for_a_drawing_and_the_others_do_not()
    {
        await An_ollama_client_waits_while_a_drawing_has_the_card("ollama");
        await An_ollama_client_waits_while_a_drawing_has_the_card("ollama-ingest");
        await An_ollama_client_waits_while_a_drawing_has_the_card("ollama-chat");
        await The_chat_client_of_an_OpenAI_provider_does_not_wait();
        await The_client_that_unloads_the_models_does_not_wait();
        await A_wait_of_700_seconds_does_not_count_as_a_tries_timeout();
    }

    private static async Task An_ollama_client_waits_while_a_drawing_has_the_card(string clientName)
    {
        var fake = new Fake();
        using var sp = Build(fake);
        var drawing = await sp.GetRequiredService<GpuTurn>().CloseAsync(Ct);
        using var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient(clientName);

        var sending = Post(client);

        sending.IsCompleted.Should().BeFalse();
        fake.Calls.Should().Be(0);
        drawing.Dispose();
        (await sending.WaitAsync(Soon, Ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        fake.Calls.Should().Be(1);
    }

    private static async Task The_chat_client_of_an_OpenAI_provider_does_not_wait()
    {
        var fake = new Fake();
        using var sp = Build(fake, provider: "OpenAI");
        using var drawing = await sp.GetRequiredService<GpuTurn>().CloseAsync(Ct);
        using var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("ollama-chat");

        var response = await Post(client).WaitAsync(Soon, Ct);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static async Task The_client_that_unloads_the_models_does_not_wait()
    {
        var fake = new Fake();
        using var sp = Build(fake);
        using var drawing = await sp.GetRequiredService<GpuTurn>().CloseAsync(Ct);
        using var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient(OllamaModels.ClientName);

        var response = await client.PostAsync("api/generate", new StringContent("{}"), Ct).WaitAsync(Soon, Ct);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        client.BaseAddress!.Host.Should().Be("localhost");
        sp.GetRequiredService<IOllamaModels>().Should().BeOfType<OllamaModels>();
    }

    private static async Task A_wait_of_700_seconds_does_not_count_as_a_tries_timeout()
    {
        var fake = new Fake();
        var clock = new FakeTimeProvider();
        using var sp = Build(fake, clock);
        var drawing = await sp.GetRequiredService<GpuTurn>().CloseAsync(Ct);
        using var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("ollama-chat");
        var sending = Post(client);

        clock.Advance(TimeSpan.FromSeconds(700));
        drawing.Dispose();

        (await sending.WaitAsync(Soon, Ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        fake.Calls.Should().Be(1);
    }
}
