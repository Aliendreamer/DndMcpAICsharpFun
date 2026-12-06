using Grpc.Core;
using Grpc.Net.Client;
using Grpc.Net.Client.Configuration;
using Microsoft.Extensions.Logging;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace DndMcpAICsharpFun.Infrastructure.Qdrant;

/// <summary>
/// Builds the Qdrant client on a <see cref="GrpcChannel"/> that carries gRPC's own retry policy (service config),
/// not the HTTP resilience handler: gRPC retries need the response trailers, which an HTTP handler does not see.
/// Host and port as before; plain http, no API key and no call deadline (what <c>new QdrantClient(host, port)</c> does).
/// Retries are logged by grpc-dotnet itself through the channel's logger factory (category Grpc.Net.Client.*, Debug).
/// </summary>
public static class QdrantGrpcChannel
{
    public static QdrantClient CreateClient(QdrantOptions options, ILoggerFactory loggerFactory)
    {
        var channel = Create(options, loggerFactory, new SocketsHttpHandler
        {
            // The only setting QdrantClient's own channel handler sets.
            EnableMultipleHttp2Connections = true,
        });
        return new QdrantClient(new QdrantGrpcClient(channel));
    }

    /// <summary>The channel over any inner handler (the tests pass a fake one).</summary>
    internal static GrpcChannel Create(QdrantOptions options, ILoggerFactory loggerFactory, HttpMessageHandler handler) =>
        GrpcChannel.ForAddress($"http://{options.Host}:{options.Port}", new GrpcChannelOptions
        {
            HttpHandler = handler,
            LoggerFactory = loggerFactory,
            ServiceConfig = new ServiceConfig { MethodConfigs = { RetryMethodConfig() } },
            DisposeHttpClient = true,
        });

    internal static MethodConfig RetryMethodConfig() => new()
    {
        Names = { MethodName.Default },
        RetryPolicy = new RetryPolicy
        {
            MaxAttempts = 3,
            InitialBackoff = TimeSpan.FromMilliseconds(200),
            BackoffMultiplier = 2,
            MaxBackoff = TimeSpan.FromSeconds(2),
            RetryableStatusCodes = { StatusCode.Unavailable },
        },
    };
}
