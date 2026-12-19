using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace DndMcpAICsharpFun.CompanionUI.Components;

/// <summary>
/// An error boundary for a look-only view: a refused change shows one dismissable line and the page goes on;
/// any other error keeps the default error content.
/// </summary>
public sealed class LookOnlyBoundary : ErrorBoundary
{
    private bool _showBar;

    /// <summary>True for a look-only refusal, which the boundary recovers from.</summary>
    public static bool Handles(Exception ex) => LookOnlyText.IsLookOnly(ex);

    protected override Task OnErrorAsync(Exception exception)
    {
        if (!Handles(exception)) return base.OnErrorAsync(exception);
        _showBar = true;
        Recover();
        return Task.CompletedTask;
    }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        if (_showBar)
        {
            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "class", "look-only-bar");
            builder.AddAttribute(2, "role", "status");
            builder.OpenElement(3, "span");
            builder.AddContent(4, LookOnlyException.Text);
            builder.CloseElement();
            builder.OpenElement(5, "button");
            builder.AddAttribute(6, "type", "button");
            builder.AddAttribute(7, "class", "btn btn--ghost");
            builder.AddAttribute(8, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => _showBar = false));
            builder.AddContent(9, "Dismiss");
            builder.CloseElement();
            builder.CloseElement();
        }
        base.BuildRenderTree(builder);
    }
}
