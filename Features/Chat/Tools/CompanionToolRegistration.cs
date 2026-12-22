namespace DndMcpAICsharpFun.Features.Chat.Tools;

public static class CompanionToolRegistration
{
    /// <summary>The companion tools. The services they use are registered by their own features.</summary>
    public static IServiceCollection AddCompanionTools(this IServiceCollection services)
    {
        services.AddScoped<ToolEditions>();
        services.AddScoped<CharacterFeatureTool>();
        services.AddScoped<MulticlassTool>();
        services.AddScoped<LevelUpTool>();
        services.AddScoped<BuildRecommendationTool>();
        services.AddScoped<BuildCritiqueTool>();
        services.AddScoped<RateEncounterTool>();
        services.AddScoped<BuildEncounterTool>();
        services.AddScoped<RulesTool>();
        services.AddScoped<SettingLoreTool>();
        services.AddScoped<DowntimeTool>();
        services.AddScoped<CraftingTool>();
        services.AddScoped<NpcTool>();
        services.AddScoped<NpcPartyTool>();
        services.AddScoped<SessionPrepTool>();
        return services;
    }
}
