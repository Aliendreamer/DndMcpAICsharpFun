using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DndMcpAICsharpFun.Features.Live;

public static class LiveServiceCollectionExtensions
{
    public const string HubPath = "/hubs/live";

    public static IServiceCollection AddLiveUpdates(this IServiceCollection services)
    {
        services.AddSignalR(o => o.AddFilter<LiveHubFilter>());
        services.AddSingleton<LiveHubFilter>();
        services.AddSingleton<LiveConnections>();
        services.TryAddSingleton<ILiveAccessCheck, CampaignAccessCheck>();
        services.AddSingleton<LiveAnnouncer>();
        services.AddSingleton<ILiveAnnouncer>(sp => sp.GetRequiredService<LiveAnnouncer>());
        services.AddSingleton<CampaignPresence>();
        services.AddSingleton<LiveWorker>();
        services.AddHostedService(sp => sp.GetRequiredService<LiveWorker>());
        return services;
    }

    /// <summary>The hub itself. Signed-in users only; the guard middleware answers 401 and 403 before this is reached.</summary>
    public static IEndpointRouteBuilder MapLiveUpdates(this IEndpointRouteBuilder app)
    {
        // The guard answers 401 first for a visitor who is not signed in (no redirect to a login page).
        app.MapHub<LiveHub>(HubPath, o => o.CloseOnAuthenticationExpiration = true).RequireAuthorization();
        return app;
    }

    public static IApplicationBuilder UseLiveHubGuard(this IApplicationBuilder app) =>
        app.UseMiddleware<LiveHubGuardMiddleware>();
}
