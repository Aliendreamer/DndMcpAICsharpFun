using DndMcpAICsharpFun.Features.Auth.Admin;

namespace DndMcpAICsharpFun.Extensions;

internal static class UserAdministrationExtensions
{
    /// <summary>User administration (Admin ▸ Users). The purge service and worker are added here too.</summary>
    public static IServiceCollection AddUserAdministration(this IServiceCollection services)
    {
        services.AddScoped<UserAdminService>();
        return services;
    }
}