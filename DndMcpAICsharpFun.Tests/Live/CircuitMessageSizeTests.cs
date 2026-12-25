using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Live;

using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>A text box sends its whole value in one circuit message, so the circuit must take the largest text field.</summary>
public sealed class CircuitMessageSizeTests
{
    // The default SignalR limit, which our own hub keeps.
    private const long DefaultLimit = 32 * 1024;

    private static long? LimitOf(IServiceProvider services, Type hub)
    {
        var options = typeof(IOptions<>).MakeGenericType(typeof(HubOptions<>).MakeGenericType(hub));
        var value = options.GetProperty("Value")!.GetValue(services.GetRequiredService(options));
        return ((HubOptions)value!).MaximumReceiveMessageSize;
    }

    [Fact]
    public void The_circuit_takes_the_largest_text_field_and_our_own_hub_is_unchanged()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDndBlazor();
        services.AddLiveUpdates();
        using var provider = services.BuildServiceProvider();
        var circuitHub = typeof(CircuitOptions).Assembly.GetType("Microsoft.AspNetCore.Components.Server.ComponentHub", throwOnError: true)!;

        // 6 bytes a character at worst, plus the envelope of the change event.
        LimitOf(provider, circuitHub).Should().BeGreaterThan(6 * StoryPlanner.TextMax + 8 * 1024);
        // Our hub sets nothing of its own, so it runs on the shared options, which keep the default.
        LimitOf(provider, typeof(LiveHub)).Should().BeNull();
        provider.GetRequiredService<IOptions<HubOptions>>().Value.MaximumReceiveMessageSize.Should().Be(DefaultLimit);
    }
}