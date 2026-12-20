using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using Microsoft.Extensions.DependencyInjection;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.CharacterAdvice;

internal static class CharacterAdviceServiceCollectionExtensions
{
    internal static IServiceCollection AddCharacterAdvice(this IServiceCollection services)
    {
        // The option listings (every subclass, feat and spell list) are read once an hour; a book change drops them.
        services.AddFusionCache(EntityOptionProvider.CacheName)
            .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromHours(1));
        services.AddSingleton<LevelUpOptionsInvalidator>();
        services.AddSingleton<IBookListInvalidator>(sp => sp.GetRequiredService<LevelUpOptionsInvalidator>());
        services.AddHostedService<LevelUpOptionsInvalidatorStarter>();
        services.AddScoped<LevelUpPlanner>();
        services.AddScoped(sp => ActivatorUtilities.CreateInstance<EntityOptionProvider>(
            sp, sp.GetRequiredService<IFusionCacheProvider>().GetCache(EntityOptionProvider.CacheName)));
        services.AddScoped<LevelUpAdviceService>();
        services.AddScoped<BuildRecommenderService>();
        services.AddScoped<BuildCritiqueService>();
        return services;
    }
}
