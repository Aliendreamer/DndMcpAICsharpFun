using DndMcpAICsharpFun.Infrastructure.Http;
using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Extensions;

public static class LangfuseExtensions
{
    /// <summary>Binds <c>Langfuse</c> and registers <see cref="ILangfuseApi"/>: the real client when both keys are set, else a no-op.</summary>
    public static IServiceCollection AddLangfuseApi(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<LangfuseOptions>().Bind(config.GetSection(LangfuseOptions.Section));
        services.AddHttpClient<LangfuseApi>(LangfuseApi.ClientName, (sp, client) =>
                LangfuseApi.Configure(client, sp.GetRequiredService<IOptions<LangfuseOptions>>().Value))
            .AddDndResilience(TimeSpan.FromSeconds(30));
        services.AddSingleton<NoOpLangfuseApi>();
        services.AddTransient<ILangfuseApi>(sp =>
            sp.GetRequiredService<IOptions<LangfuseOptions>>().Value.HasApiKeys
                ? sp.GetRequiredService<LangfuseApi>()
                : sp.GetRequiredService<NoOpLangfuseApi>());
        return services;
    }
}
