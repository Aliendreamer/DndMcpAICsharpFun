using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Admin.Maintenance;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Extensions;

internal static class BookAdministrationExtensions
{
    /// <summary>Book administration (Admin ▸ Books): the live job tracker. The admin service is added here too.</summary>
    public static IServiceCollection AddBookAdministration(this IServiceCollection services)
    {
        services.AddSingleton<BookJobTracker>();
        services.AddSingleton<MaintenanceGate>();
        services.AddSingleton<MaintenanceService>();
        services.AddFusionCache(BookAdminService.CacheName)
            .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromHours(1));
        services.AddSingleton<BookListCache>(sp => new BookListCache(
            sp.GetRequiredService<IFusionCacheProvider>().GetCache(BookAdminService.CacheName),
            sp.GetRequiredService<BookJobTracker>()));
        services.AddSingleton<IBookListInvalidator>(sp => sp.GetRequiredService<BookListCache>());
        services.AddScoped<BookAdminService>(sp => ActivatorUtilities.CreateInstance<BookAdminService>(
            sp, sp.GetRequiredService<IFusionCacheProvider>().GetCache(BookAdminService.CacheName)));
        return services;
    }
}