using DndMcpAICsharpFun.CompanionUI.Auth;

using Microsoft.AspNetCore.Components.Authorization;

namespace DndMcpAICsharpFun.Extensions;

internal static class BlazorExtensions
{
    internal static IServiceCollection AddDndBlazor(this IServiceCollection services)
    {
        services.AddRazorComponents()
            .AddInteractiveServerComponents();
        // Root-level Task<AuthenticationState> so interactive pages (their own render root) can take it as a [CascadingParameter].
        services.AddCascadingAuthenticationState();
        // Open circuits re-check once a minute that the user is still Active (disabled/deleted users are signed out).
        services.AddScoped<AuthenticationStateProvider, UserStatusRevalidatingStateProvider>();
        return services;
    }
}