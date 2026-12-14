namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

public enum DbSessionMode { User, System }

/// <summary>Who the database session acts as: a signed-in user, or system mode (background work).</summary>
public sealed record DbSessionState(long? UserId, bool IsAdmin, DbSessionMode Mode);

/// <summary>
/// The ambient database identity for the current async flow. <see cref="DbSessionInterceptor"/> copies it onto every
/// connection it opens, so row-level security policies see the same user the application code runs as.
/// </summary>
public sealed partial class DbSessionContext(ILogger<DbSessionContext> log)
{
    private readonly AsyncLocal<DbSessionState?> _current = new();

    public DbSessionState? Current => _current.Value;

    public IDisposable RunAsUser(long userId, bool isAdmin = false) =>
        Push(new DbSessionState(userId, isAdmin, DbSessionMode.User));

    /// <summary>Background work only: policies allow system mode. Named and logged, never a default.</summary>
    public IDisposable EnterSystemMode(string reason)
    {
        LogSystemMode(log, reason);
        return Push(new DbSessionState(null, false, DbSessionMode.System));
    }

    private Scope Push(DbSessionState state)
    {
        var previous = _current.Value;
        _current.Value = state;
        return new Scope(_current, previous);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Database system mode entered for {Reason}")]
    private static partial void LogSystemMode(ILogger logger, string reason);

    private sealed class Scope(AsyncLocal<DbSessionState?> slot, DbSessionState? previous) : IDisposable
    {
        public void Dispose() => slot.Value = previous;
    }
}