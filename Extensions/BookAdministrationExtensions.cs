using DndMcpAICsharpFun.Features.Admin.Books;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Extensions;

internal static class BookAdministrationExtensions
{
    /// <summary>Book administration (Admin ▸ Books): the live job tracker. The admin service is added here too.</summary>
    public static IServiceCollection AddBookAdministration(this IServiceCollection services)
    {
        services.AddSingleton<BookJobTracker>();
        services.AddFusionCache(BookAdminService.CacheName)
            .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromHours(1));
        services.AddScoped<BookAdminService>(sp => ActivatorUtilities.CreateInstance<BookAdminService>(
            sp, sp.GetRequiredService<IFusionCacheProvider>().GetCache(BookAdminService.CacheName)));
        return services;
    }
}