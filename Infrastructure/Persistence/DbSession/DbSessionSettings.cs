namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

/// <summary>The session setting names and values the row-level security policies read. The only C# home of these strings.</summary>
public static class DbSessionSettings
{
    public const string UserId = "app.user_id";
    public const string IsAdmin = "app.is_admin";
    public const string Mode = "app.mode";

    /// <summary>The Postgres setting that makes every transaction on the connection refuse changes (SQLSTATE 25006).</summary>
    public const string DefaultReadOnly = "default_transaction_read_only";

    /// <summary>The system-mode reason of the code that ends a view; the only caller allowed to write inside a view.</summary>
    public const string ViewEndReason = "view-as-end";

    /// <summary>The system-mode reason of the read that asks whether a view's record is still open.</summary>
    public const string ViewCheckReason = "view-as-check";

    public static string OnOff(bool value) => value ? "on" : "off";

    public static string ModeValue(DbSessionMode mode) => mode switch
    {
        DbSessionMode.User => "user",
        DbSessionMode.System => "system",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
    };
}