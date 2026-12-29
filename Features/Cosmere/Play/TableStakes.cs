using System.Collections.Concurrent;

namespace DndMcpAICsharpFun.Features.Cosmere.Play;

/// <summary>At which tables a DM has raised the stakes. In memory only, like the D&amp;D rerolls a DM allows: a restart
/// lowers them.</summary>
public sealed class TableStakes
{
    private readonly ConcurrentDictionary<long, bool> _raised = new();

    public bool Raised(long campaignId) => _raised.ContainsKey(campaignId);

    /// <summary>False when they were like that already.</summary>
    public bool Set(long campaignId, bool raised) =>
        raised ? _raised.TryAdd(campaignId, true) : _raised.TryRemove(campaignId, out _);
}