using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class ViewAwareComponentTests
{
    [Fact]
    public async Task A_look_only_refusal_from_the_pages_own_handler_shows_the_message()
    {
        var (renderer, page) = await RenderAsync();
        await using (renderer)
        {
            Func<Task> handle = () => renderer.Dispatcher.InvokeAsync(() =>
                ((IHandleEvent)page).HandleEventAsync(new EventCallbackWorkItem(new Func<Task>(ThrowsLookOnlyAsync)), null));

            await handle.Should().NotThrowAsync();
            page.Message.Should().Be(LookOnlyException.Text);
        }
    }

    [Fact]
    public void The_campaign_log_handles_its_own_look_only_refusals()
    {
        // Reveal and Delete are the log's own handlers; a page's IHandleEvent never sees them.
        typeof(CampaignLog).Should().BeAssignableTo<ViewAwareComponent>();
    }

    [Fact]
    public async Task A_wrapped_look_only_refusal_shows_the_message()
    {
        var (renderer, page) = await RenderAsync();
        await using (renderer)
        {
            await renderer.Dispatcher.InvokeAsync(() =>
                ((IHandleEvent)page).HandleEventAsync(
                    new EventCallbackWorkItem(new Action(() => throw new InvalidOperationException("x", new LookOnlyException()))), null));

            page.Message.Should().Be(LookOnlyException.Text);
        }
    }

    [Fact]
    public async Task Any_other_exception_is_rethrown()
    {
        var (renderer, page) = await RenderAsync();
        await using (renderer)
        {
            Func<Task> handle = () => renderer.Dispatcher.InvokeAsync(() =>
                ((IHandleEvent)page).HandleEventAsync(new EventCallbackWorkItem(new Func<Task>(ThrowsOtherAsync)), null));

            await handle.Should().ThrowAsync<InvalidOperationException>().WithMessage("boom");
            page.Message.Should().BeNull();
        }
    }

    private static async Task ThrowsLookOnlyAsync()
    {
        await Task.Yield();
        throw new LookOnlyException();
    }

    private static async Task ThrowsOtherAsync()
    {
        await Task.Yield();
        throw new InvalidOperationException("boom");
    }

    private static async Task<(HtmlRenderer Renderer, TestPage Page)> RenderAsync()
    {
        var services = new ServiceCollection().BuildServiceProvider();
        var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        TestPage? page = null;
        await renderer.Dispatcher.InvokeAsync(() => renderer.RenderComponentAsync<TestPage>(
            ParameterView.FromDictionary(new Dictionary<string, object?> { [nameof(TestPage.Capture)] = (Action<TestPage>)(p => page = p) })));
        return (renderer, page!);
    }

    private sealed class TestPage : ViewAwareComponent
    {
        [Parameter] public Action<TestPage>? Capture { get; set; }

        public string? Message => LookOnlyMessage;

        protected override void OnInitialized() => Capture?.Invoke(this);
    }
}
