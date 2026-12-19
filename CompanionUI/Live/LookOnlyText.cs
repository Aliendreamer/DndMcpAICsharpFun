using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The text a page shows for a failed change: the look-only line while an admin is viewing, else the page's own text.</summary>
public static class LookOnlyText
{
    /// <summary>
    /// <see cref="LookOnlyException.Text"/> when <paramref name="ex"/> is a look-only refusal, also one wrapped by an
    /// <see cref="InvalidOperationException"/> or <see cref="DbUpdateException"/>; otherwise <paramref name="fallback"/>.
    /// </summary>
    public static string For(Exception ex, string fallback) => IsLookOnly(ex) ? LookOnlyException.Text : fallback;

    /// <summary>True for a look-only refusal, also one wrapped by an <see cref="InvalidOperationException"/> or <see cref="DbUpdateException"/>.</summary>
    public static bool IsLookOnly(Exception ex) =>
        ex is LookOnlyException || ex is InvalidOperationException or DbUpdateException && ex.InnerException is LookOnlyException;
}
