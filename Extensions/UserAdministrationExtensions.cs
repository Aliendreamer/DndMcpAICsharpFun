using DndMcpAICsharpFun.Features.Auth.Admin;

namespace DndMcpAICsharpFun.Extensions;

internal static class UserAdministrationExtensions
{
    /// <summary>User administration (Admin ▸ Users). The purge service and worker are added here too.</summary>
    public static IServiceCollection AddUserAdministration(this IServiceCollection services)
    {
        services.AddSingleton<UserCampaignLookup>();
        services.AddScoped<UserAdminService>();
        services.AddSingleton<UserPurgeService>();
        services.AddHostedService(sp => ActivatorUtilities.CreateInstance<UserPurgeWorker>(sp));
        return services;
    }
}