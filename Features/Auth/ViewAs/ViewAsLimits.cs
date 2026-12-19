namespace DndMcpAICsharpFun.Features.Auth.ViewAs;

/// <summary>Constants of the look-only "view as user" feature.</summary>
public static class ViewAsLimits
{
    /// <summary>How long one view may last. The SQL notice functions use the same 30 minutes (<c>ViewAsSessions</c> migration).</summary>
    public static readonly TimeSpan Limit = TimeSpan.FromMinutes(30);
}
