using DndMcpAICsharpFun.CompanionUI.Auth;

using Microsoft.AspNetCore.Components.Authorization;

namespace DndMcpAICsharpFun.Extensions;

internal static class BlazorExtensions
{
    /// <summary>
    /// The largest message a page may send over its circuit. A text box sends its whole value at once, and a character can
    /// take 6 bytes as JSON, so this covers the largest text field (a pasted story, 50,000 characters).
    /// </summary>
    internal const long CircuitMaxMessageBytes = 384 * 1024;

    internal static IServiceCollection AddDndBlazor(this IServiceCollection services)
    {
        services.AddRazorComponents()
            .AddInteractiveServerComponents()
            // The Blazor circuit only; our own hubs keep their limits.
            .AddHubOptions(o => o.MaximumReceiveMessageSize = CircuitMaxMessageBytes);
        // Root-level Task<AuthenticationState> so interactive pages (their own render root) can take it as a [CascadingParameter].
        services.AddCascadingAuthenticationState();
        // Open circuits re-check once a minute that the user is still Active (disabled/deleted users are signed out).
        services.AddScoped<AuthenticationStateProvider, UserStatusRevalidatingStateProvider>();
        services.AddScoped<DndMcpAICsharpFun.CompanionUI.Live.ScratchTabMemory>();
        services.AddScoped<DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.IHeroPageSource,
            DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroPageSource>();
        // Circuit events skip the HTTP middleware, so each inbound activity re-establishes the database identity.
        services.AddScoped<Microsoft.AspNetCore.Components.Server.Circuits.CircuitHandler,
            DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionCircuitHandler>();
        return services;
    }
}