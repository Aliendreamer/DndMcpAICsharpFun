using DndMcpAICsharpFun.Features.Admin.Books;

namespace DndMcpAICsharpFun.Extensions;

internal static class BookAdministrationExtensions
{
    /// <summary>Book administration (Admin ▸ Books): the live job tracker. The admin service is added here too.</summary>
    public static IServiceCollection AddBookAdministration(this IServiceCollection services)
    {
        services.AddSingleton<BookJobTracker>();
        return services;
    }
}