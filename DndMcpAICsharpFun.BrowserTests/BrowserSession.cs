using System.Collections.Concurrent;

using DndMcpAICsharpFun.Tests;

using Microsoft.Playwright;

using static Microsoft.Playwright.Assertions;

namespace DndMcpAICsharpFun.BrowserTests;

/// <summary>
/// One signed-in user in a browser context of their own. It keeps what went wrong on the pages (an uncaught script error,
/// a refusal of the security policy) and leaves a trace, a picture and the console text behind when a path fails.
/// </summary>
public sealed class BrowserSession
{
    private readonly string _user;
    private readonly IBrowserContext _context;
    private readonly ConcurrentQueue<string> _console = new();
    private readonly ConcurrentQueue<string> _problems = new();
    private volatile TaskCompletionSource _live = new(TaskCreationOptions.RunContinuationsAsynchronously);

    private BrowserSession(string user, IBrowserContext context, IPage page)
    {
        _user = user;
        _context = context;
        Page = page;
    }

    public IPage Page { get; }

    /// <summary>
    /// Runs one path. After the steps every user's pages must be whole; a failure leaves files in
    /// <c>TestResults/&lt;path&gt;/</c>, a passed path leaves nothing.
    /// </summary>
    public static async Task RunAsync(BrowserApp app, string path, Func<Func<string, Task<BrowserSession>>, Task> steps)
    {
        var folder = TestPaths.RepoFile($"DndMcpAICsharpFun.BrowserTests/TestResults/{path}");
        if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
        var sessions = new List<BrowserSession>();
        try
        {
            await steps(async user =>
            {
                var session = await OpenAsync(app, user);
                sessions.Add(session);
                return session;
            });
            foreach (var session in sessions) await session.CheckAsync();
        }
        catch (Exception e)
        {
            Directory.CreateDirectory(folder);
            foreach (var session in sessions) await session.LeaveAsync(folder);
            // Said first: what the pages complained about is usually the reason for what did not show up.
            var complaints = string.Join('\n', sessions.SelectMany(s => s._problems.Select(p => $"{s._user}: {p}")));
            throw new InvalidOperationException($"{complaints}\nLeft for looking at: {folder}\n{e.Message}", e);
        }
        finally
        {
            foreach (var session in sessions) await session._context.DisposeAsync();
        }
    }

    private static async Task<BrowserSession> OpenAsync(BrowserApp app, string user)
    {
        var context = await app.Browser.NewContextAsync(new()
        {
            BaseURL = BrowserApp.BaseUrl,
            ViewportSize = new() { Width = 1600, Height = 900 },
        });
        await context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true });
        // Nothing but the app and the test Keycloak is ever asked for.
        await context.RouteAsync("**/*", route =>
            route.Request.Url.StartsWith(BrowserApp.BaseUrl + "/", StringComparison.Ordinal)
            || route.Request.Url.StartsWith(app.KeycloakAddress + "/", StringComparison.Ordinal)
                ? route.ContinueAsync()
                : route.AbortAsync());
        var session = new BrowserSession(user, context, await context.NewPageAsync());
        session.Watch();
        return session;
    }

    private void Watch()
    {
        Page.Console += (_, message) =>
        {
            _console.Enqueue($"{message.Type}: {message.Text}");
            if (message.Text.Contains("Content Security Policy", StringComparison.Ordinal)) _problems.Enqueue(message.Text);
        };
        Page.PageError += (_, error) => _problems.Enqueue(error);
        // For the console file only: which address an error line like "404" was about.
        Page.Response += (_, response) =>
        {
            if (response.Status >= 400) _console.Enqueue($"http {response.Status}: {response.Url.Split('?')[0]}");
        };
        // The first answer on the live connection is the answer to joining the campaign (or the invite count).
        Page.WebSocket += (_, socket) =>
        {
            if (!socket.Url.Contains("/hubs/live", StringComparison.Ordinal)) return;
            socket.FrameReceived += (_, frame) =>
            {
                if (frame.Text?.Contains("\"type\":3", StringComparison.Ordinal) == true) _live.TrySetResult();
            };
        };
    }

    /// <summary>Signs in on Keycloak's own page and waits for the page asked for.</summary>
    public async Task SignInAsync(string returnPath)
    {
        // The next live connection is the one of the page asked for.
        _live = new(TaskCreationOptions.RunContinuationsAsynchronously);
        await Page.GotoAsync($"/login?returnUrl={Uri.EscapeDataString(returnPath)}");
        await Page.GetByLabel("Username or email").FillAsync(_user);
        await Page.GetByLabel("Password", new() { Exact = true }).FillAsync(_user);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sign In" }).ClickAsync();
        await Page.WaitForURLAsync(BrowserApp.BaseUrl + returnPath);
    }

    /// <summary>Opens another page; <see cref="FollowsAsync"/> then means that page.</summary>
    public async Task GoToAsync(string path)
    {
        _live = new(TaskCreationOptions.RunContinuationsAsynchronously);
        await Page.GotoAsync(path);
    }

    /// <summary>
    /// Waits until the page signed in to follows the campaign's saves. A page is drawn before it is connected, and a
    /// press in between does nothing; the live connection is opened by the connected page.
    /// </summary>
    public Task FollowsAsync() => _live.Task.WaitAsync(TimeSpan.FromSeconds(15));

    public async Task CheckAsync()
    {
        await Expect(Page.Locator("#blazor-error-ui")).ToBeHiddenAsync();
        if (!_problems.IsEmpty) throw new InvalidOperationException($"{_user}'s pages complained.");
    }

    private async Task LeaveAsync(string folder)
    {
        await File.WriteAllLinesAsync(Path.Combine(folder, $"{_user}-console.txt"), _console.Concat(_problems));
        await Page.ScreenshotAsync(new() { Path = Path.Combine(folder, $"{_user}.png"), FullPage = true });
        await _context.Tracing.StopAsync(new() { Path = Path.Combine(folder, $"{_user}-trace.zip") });
    }
}