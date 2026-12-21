using DndMcpAICsharpFun.Extensions;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>
/// How many wrong keys one address may send in a minute. An attempt is reserved before the key is looked at, so
/// parallel guesses cannot pass the limit, and given back when the key is right, so good requests cost nothing.
/// Keyed on the connection's address only, never on a header. One instance per guarded surface.
/// </summary>
public sealed class FailedKeyBudget(IConfiguration? config, TimeProvider time)
{
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    private readonly int _limit = config?.GetValue<int?>("RateLimit:AdminMcpRequestsPerMinute")
        ?? RateLimitExtensions.DefaultAdminMcpPerMinute;
    private readonly Lock _gate = new();
    private readonly Dictionary<string, Attempts> _addresses = [];
    private DateTimeOffset _sweptAt = time.GetUtcNow();

    /// <summary>
    /// Null when the address has no attempts left. Otherwise the action that gives the attempt back: call it once,
    /// only when the key is right. An attempt never given back counts as failed.
    /// </summary>
    public Action? TryReserve(HttpContext context)
    {
        var address = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        lock (_gate)
        {
            var now = time.GetUtcNow();
            if (now - _sweptAt >= Window) Sweep(now);

            if (!_addresses.TryGetValue(address, out var attempts) || now - attempts.Since >= Window)
                _addresses[address] = attempts = new Attempts(now);
            if (attempts.Used >= _limit) return null;

            attempts.Used++;
            return () => GiveBack(address, attempts);
        }
    }

    private void Sweep(DateTimeOffset now)
    {
        _sweptAt = now;
        foreach (var (address, attempts) in _addresses)
            if (now - attempts.Since >= Window)
                _addresses.Remove(address);
    }

    private void GiveBack(string address, Attempts attempts)
    {
        lock (_gate)
        {
            // The window may have been replaced meanwhile; only the one the attempt came from is touched.
            if (--attempts.Used == 0 && _addresses.GetValueOrDefault(address) == attempts)
                _addresses.Remove(address);
        }
    }

    private sealed class Attempts(DateTimeOffset since)
    {
        public DateTimeOffset Since { get; } = since;
        public int Used { get; set; }
    }
}