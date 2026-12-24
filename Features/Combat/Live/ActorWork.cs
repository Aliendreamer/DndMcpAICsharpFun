namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// Runs database work for an actor outside the actor. Inside a handler every step after an await is a message to the actor
/// itself, so when the actor stops halfway the rest never runs: not the commit, not the rollback, not the dispose, and the
/// transaction keeps its locks. Started here, the work always runs to its end. The database user flows in with it.
/// The work must not use the actor's <c>Sender</c>, <c>Self</c>, <c>Context</c> or fields that change.
/// </summary>
internal static class ActorWork
{
    public static Task RunAsync(Func<Task> work) => Task.Run(work, CancellationToken.None);

    public static Task<T> RunAsync<T>(Func<Task<T>> work) => Task.Run(work, CancellationToken.None);
}
