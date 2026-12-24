using System.Collections.Concurrent;

using DndMcpAICsharpFun.Features.Auth.ViewAs;

namespace DndMcpAICsharpFun.Features.Live;

/// <summary>One open hub connection: who it is, which campaigns it joined, and how to close it.</summary>
public sealed class LiveConnection(
    string connectionId, long userId, bool isAdmin, Action abort, ViewInfo? view = null, string? subject = null)
{
    private readonly HashSet<long> _campaigns = [];

    public string ConnectionId { get; } = connectionId;

    public long UserId { get; } = userId;

    public bool IsAdmin { get; } = isAdmin;

    /// <summary>The user's Keycloak subject, for checking that an admin still is one.</summary>
    public string? Subject { get; } = subject;

    /// <summary>The look-only view this connection belongs to (<see cref="UserId"/> is then the viewed user), or null.</summary>
    public ViewInfo? View { get; } = view;

    public void Abort() => abort();

    internal bool TryAddCampaign(long campaignId, int max)
    {
        lock (_campaigns)
        {
            if (_campaigns.Contains(campaignId)) return true;
            if (_campaigns.Count >= max) return false;
            _campaigns.Add(campaignId);
            return true;
        }
    }

    internal bool RemoveCampaign(long campaignId)
    {
        lock (_campaigns) return _campaigns.Remove(campaignId);
    }

    internal IReadOnlyList<long> Campaigns()
    {
        lock (_campaigns) return [.. _campaigns];
    }

    internal bool Has(long campaignId)
    {
        lock (_campaigns) return _campaigns.Contains(campaignId);
    }
}

/// <summary>The open connections and their joined campaigns. The hub registers before it checks access.</summary>
public sealed class LiveConnections
{
    /// <summary>Most campaigns one connection may join.</summary>
    public const int MaxCampaignsPerConnection = 20;

    private readonly ConcurrentDictionary<string, LiveConnection> _all = new();

    public void Add(LiveConnection connection) => _all[connection.ConnectionId] = connection;

    public void Remove(string connectionId) => _all.TryRemove(connectionId, out _);

    public LiveConnection? Get(string connectionId) => _all.GetValueOrDefault(connectionId);

    public IReadOnlyList<LiveConnection> All() => [.. _all.Values];

    public IReadOnlyList<LiveConnection> In(long campaignId) => [.. _all.Values.Where(c => c.Has(campaignId))];

    public static string CampaignGroup(long campaignId) => $"campaign-{campaignId}";

    public static string UserGroup(long userId) => $"user-{userId}";
}
