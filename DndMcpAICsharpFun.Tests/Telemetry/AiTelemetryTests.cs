using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Text;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Infrastructure;

using FluentAssertions;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using OpenTelemetry.Trace;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Telemetry;

public sealed class AiTelemetryTests
{
    /// <summary>First reply asks for the "roll_dice" tool, the second answers; both report token counts.</summary>
    private sealed class ToolThenAnswerHandler : HttpMessageHandler
    {
        private int _calls;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = _calls++ == 0
                ? """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"","tool_calls":[{"function":{"name":"roll_dice","arguments":{"sides":20}}}]},"done":true,"prompt_eval_count":11,"eval_count":7}"""
                : """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"You rolled 17."},"done":true,"prompt_eval_count":13,"eval_count":5}""";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body + "\n", Encoding.UTF8, "application/x-ndjson"),
            });
        }
    }

    private static async Task<List<Activity>> RunTurnAsync(bool sensitive)
    {
        var started = new List<Activity>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == AiTelemetry.SourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = a => { lock (started) started.Add(a); },
        };
        ActivitySource.AddActivityListener(listener);

        using var http = new HttpClient(new ToolThenAnswerHandler()) { BaseAddress = new Uri("http://ollama.test") };
        var client = ChatExtensions.BuildChatClient(http, "m", 8192, aiSensitiveData: sensitive);
        var tool = AIFunctionFactory.Create((int sides) => 17, "roll_dice");

        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "secret player prompt about dragons")],
            new ChatOptions { Tools = [tool] });
        return started;
    }

    private static string AllTagsAndEvents(IEnumerable<Activity> activities) =>
        string.Join("|", activities.SelectMany(a =>
            a.TagObjects.Select(t => $"{t.Key}={t.Value}")
                .Concat(a.Events.SelectMany(e => e.Tags.Select(t => $"{t.Key}={t.Value}")))));

    [Fact]
    public async Task Chat_turn_with_tool_call_emits_chat_span_with_child_tool_span()
    {
        var spans = await RunTurnAsync(sensitive: false);

        var chat = spans.Where(a => a.OperationName.StartsWith("chat")).ToList();
        chat.Should().NotBeEmpty("every model call is a span");
        chat[0].GetTagItem("gen_ai.request.model").Should().Be("m");
        chat.SelectMany(a => a.TagObjects).Select(t => t.Key).Should()
            .Contain("gen_ai.usage.input_tokens").And.Contain("gen_ai.usage.output_tokens");

        var tool = spans.Single(a => a.OperationName.Contains("roll_dice"));
        tool.Source.Name.Should().Be(AiTelemetry.SourceName);
        tool.ParentId.Should().NotBeNull("the tool span hangs under the function-invocation turn");
    }

    [Fact]
    public async Task Prompt_text_is_not_recorded_by_default()
    {
        var spans = await RunTurnAsync(sensitive: false);
        AllTagsAndEvents(spans).Should().NotContain("secret player prompt");
    }

    [Fact]
    public async Task Prompt_text_is_recorded_when_AiSensitiveData_is_on()
    {
        var spans = await RunTurnAsync(sensitive: true);
        AllTagsAndEvents(spans).Should().Contain("secret player prompt");
    }

    private static ServiceProvider Observability(Dictionary<string, string?> values)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddObservability(config);
        return services.BuildServiceProvider();
    }

    private static bool GraphContains(object? root, string typeName)
    {
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var stack = new Stack<(object, int)>();
        if (root is not null) stack.Push((root, 0));
        while (stack.Count > 0)
        {
            var (o, depth) = stack.Pop();
            if (!seen.Add(o)) continue;
            if (o.GetType().Name == typeName) return true;
            if (depth > 6 || o.GetType().Namespace?.StartsWith("OpenTelemetry") != true) continue;
            for (var t = o.GetType(); t is not null; t = t.BaseType)
                foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    if (!f.FieldType.IsValueType && f.GetValue(o) is { } v) stack.Push((v, depth + 1));
        }
        return false;
    }

    [Fact]
    public void Otlp_exporter_registered_only_when_endpoint_set()
    {
        using var without = Observability(new() { ["OpenTelemetry:Enabled"] = "true" });
        using var with = Observability(new()
        {
            ["OpenTelemetry:Enabled"] = "true",
            ["OpenTelemetry:OtlpEndpoint"] = "http://localhost:4317",
        });

        GraphContains(without.GetRequiredService<TracerProvider>(), "OtlpTraceExporter").Should().BeFalse();
        GraphContains(with.GetRequiredService<TracerProvider>(), "OtlpTraceExporter").Should().BeTrue();
    }

    [Fact]
    public void Telemetry_disabled_registers_no_tracer()
    {
        using var sp = Observability(new() { ["OpenTelemetry:Enabled"] = "false" });
        sp.GetService<TracerProvider>().Should().BeNull();
    }
}
