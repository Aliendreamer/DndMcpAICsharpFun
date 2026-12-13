namespace DndMcpAICsharpFun.Features.Bastions;

internal static class BastionServiceCollectionExtensions
{
    internal static IServiceCollection AddBastions(this IServiceCollection services)
    {
        services.AddSingleton<BastionRepository>();
        return services;
    }
}
