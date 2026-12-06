using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

using ModelContextProtocol.Client;

using AppMcpClientOptions = DndMcpAICsharpFun.Features.Chat.McpClientOptions;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>Supplies the MCP tool set to the chat service.</summary>
public interface IMcpToolsProvider
{
    Task<IReadOnlyList<AITool>> GetToolsAsync(CancellationToken ct = default);
}

/// <summary>
/// Lazily creates the MCP client and lists its tools on first use. In the merged
/// single-process host the MCP server and client share a process, so creating the
/// client eagerly at startup would self-deadlock (the server is not yet listening).
/// A failed init is NOT cached forever — it self-heals: a failure returns an empty tool set and the next
/// call tries the connection again. The "mcp-loopback" client's circuit breaker is what stops a dead
/// endpoint from being hammered: while it is open the connect fails at once and the turn goes on without tools.
/// </summary>
public sealed class McpToolsProvider(
    IOptions<AppMcpClientOptions> options,
    ILogger<McpToolsProvider> logger,
    IHttpClientFactory httpClientFactory,
    Func<CancellationToken, Task<(IAsyncDisposable? Client, IReadOnlyList<AITool> Tools)>>? connect = null)
    : IMcpToolsProvider, IAsyncDisposable
{
    /// <summary>Name of the resilient HTTP client the loopback MCP calls go through.</summary>
    internal const string HttpClientName = "mcp-loopback";

    private readonly Func<CancellationToken, Task<(IAsyncDisposable? Client, IReadOnlyList<AITool> Tools)>> _connect =
        connect ?? (ct => ConnectViaHttpAsync(options.Value, httpClientFactory, ct));
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IAsyncDisposable? _client;
    private IReadOnlyList<AITool>? _tools;

    public async Task<IReadOnlyList<AITool>> GetToolsAsync(CancellationToken ct = default)
    {
        if (_tools is not null) return _tools;
        await _gate.WaitAsync(ct);
        try
        {
            if (_tools is not null) return _tools;

            var (client, tools) = await _connect(ct);
            _client = client;
            _tools = tools;
            logger.LogInformation("MCP client initialised with {Count} tools.", _tools.Count);
            return _tools;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to initialise the MCP client; chat will proceed without tools.");
            return [];
        }
        finally
        {
            _gate.Release();
        }
    }

    private static async Task<(IAsyncDisposable?, IReadOnlyList<AITool>)> ConnectViaHttpAsync(
        AppMcpClientOptions opts, IHttpClientFactory httpClientFactory, CancellationToken ct)
    {
        var transport = new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri(opts.Url),
            TransportMode = HttpTransportMode.StreamableHttp,
            AdditionalHeaders = new Dictionary<string, string> { ["X-Mcp-Api-Key"] = opts.ApiKey },
        }, httpClientFactory.CreateClient(HttpClientName), loggerFactory: null, ownsHttpClient: true);
        var client = await McpClient.CreateAsync(transport, cancellationToken: ct);
        var tools = (await client.ListToolsAsync(cancellationToken: ct)).Cast<AITool>().ToList();
        return (client, tools);
    }

    public async ValueTask DisposeAsync()
    {
        if (_client is not null) await _client.DisposeAsync();
        _gate.Dispose();
    }
}