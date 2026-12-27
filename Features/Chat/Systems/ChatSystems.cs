using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Chat.Systems;

/// <summary>The games the chat serves: one registered <see cref="IChatSystem"/> each.</summary>
public sealed class ChatSystems(IEnumerable<IChatSystem> systems)
{
    private readonly Dictionary<GameSystem, IChatSystem> _byGame = systems.ToDictionary(s => s.Game);

    /// <summary>The registered games, in the order of the enum.</summary>
    public IReadOnlyList<GameSystem> All => [.. _byGame.Keys.Order()];

    public IChatSystem For(GameSystem game) =>
        _byGame.TryGetValue(game, out var system)
            ? system
            : throw new ArgumentOutOfRangeException(nameof(game), game, "The chat has no system for this game.");
}