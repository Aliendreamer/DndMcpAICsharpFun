namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>A label and its value on a card ("AC", "11 (natural armor)").</summary>
public sealed record CardFact(string Label, string Value);

/// <summary>A monster's ability score and its modifier ("STR", 8, "-1").</summary>
public sealed record CardAbility(string Label, int Score, string Modifier);

/// <summary>A paragraph of an entry, optionally under its own name.</summary>
public sealed record CardBlock(string? Name, string Text);

/// <summary>A titled (or untitled) run of paragraphs on the open card.</summary>
public sealed record CardSection(string? Title, IReadOnlyList<CardBlock> Blocks);

/// <summary>What a chat card shows for one stored entry; built only from the entry's own stored values.</summary>
public sealed record EntryCard(
    string Id, string Name, string Kind,
    IReadOnlyList<CardFact> Facts,
    IReadOnlyList<CardAbility> Abilities,
    IReadOnlyList<CardFact> Details,
    IReadOnlyList<CardSection> Sections,
    ChatSource? Source);