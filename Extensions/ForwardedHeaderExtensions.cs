using System.Net;

using Microsoft.AspNetCore.HttpOverrides;

namespace DndMcpAICsharpFun.Extensions;

internal static class ForwardedHeaderExtensions
{
    // Behind a TLS-terminating reverse proxy: honour forwarded headers so the real client IP and the
    // HTTPS scheme are used by rate limiting, auth cookies, and logging. Trusted proxies come from
    // ForwardedHeaders:KnownProxies; with none configured only the platform's loopback proxy is trusted.
    internal static IServiceCollection AddDndForwardedHeaders(this IServiceCollection services, IConfiguration config) =>
        services.Configure<ForwardedHeadersOptions>(o =>
        {
            o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            var proxies = new List<IPAddress>();
            foreach (var proxy in config.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [])
                if (IPAddress.TryParse(proxy, out var ip))
                    proxies.Add(ip);
            // Never leave both lists empty: the framework then believes every sender.
            if (proxies.Count == 0) return;
            o.KnownIPNetworks.Clear();
            o.KnownProxies.Clear();
            foreach (var proxy in proxies)
                o.KnownProxies.Add(proxy);
        });
}