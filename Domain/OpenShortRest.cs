namespace DndMcpAICsharpFun.Domain;

/// <summary>One Hit Die rolled in a short rest: its size, the face, and the hit points that really came of it.</summary>
public sealed record RolledHitDie(int Size, int Face, int Gained);

/// <summary>A short rest that is not finished yet, with what was rolled so far.</summary>
public sealed record OpenShortRest(DateTime StartedAt, IReadOnlyList<RolledHitDie> Rolls, long? LogEntryId);
