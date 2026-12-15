using DndMcpAICsharpFun.Features.Auth.Admin;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Extensions;

internal static class UserAdministrationExtensions
{
    /// <summary>User administration (Admin ▸ Users). The purge service and worker are added here too.</summary>
    public static IServiceCollection AddUserAdministration(this IServiceCollection services)
    {
        // The admin-role member set shown on the Users tab, cached for a minute (evicted when a role changes).
        services.AddFusionCache(UserAdminService.CacheName)
            .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromMinutes(1));
        services.AddSingleton<UserCampaignLookup>();
        services.AddScoped<UserAdminService>(sp => ActivatorUtilities.CreateInstance<UserAdminService>(
            sp, sp.GetRequiredService<IFusionCacheProvider>().GetCache(UserAdminService.CacheName)));
        services.AddSingleton<UserPurgeService>();
        services.AddHostedService(sp => ActivatorUtilities.CreateInstance<UserPurgeWorker>(sp));
        return services;
    }
}