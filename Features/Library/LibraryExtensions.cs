using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.Library;

public static class LibraryExtensions
{
    public const string CacheName = "library";

    /// <summary>The book library over a one-hour FusionCache named <c>library</c>. Failures and nulls are not cached.</summary>
    public static IServiceCollection AddBookLibrary(this IServiceCollection services)
    {
        services.AddFusionCache(CacheName)
            .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromHours(1));
        services.AddScoped<IBookLibrary>(sp => ActivatorUtilities.CreateInstance<BookLibrary>(
            sp, sp.GetRequiredService<IFusionCacheProvider>().GetCache(CacheName)));
        services.AddSingleton<IReadingPositionRepository, ReadingPositionRepository>();
        services.AddSingleton<LibraryListInvalidator>();
        // The tracker drops this list too whenever a book record is created or deleted.
        services.AddSingleton<IBookListInvalidator>(sp => sp.GetRequiredService<LibraryListInvalidator>());
        services.AddHostedService<LibraryListInvalidatorStarter>();
        return services;
    }
}