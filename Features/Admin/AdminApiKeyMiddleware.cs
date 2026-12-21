using System.Security.Cryptography;

using DndMcpAICsharpFun.Features.Auth;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Admin;

public sealed class AdminApiKeyMiddleware(
    RequestDelegate next, IOptions<AdminOptions> options, TimeProvider? time = null, IConfiguration? config = null)
{
    private const string HeaderName = "X-Admin-Api-Key";
    private readonly string _apiKey = options.Value.ApiKey;

    // Also covers /metrics and unknown /admin paths, which no rate limit policy reaches.
    private readonly FailedKeyBudget _failures = new(config, time ?? TimeProvider.System);

    public async Task InvokeAsync(HttpContext context)
    {
        var giveBack = _failures.TryReserve(context);
        if (giveBack is null)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            return;
        }

        if (string.IsNullOrEmpty(_apiKey) ||
            !context.Request.Headers.TryGetValue(HeaderName, out var provided) ||
            !CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.UTF8.GetBytes(provided.ToString()),
                System.Text.Encoding.UTF8.GetBytes(_apiKey)))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        giveBack();
        await next(context);
    }
}