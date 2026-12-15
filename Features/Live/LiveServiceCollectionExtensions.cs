using Microsoft.AspNetCore.SignalR;

namespace DndMcpAICsharpFun.Features.Live;

public static class LiveServiceCollectionExtensions
{
    public const string HubPath = "/hubs/live";

    public static IServiceCollection AddLiveUpdates(this IServiceCollection services)
    {
        services.AddSignalR(o => o.AddFilter<LiveHubFilter>());
        services.AddSingleton<LiveHubFilter>();
        services.AddSingleton<LiveConnections>();
        services.AddSingleton<LiveAnnouncer>();
        services.AddSingleton<ILiveAnnouncer>(sp => sp.GetRequiredService<LiveAnnouncer>());
        services.AddSingleton<LiveWorker>();
        services.AddHostedService(sp => sp.GetRequiredService<LiveWorker>());
        return services;
    }

    /// <summary>The hub itself. Signed-in users only; the guard middleware answers 401 and 403 before this is reached.</summary>
    public static IEndpointRouteBuilder MapLiveUpdates(this IEndpointRouteBuilder app)
    {
        app.MapHub<LiveHub>(HubPath);
        return app;
    }

    public static IApplicationBuilder UseLiveHubGuard(this IApplicationBuilder app) =>
        app.UseMiddleware<LiveHubGuardMiddleware>();
}
