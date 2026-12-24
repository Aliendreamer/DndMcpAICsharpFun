using DndMcpAICsharpFun.Infrastructure.Ollama;

using Microsoft.Extensions.Diagnostics.HealthChecks;

using OllamaSharp;
using OllamaSharp.Models;

namespace DndMcpAICsharpFun.Tests.Ollama;

public sealed class OllamaHealthCheckTests
{
    private static OllamaHealthCheck BuildSut(IOllamaApiClient client)
        => new(client);

    [Fact]
    public async Task CheckHealthAsync_is_healthy_when_the_models_can_be_listed_and_degraded_when_not()
    {
        var client = Substitute.For<IOllamaApiClient>();
        client.ListLocalModelsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IEnumerable<Model>>(Array.Empty<Model>()));

        var healthy = await BuildSut(client).CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

        Assert.Equal(HealthStatus.Healthy, healthy.Status);

        var thrownException = new Exception("unreachable");
        client.ListLocalModelsAsync(Arg.Any<CancellationToken>())
            .Returns<Task<IEnumerable<Model>>>(_ => throw thrownException);

        var result = await BuildSut(client).CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

        Assert.Equal(HealthStatus.Degraded, result.Status);
        Assert.Contains("Ollama is unreachable", result.Description);
        Assert.Same(thrownException, result.Exception);
    }
}
