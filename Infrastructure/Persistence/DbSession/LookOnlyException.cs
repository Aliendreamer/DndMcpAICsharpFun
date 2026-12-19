namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

/// <summary>A change was tried in a look-only (read-only) database session, such as an admin viewing as another user.</summary>
public sealed class LookOnlyException() : InvalidOperationException(Text)
{
    public const string Text = "Look only — you are viewing as another user.";
}
