namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

public enum DbSessionMode { User, System }

/// <summary>Who the database session acts as: a signed-in user, or system mode (background work).</summary>
public sealed record DbSessionState(long? UserId, bool IsAdmin, DbSessionMode Mode, bool ReadOnly = false);

/// <summary>
/// The ambient database identity for the current async flow. <see cref="DbSessionInterceptor"/> copies it onto every
/// connection it opens, so row-level security policies see the same user the application code runs as.
/// MCP callers stay non-admin: admin read through MCP is not supported.
/// </summary>
public sealed partial class DbSessionContext(ILogger<DbSessionContext> log)
{
    private readonly AsyncLocal<DbSessionState?> _current = new();

    public DbSessionState? Current => _current.Value;

    /// <summary>True while the session is look-only: the database refuses every change.</summary>
    public bool IsReadOnly => Current?.ReadOnly == true;

    /// <remarks>Keeps the current read-only flag, as <see cref="EnterSystemMode"/> does: a scope inside a view cannot write.</remarks>
    public IDisposable RunAsUser(long userId, bool isAdmin = false, bool readOnly = false) =>
        Push(new DbSessionState(userId, isAdmin, DbSessionMode.User, readOnly || IsReadOnly));

    /// <summary>Background work only: policies allow system mode. Named and logged, never a default.</summary>
    /// <remarks>
    /// Keeps the current read-only flag, so system work inside a view cannot write. Only <paramref name="allowWrite"/>
    /// lifts it, and only the code that ends a view may pass it (a test enforces that).
    /// </remarks>
    public IDisposable EnterSystemMode(string reason, bool quiet = false, bool allowWrite = false)
    {
        // quiet: per-request entries (the MCP key touch) log at Debug so they do not flood the log.
        if (quiet) LogSystemModeQuiet(log, reason);
        else LogSystemMode(log, reason);
        return Push(new DbSessionState(null, false, DbSessionMode.System, !allowWrite && IsReadOnly));
    }

    private Scope Push(DbSessionState state)
    {
        var previous = _current.Value;
        _current.Value = state;
        return new Scope(_current, previous);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Database system mode entered for {Reason}")]
    private static partial void LogSystemMode(ILogger logger, string reason);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Database system mode entered for {Reason}")]
    private static partial void LogSystemModeQuiet(ILogger logger, string reason);

    private sealed class Scope(AsyncLocal<DbSessionState?> slot, DbSessionState? previous) : IDisposable
    {
        public void Dispose() => slot.Value = previous;
    }
}