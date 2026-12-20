using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using zborek.Langfuse.Client;

namespace DndMcpAICsharpFun.Tests.Langfuse;

public class LangfuseApiRegistrationTests
{
    private static ServiceProvider Build(Dictionary<string, string?> values)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLangfuseApi(config);
        return services.BuildServiceProvider();
    }

    [Fact]
    public void Resolves_NoOp_when_keys_missing()
    {
        using var sp = Build(new() { ["Langfuse:PublicKey"] = "", ["Langfuse:SecretKey"] = "" });
        sp.GetRequiredService<ILangfuseApi>().Should().BeOfType<NoOpLangfuseApi>();
    }

    [Fact]
    public void Resolves_LangfuseApi_when_keys_set()
    {
        using var sp = Build(new() { ["Langfuse:Enabled"] = "true", ["Langfuse:PublicKey"] = "pk", ["Langfuse:SecretKey"] = "sk", ["Langfuse:ApiUrl"] = "http://langfuse-web:3000" });
        sp.GetRequiredService<ILangfuseApi>().Should().BeOfType<LangfuseApi>();
    }

    [Fact]
    public void Disabled_resolves_NoOp_and_no_worker_even_with_keys()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Langfuse:Enabled"] = "false", ["Langfuse:PublicKey"] = "pk", ["Langfuse:SecretKey"] = "sk", ["Langfuse:ApiUrl"] = "http://langfuse-web:3000",
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLangfuseApi(config);
        using var sp = services.BuildServiceProvider();
        sp.GetRequiredService<ILangfuseApi>().Should().BeOfType<NoOpLangfuseApi>();
        sp.GetServices<Microsoft.Extensions.Hosting.IHostedService>().Should().BeEmpty();
        sp.GetService<ILangfuseClient>().Should().BeNull();
    }

    [Fact]
    public void TraceUrl_builds_project_link()
    {
        var options = new LangfuseOptions { PublicUrl = "http://langfuse.pcc.localhost" };
        options.TraceUrl("abc").Should().Be("http://langfuse.pcc.localhost/project/devinfra/traces/abc");
    }

    [Fact]
    public void TraceUrl_null_when_public_url_empty()
    {
        new LangfuseOptions().TraceUrl("abc").Should().BeNull();
        new LangfuseOptions { PublicUrl = "http://x" }.TraceUrl(null).Should().BeNull();
    }

    [Fact]
    public void Keys_without_ApiUrl_resolve_NoOp()
    {
        using var sp = Build(new() { ["Langfuse:PublicKey"] = "pk", ["Langfuse:SecretKey"] = "sk" });
        sp.GetRequiredService<ILangfuseApi>().Should().BeOfType<NoOpLangfuseApi>();
        sp.GetService<ILangfuseClient>().Should().BeNull();
    }

    [Fact]
    public void Empty_keys_register_no_sdk_and_validate_on_build()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Langfuse:Enabled"] = "true", ["Langfuse:ApiUrl"] = "http://langfuse-web:3000" }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLangfuseApi(config);
        using var sp = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        sp.GetRequiredService<ILangfuseApi>().Should().BeOfType<NoOpLangfuseApi>();
        sp.GetService<ILangfuseClient>().Should().BeNull();
    }

    [Fact]
    public async Task Sdk_score_call_goes_to_api_public_scores_under_the_configured_host()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Langfuse:Enabled"] = "true",
            ["Langfuse:PublicKey"] = "pk",
            ["Langfuse:SecretKey"] = "sk",
            ["Langfuse:ApiUrl"] = "http://langfuse-web:3000",
        }).Build();
        var handler = new CapturingHandler();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLangfuseApi(config);
        services.ConfigureHttpClientDefaults(b => b.ConfigurePrimaryHttpMessageHandler(() => handler));
        using var sp = services.BuildServiceProvider();

        await sp.GetRequiredService<ILangfuseApi>().ScoreAsync("tr", "passed", 1, CancellationToken.None);

        handler.Uris.Should().Contain("http://langfuse-web:3000/api/public/scores");
        handler.Auth.Should().Be("Basic cGs6c2s=");
    }

    private sealed class CapturingHandler : HttpMessageHandler
    {
        public List<string> Uris { get; } = [];
        public string? Auth { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Uris.Add(request.RequestUri!.ToString());
            Auth = request.Headers.Authorization?.ToString();
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent("""{"successes":[],"errors":[]}""", System.Text.Encoding.UTF8, "application/json"),
            });
        }
    }
}
