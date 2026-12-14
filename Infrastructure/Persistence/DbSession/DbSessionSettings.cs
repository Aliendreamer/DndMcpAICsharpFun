namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

/// <summary>The session setting names and values the row-level security policies read. The only C# home of these strings.</summary>
public static class DbSessionSettings
{
    public const string UserId = "app.user_id";
    public const string IsAdmin = "app.is_admin";
    public const string Mode = "app.mode";

    public static string ModeValue(DbSessionMode mode) => mode switch
    {
        DbSessionMode.User => "user",
        DbSessionMode.System => "system",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
    };
}