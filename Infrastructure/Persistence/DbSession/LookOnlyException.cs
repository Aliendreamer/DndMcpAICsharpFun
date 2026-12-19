namespace DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

/// <summary>A change was tried in a look-only (read-only) database session, such as an admin viewing as another user.</summary>
public sealed class LookOnlyException(Exception? inner) : InvalidOperationException(Text, inner)
{
    public const string Text = "Look only — you are viewing as another user.";

    public LookOnlyException() : this(null)
    {
    }
}
