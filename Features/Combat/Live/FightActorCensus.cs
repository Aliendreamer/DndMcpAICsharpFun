using System.Collections.Concurrent;

using Akka.Actor;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// Counts the live fight actors per persistence id, so a test can prove that a fight never has two at once.
/// <see cref="Overlaps"/> grows each time an actor starts while another with the same id still lives.
/// </summary>
internal static class FightActorCensus
{
    private static readonly ConcurrentDictionary<(ActorSystem System, string Id), int> Alive = new();
    private static long _overlaps;

    public static long Overlaps => Interlocked.Read(ref _overlaps);

    /// <summary>The fight actors alive now.</summary>
    public static int Count => Alive.Count;

    public static void Started(ActorSystem system, string persistenceId)
    {
        var count = Alive.AddOrUpdate((system, persistenceId), 1, (_, n) => n + 1);
        if (count > 1) Interlocked.Increment(ref _overlaps);
    }

    public static void Stopped(ActorSystem system, string persistenceId)
    {
        var key = (system, persistenceId);
        if (Alive.AddOrUpdate(key, 0, (_, n) => n - 1) <= 0) Alive.TryRemove(key, out _);
    }
}