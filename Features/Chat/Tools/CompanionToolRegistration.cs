namespace DndMcpAICsharpFun.Features.Chat.Tools;

public static class CompanionToolRegistration
{
    /// <summary>The companion tools. The services they use are registered by their own features.</summary>
    public static IServiceCollection AddCompanionTools(this IServiceCollection services)
    {
        services.AddScoped<ToolEditions>();
        services.AddScoped<CraftingTool>();
        return services;
    }
}
