using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Infrastructure.Ollama;

using FluentAssertions;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

public sealed class ChatTimeoutDefaultsTests
{
    [Fact]
    public void ChatAndMcpTimeoutDefaults_AreWellAbove100Seconds()
    {
        new OllamaOptions().ChatTimeoutSeconds.Should().BeGreaterThan(100);
        new McpClientOptions().TimeoutSeconds.Should().BeGreaterThan(100);
    }
}
