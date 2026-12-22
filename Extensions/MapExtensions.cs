using DndMcpAICsharpFun.Features.Maps;

namespace DndMcpAICsharpFun.Extensions;

public static class MapExtensions
{
    /// <summary>Campaign maps: their rows, reading pictures and keeping them in the store of <c>MapStorage</c>.</summary>
    public static IServiceCollection AddDndMaps(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<MapStorageOptions>().Bind(config.GetSection(MapStorageOptions.Section));
        services.AddSingleton<MapImages>();
        services.AddSingleton<IMapImageStore, S3MapImageStore>();
        services.AddSingleton<MapRepository>();
        return services;
    }
}
