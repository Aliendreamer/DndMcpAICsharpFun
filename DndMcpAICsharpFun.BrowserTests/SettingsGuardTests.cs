using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Microsoft.Extensions.Configuration;

namespace DndMcpAICsharpFun.BrowserTests;

public sealed class SettingsGuardTests
{
    [Fact]
    public void A_setting_that_points_outside_the_run_is_refused_by_name()
    {
        using var _ = new AssertionScope();
        foreach (var (key, value) in new[]
        {
            ("Postgres:Host", "postgres"), ("Qdrant:Host", "qdrant"), ("Ollama:BaseUrl", "http://ollama:11434"),
            ("McpClient:Url", "http://localhost:5101/mcp"), ("Kestrel:Endpoints:Http:Url", "http://+:5101"),
        })
        {
            var act = () => Check(key, value);
            act.Should().Throw<InvalidOperationException>($"{key} = {value}").WithMessage($"*{key}*");
        }

        var own = () => Check("Postgres:Host", "172.17.0.9");
        own.Should().NotThrow("a container of the run is allowed");
    }

    private static void Check(string key, string value) => SettingsGuard.Check(
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { [key] = value }).Build(),
        ["172.17.0.9"]);
}