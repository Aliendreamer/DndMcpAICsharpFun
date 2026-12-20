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
        var bound = config.GetSection(LangfuseOptions.Section).Get<LangfuseOptions>() ?? new LangfuseOptions();
        services.AddLangfuse(c =>
        {
            if (!string.IsNullOrWhiteSpace(bound.ApiUrl))
            {
                c.Url = bound.ApiUrl;
            }

            c.PublicKey = bound.PublicKey ?? string.Empty;
            c.SecretKey = bound.SecretKey ?? string.Empty;
        });
        services.AddHttpClient(LangfuseApi.ClientName, (sp, client) =>
                LangfuseApi.Configure(client, sp.GetRequiredService<IOptions<LangfuseOptions>>().Value))
            .AddDndResilience(TimeSpan.FromSeconds(30));
        services.AddSingleton<NoOpLangfuseApi>();
        services.AddTransient<ILangfuseApi>(sp =>
            sp.GetRequiredService<IOptions<LangfuseOptions>>().Value.HasApiKeys
                ? new LangfuseApi(
                    sp.GetRequiredService<zborek.Langfuse.Client.ILangfuseClient>(),
                    sp.GetRequiredService<IHttpClientFactory>().CreateClient(LangfuseApi.ClientName))
                : sp.GetRequiredService<NoOpLangfuseApi>());
        return services;
    }
}
