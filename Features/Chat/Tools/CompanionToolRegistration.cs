namespace DndMcpAICsharpFun.Features.Chat.Tools;

public static class CompanionToolRegistration
{
    /// <summary>The companion tools. The services they use are registered by their own features.</summary>
    public static IServiceCollection AddCompanionTools(this IServiceCollection services)
    {
        services.AddScoped<ToolEditions>();

        // The model is offered the tools in this order, and picks partly by it: the recorded list pins it.
        services.AddScoped<ICompanionTool, CharacterFeatureTool>();
        services.AddScoped<ICompanionTool, MulticlassTool>();
        services.AddScoped<ICompanionTool, RateEncounterTool>();
        services.AddScoped<ICompanionTool, BuildEncounterTool>();
        services.AddScoped<ICompanionTool, LevelUpTool>();
        services.AddScoped<ICompanionTool, BuildRecommendationTool>();
        services.AddScoped<ICompanionTool, BuildCritiqueTool>();
        services.AddScoped<ICompanionTool, SettingLoreTool>();
        services.AddScoped<ICompanionTool, RulesTool>();
        services.AddScoped<ICompanionTool, DowntimeTool>();
        services.AddScoped<ICompanionTool, CraftingTool>();
        services.AddScoped<ICompanionTool, NpcTool>();
        services.AddScoped<ICompanionTool, NpcPartyTool>();
        services.AddScoped<ICompanionTool, SessionPrepTool>();
        return services;
    }
}
