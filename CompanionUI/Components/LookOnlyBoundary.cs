using DndMcpAICsharpFun.CompanionUI.Live;

using Microsoft.AspNetCore.Components.Web;

namespace DndMcpAICsharpFun.CompanionUI.Components;

/// <summary>The error boundary of a look-only view; <see cref="ViewGuard"/> gives it the content that tells the two kinds of error apart.</summary>
public sealed class LookOnlyBoundary : ErrorBoundary
{
    /// <summary>True for a look-only refusal, which shows the Continue bar instead of the error block.</summary>
    public static bool Handles(Exception ex) => LookOnlyText.IsLookOnly(ex);
}
