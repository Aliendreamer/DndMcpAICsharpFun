using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Infrastructure.Chat;

using Microsoft.Extensions.Configuration;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class ChatModelOptionsTests
{
    private static IConfiguration Config(params (string Key, string Value)[] pairs) =>
        new ConfigurationBuilder().AddInMemoryCollection(pairs.ToDictionary(p => p.Key, p => (string?)p.Value)).Build();

    [Fact]
    public void Without_the_section_the_Ollama_keys_decide_and_the_provider_is_Ollama()
    {
        var o = ChatModelOptions.FromConfiguration(Config(
            ("Ollama:BaseUrl", "http://ollama:11434"), ("Ollama:ChatModel", "ministral-3-text:8b"), ("Ollama:ChatContextTokens", "12288")));

        o.Provider.Should().Be(ChatProvider.Ollama);
        o.BaseUrl.Should().Be("http://ollama:11434");
        o.Model.Should().Be("ministral-3-text:8b");
        o.ContextTokens.Should().Be(12288);
        o.ApiKey.Should().BeNull();
        new ChatModelOptionsValidator().Validate(null, o).Succeeded.Should().BeTrue();
    }

    [Fact]
    public void The_ChatModel_section_wins_and_the_provider_is_parsed_case_insensitively()
    {
        var o = ChatModelOptions.FromConfiguration(Config(
            ("Ollama:BaseUrl", "http://ollama:11434"), ("Ollama:ChatModel", "qwen3:8b"),
            ("ChatModel:Provider", "openai"), ("ChatModel:BaseUrl", "http://strata:8080"),
            ("ChatModel:Model", "qwen4-35b-a3b"), ("ChatModel:ApiKey", "k"), ("ChatModel:ContextTokens", "65536")));

        o.Provider.Should().Be(ChatProvider.OpenAI);
        o.BaseUrl.Should().Be("http://strata:8080");
        o.Model.Should().Be("qwen4-35b-a3b");
        o.ApiKey.Should().Be("k");
        o.ContextTokens.Should().Be(65536);
    }

    [Fact]
    public void Empty_section_values_fall_back_to_the_Ollama_keys()
    {
        var o = ChatModelOptions.FromConfiguration(Config(
            ("Ollama:ChatModel", "qwen3:8b"), ("ChatModel:Model", ""), ("ChatModel:Provider", "")));

        o.Provider.Should().Be(ChatProvider.Ollama);
        o.Model.Should().Be("qwen3:8b");
    }

    [Fact]
    public void An_unknown_provider_fails_validation()
    {
        using var _ = new AssertionScope();
        foreach (var provider in new[] { "Strata", "42" })
        {
            var o = ChatModelOptions.FromConfiguration(Config(("ChatModel:Provider", provider)));

            var result = new ChatModelOptionsValidator().Validate(null, o);

            result.Failed.Should().BeTrue(provider);
            result.FailureMessage.Should().Contain("ChatModel:Provider", provider).And.Contain("OpenAI", provider);
        }
    }

    [Fact]
    public void Reasoning_effort_must_be_a_known_level_or_empty()
    {
        using var _ = new AssertionScope();
        foreach (var (effort, ok) in new[] { ("none", true), ("HIGH", true), ("xhigh", true), ("", true), ("max", false) })
        {
            var o = ChatModelOptions.FromConfiguration(Config(("ChatModel:ReasoningEffort", effort)));

            var result = new ChatModelOptionsValidator().Validate(null, o);

            result.Succeeded.Should().Be(ok, $"effort '{effort}'");
            if (!ok) result.FailureMessage.Should().Contain("ReasoningEffort").And.Contain("xhigh");
        }
    }
}
