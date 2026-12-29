namespace DndMcpAICsharpFun.Domain;

/// <summary>One version of a Cosmere hero's sheet. The newest counts; the older ones stay in its history.</summary>
public sealed record CosmereHeroVersion(long Id, long HeroId, string Label, int Level, DateTime CreatedAt, CosmereSheet Sheet);

/// <summary>What a Cosmere hero has now, kept apart from the versions of its sheet: the sheet and the books say how much
/// there can be. One row per hero.</summary>
public sealed record CosmereHeroState(long HeroId, int Health, int Focus, int Investiture, decimal Money, DateTime UpdatedAt);