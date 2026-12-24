using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Domain;

/// <summary>What is used of one counter of the books. <see cref="WaitRests"/> long rests or a wait in days
/// (<see cref="WaitDays"/>) keep it empty after a special use.</summary>
public sealed record FeatureSpent(int Used, int WaitRests = 0, bool WaitDays = false);

/// <summary>A counter the player added, with its own rule of what each rest gives back.</summary>
public sealed record OwnCounter(string Id, string Name, int Max, UsesBack ShortRest, UsesBack LongRest, int Used);
