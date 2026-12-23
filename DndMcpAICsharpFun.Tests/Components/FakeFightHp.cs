using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The heroes' hit points in a running fight, as a page test sets them; empty means no fight.</summary>
internal sealed class FakeFightHp : IFightHeroHp
{
    public Dictionary<long, FightHp> Hp { get; } = [];

    public Task<IReadOnlyDictionary<long, FightHp>> ReadAsync(long campaignId, long userId) =>
        Task.FromResult<IReadOnlyDictionary<long, FightHp>>(new Dictionary<long, FightHp>(Hp));
}
