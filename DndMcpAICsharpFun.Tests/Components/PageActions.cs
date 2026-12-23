using Bunit;

using Microsoft.AspNetCore.Components;

namespace DndMcpAICsharpFun.Tests.Components;

internal static class PageActions
{
    /// <summary>
    /// Finds an element and clicks or fills it on the page's own thread. From the test's thread a render can come between
    /// the two, and the event is then sent to a handler that is gone; that shows only on a busy machine.
    /// </summary>
    public static void Do<T>(this IRenderedComponent<T> cut, Action action) where T : IComponent =>
        cut.InvokeAsync(action).GetAwaiter().GetResult();
}
