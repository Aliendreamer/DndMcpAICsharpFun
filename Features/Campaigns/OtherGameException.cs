using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>A D&amp;D tool was given a campaign of another game: it must not answer with an edition's rules.</summary>
public sealed class OtherGameException(GameSystem game)
    : ArgumentException($"This is a {game.Title()} campaign: ask in the {game.Title()} tab of the chat.");