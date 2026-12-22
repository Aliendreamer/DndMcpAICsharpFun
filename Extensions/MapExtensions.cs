using DndMcpAICsharpFun.Features.Maps;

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
        return services;
    }
}
