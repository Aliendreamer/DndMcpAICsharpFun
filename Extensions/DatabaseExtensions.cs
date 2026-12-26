using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Infrastructure.Postgres;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Extensions;

internal static class DatabaseExtensions
{
    internal static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<PostgresOptions>()
            .BindConfiguration("Postgres")
            .ValidateOnStart();

        // AppDbContext + its factory are registered in AddInfrastructureClients; repositories
        // resolve the factory and create short-lived contexts per operation (Blazor-safe).
        services.AddSingleton<UserRepository>();
        services.AddSingleton<CampaignRepository>();
        services.AddSingleton<CampaignAccess>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Campaigns.Members.CampaignMemberService>();
        services.AddSingleton<HeroRepository>();
        services.AddSingleton<HeroPlaceRepository>();
        services.AddScoped<DndMcpAICsharpFun.Features.Campaigns.Gifts.HeroGiftRepository>();
        services.AddScoped<DndMcpAICsharpFun.Features.Campaigns.Gifts.HeroHandOverRepository>();
        // Scoped: the item catalog is.
        services.AddScoped<DndMcpAICsharpFun.Features.Encounters.Treasure.RewardGiftRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Campaigns.HeroTransferService>();
        services.AddSingleton<HeroAuraRepository>();
        services.AddSingleton<HeroSpellLoadoutRepository>();
        // Scoped: the Hit Die sizes come from the scoped IClassDataSource.
        services.AddScoped<DndMcpAICsharpFun.Features.Campaigns.State.HeroStateRepository>();
        services.AddScoped<DndMcpAICsharpFun.Features.Campaigns.Rests.RestRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Encounters.EncounterLibraryRepository>();
        services.AddSingleton<McpApiKeyRepository>();
        services.AddFusionCache(DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.CacheName)
            .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromSeconds(30));
        services.AddSingleton(sp => ActivatorUtilities.CreateInstance<DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository>(
            sp, sp.GetRequiredService<IFusionCacheProvider>()
                .GetCache(DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsRepository.CacheName)));
        services.AddSingleton<DndMcpAICsharpFun.Features.Eval.EvalRunRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildRepository>();
        // Scoped: the pick validator reads the scoped IClassDataSource.
        services.AddScoped<DndMcpAICsharpFun.Features.PopularBuilds.BuildPickValidator>();
        services.AddScoped<DndMcpAICsharpFun.Features.PopularBuilds.BuildRequirementService>();
        services.AddScoped<DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildService>();
        services.AddSingleton<DndMcpAICsharpFun.Features.PopularBuilds.BuildFollowService>();
        services.AddSingleton<DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildSeeder>();
        services.AddHttpContextAccessor();
        services.AddScoped<IMcpCaller, McpCaller>();
        services.AddSingleton<NoteRepository>();
        services.AddSingleton<HistoryRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Campaigns.Days.CampaignDayRepository>();
        services.AddScoped<DndMcpAICsharpFun.Features.Campaigns.Stories.StoryRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Campaigns.Stash.StashRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Campaigns.Stash.IStashSource>(
            sp => sp.GetRequiredService<DndMcpAICsharpFun.Features.Campaigns.Stash.StashRepository>());
        services.AddSingleton<DndMcpAICsharpFun.Features.Campaigns.Sessions.SessionJournal>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository>();
        services.AddSingleton<CampaignLogRepository>();
        services.AddSingleton<DndMcpAICsharpFun.Features.Combat.CombatRepository>();
        services.AddSingleton<ChatRepository>();
        services.AddSingleton(sp => new ChatRateLimiter(
            config.GetValue("RateLimit:MessagesPerMinute", 10), sp.GetRequiredService<TimeProvider>()));
        return services;
    }
}