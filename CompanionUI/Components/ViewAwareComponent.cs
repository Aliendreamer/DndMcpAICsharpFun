using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.Components;

namespace DndMcpAICsharpFun.CompanionUI.Components;

/// <summary>
/// A page whose own event handlers may be refused while an admin is viewing: a look-only refusal sets
/// <see cref="LookOnlyMessage"/> (shown by <see cref="LookOnlyBar"/>) instead of ending the circuit. Every other
/// exception is rethrown. It re-renders around an event the same way <see cref="ComponentBase"/> does.
/// </summary>
public abstract class ViewAwareComponent : ComponentBase, IHandleEvent
{
    /// <summary>The look-only line after a refused change, or null.</summary>
    protected string? LookOnlyMessage { get; set; }

    async Task IHandleEvent.HandleEventAsync(EventCallbackWorkItem item, object? arg)
    {
        Task task;
        try
        {
            task = item.InvokeAsync(arg);
        }
        catch (Exception ex)
        {
            task = Task.FromException(ex);
        }

        if (!task.IsCompleted)
        {
            StateHasChanged();
        }

        try
        {
            await task;
        }
        catch (Exception ex) when (LookOnlyText.IsLookOnly(ex))
        {
            LookOnlyMessage = LookOnlyException.Text;
        }
        catch when (task.IsCanceled)
        {
            // a cancelled handler is not an error, as in ComponentBase
        }
        finally
        {
            StateHasChanged();
        }
    }
}
