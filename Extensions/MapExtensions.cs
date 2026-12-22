using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Features.Maps.Generation;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Extensions;

public static class MapExtensions
{
    /// <summary>Campaign maps: their rows, their pictures in the store of <c>MapStorage</c>, and its cleanup.</summary>
    public static IServiceCollection AddDndMaps(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<MapStorageOptions>().Bind(config.GetSection(MapStorageOptions.Section));
        services.AddSingleton<MapImages>();
        services.AddSingleton<IMapImageStore, S3MapImageStore>();
        services.AddSingleton<MapRepository>();
        services.AddSingleton<IMapService, MapService>();
        services.AddHostedService<MapImageCleanupWorker>();
        services.AddDndMapGeneration(config);
        return services;
    }

    /// <summary>Maps drawn by the image server of <c>MapGeneration</c>; it shares the graphics card through <c>GpuTurn</c>.</summary>
    private static void AddDndMapGeneration(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<MapGenerationOptions>().Bind(config.GetSection(MapGenerationOptions.Section));
        // No resilience handler and nothing that reads bodies: a POST /prompt sent again would draw twice, and the
        // server's error texts can hold the description. The drawing's own token bounds every call.
        services.AddHttpClient(ComfyUiClient.ClientName).ConfigureHttpClient(static (sp, client) =>
        {
            client.Timeout = Timeout.InfiniteTimeSpan;
            client.BaseAddress = sp.GetRequiredService<IOptions<MapGenerationOptions>>().Value.Server;
        });
        services.AddSingleton<ComfyUiClient>();
        services.AddSingleton<IMapGenerator>(static sp => ActivatorUtilities.CreateInstance<MapGenerator>(
            sp, (Func<bool>)(() => sp.GetRequiredService<EvalRunService>().IsRunning)));
    }
}
