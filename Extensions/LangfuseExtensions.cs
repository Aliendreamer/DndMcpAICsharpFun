using DndMcpAICsharpFun.Features.Langfuse;
using DndMcpAICsharpFun.Infrastructure.Http;
using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.Options;

using zborek.Langfuse;

namespace DndMcpAICsharpFun.Extensions;

public static class LangfuseExtensions
{
    /// <summary>
    /// Binds <c>Langfuse</c> and registers <see cref="ILangfuseApi"/>: the real client when both keys are set, else a no-op.
    /// Only the SDK's API client is registered (<c>AddLangfuse</c>), never its exporter or tracing.
    /// </summary>
    public static IServiceCollection AddLangfuseApi(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<LangfuseOptions>().Bind(config.GetSection(LangfuseOptions.Section));
        services.AddFusionCache(LangfuseDatasetIds.CacheName);
        services.AddSingleton<LangfuseDatasetIds>();
        var bound = config.GetSection(LangfuseOptions.Section).Get<LangfuseOptions>() ?? new LangfuseOptions();
        if (!bound.Enabled || !bound.ApiConfigured)
        {
            // Switched off, or keys without an ApiUrl: nothing of the SDK is registered and no worker runs.
            services.AddSingleton<ILangfuseApi>(sp =>
            {
                if (bound.Enabled && bound.HasApiKeys)
                {
                    sp.GetRequiredService<ILogger<NoOpLangfuseApi>>()
                        .LogWarning("Langfuse keys are set but Langfuse:ApiUrl is empty; Langfuse API calls are off");
                }

                return new NoOpLangfuseApi();
            });
            return services;
        }

        // Url is the bare host: the SDK adds /api/public/... to every path itself.
        services.AddLangfuse(c =>
        {
            c.Url = bound.ApiUrl!;
            c.PublicKey = bound.PublicKey!;
            c.SecretKey = bound.SecretKey!;
        });
        services.AddHttpClient(LangfuseApi.ClientName, (sp, client) =>
                LangfuseApi.Configure(client, sp.GetRequiredService<IOptions<LangfuseOptions>>().Value))
            .AddDndResilience(TimeSpan.FromSeconds(30));
        services.AddTransient<ILangfuseApi>(sp => new LangfuseApi(
            sp.GetRequiredService<zborek.Langfuse.Client.ILangfuseClient>(),
            sp.GetRequiredService<IHttpClientFactory>().CreateClient(LangfuseApi.ClientName)));
        services.AddHostedService<LangfuseCleanupWorker>();

        return services;
    }
}
