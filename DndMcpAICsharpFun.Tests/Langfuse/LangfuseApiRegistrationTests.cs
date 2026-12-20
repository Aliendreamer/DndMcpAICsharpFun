using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
        using var sp = Build(new() { ["Langfuse:PublicKey"] = "pk", ["Langfuse:SecretKey"] = "sk", ["Langfuse:ApiUrl"] = "http://langfuse-web:3000" });
        sp.GetRequiredService<ILangfuseApi>().Should().BeOfType<LangfuseApi>();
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
}
