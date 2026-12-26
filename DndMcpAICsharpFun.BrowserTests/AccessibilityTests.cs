using System.Text;

using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Tests;

using Microsoft.Playwright;

using static Microsoft.Playwright.Assertions;

namespace DndMcpAICsharpFun.BrowserTests;

/// <summary>
/// axe over the app's pages with data on them: WCAG 2.0, 2.1 and 2.2, levels A and AA. It opens every page first and then
/// fails once with every fault. A11Y_ONLY=&lt;part of a page's name&gt; limits it while a page is being fixed.
/// </summary>
[Collection(BrowserCollection.Name)]
public sealed class AccessibilityTests(BrowserApp app)
{
    /// <summary>The test realm's user with the admin role.</summary>
    private const string Admin = "alice";

    private const string CampaignName = "The checked table";

    private static readonly AxeRunOptions Rules = new()
    {
        RunOnly = new RunOnlyOptions { Type = "tag", Values = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"] },
    };

    /// <summary>
    /// axe can't work out contrast over a gradient or a picture, and then says nothing: the page's faint glow would hide
    /// nearly every text. The body's glow and the arrow of a select are taken away, so it measures against the colour
    /// under them. A constructed style sheet, which the app's security policy lets a test add.
    /// </summary>
    private const string Flatten = """
        () => {
            const sheet = new CSSStyleSheet();
            sheet.replaceSync('body, select { background-image: none !important; }');
            document.adoptedStyleSheets = [...document.adoptedStyleSheets, sheet];
        }
        """;

    [Fact]
    public Task Pages_have_no_fault_axe_can_see() => BrowserSession.RunAsync(app, "accessibility", async open =>
    {
        var only = Environment.GetEnvironmentVariable("A11Y_ONLY");
        var faults = new List<Fault>();
        var missed = new List<string>();
        var checkedPages = new List<string>();

        async Task Check(string name, IPage page, Func<Task> show)
        {
            if (only is { Length: > 0 } && !name.Contains(only, StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                await show();
            }
            catch (Exception e) when (e is PlaywrightException or TimeoutException)
            {
                // Checked anyway: the other pages must still be listed.
                missed.Add($"{name}: {e.Message.Split('\n')[0]}");
            }

            await page.EvaluateAsync(Flatten);
            var result = await page.RunAxe(Rules);
            checkedPages.Add(name);
            // The test realm has Keycloak's own theme; the app's realm uses the "dnd" theme, which names its language.
            faults.AddRange(result.Violations.Where(v => !(name == "sign-in" && v.Id == "html-has-lang")).SelectMany(v => v.Nodes.Select(n => new Fault(
                name, v.Id, v.Impact ?? "", n.Target.ToString() ?? "", OneLine(n.Html),
                OneLine(string.Join(" | ", n.Any.Concat(n.All).Concat(n.None).Select(c => c.Message).Distinct()))))));
        }

        // Before anyone is signed in: the test realm's sign-in page.
        var guest = await open("guest");
        await Check("sign-in", guest.Page, async () =>
        {
            await guest.Page.GotoAsync("/login");
            await Expect(guest.Page.GetByLabel("Username or email")).ToBeVisibleAsync();
        });

        var seeded = await Seed.ContentAsync(app, open, CampaignName);
        var dm = await open(Seed.Dm);
        await dm.SignInAsync("/campaigns");
        var page = dm.Page;

        Task Shown(string text) => Expect(page.GetByText(text).Filter(new() { Visible = true }).First).ToBeVisibleAsync();
        Task Present(string css) => Expect(page.Locator(css).Filter(new() { Visible = true }).First).ToBeVisibleAsync();

        Func<Task> At(string path, Func<Task> ready) => async () =>
        {
            await dm.GoToAsync(path);
            await ready();
        };

        Task Tab(string tab) => Press(page, tab);

        foreach (var (path, ready) in new (string, Func<Task>)[]
        {
            ("/", () => Present("textarea")),
            ("/library", () => Present("h1, h2")),
            ("/news", () => Present("h1, h2")),
            ("/builds", () => Present("h1, h2")),
            ("/campaigns", () => Shown(CampaignName)),
            ("/heroes", () => Shown(Seed.HeroName)),
            ("/heroes/new", () => Present("select")),
            ("/bastions", () => Shown(Seed.BastionName)),
            ($"/bastions/{seeded.BastionId}", () => Shown(Seed.BastionName)),
            ("/maps", () => Present("h1, h2")),
            ("/encounter-builder", () => Present("h1, h2")),
            ("/mcp-access", () => Present("h1, h2")),
            ("/help", () => Present("h1, h2")),
        })
            await Check(path.StartsWith("/bastions/", StringComparison.Ordinal) ? "/bastions/{id}" : path, page, At(path, ready));

        await Check("/campaigns Invites", page, At("/campaigns", async () =>
        {
            await Shown(CampaignName);
            await Tab(CampaignsPageModel.InvitesTab);
        }));

        var campaignTabs = new (string Tab, Func<Task> Ready)[]
        {
            (CampaignDetailModel.PartyTab, () => Shown(Seed.HeroName)),
            (CampaignDetailModel.SessionsTab, () => Shown("From a story")),
            (CampaignDetailModel.HistoryTab, () => Shown(Seed.HistoryTitle)),
            (CampaignDetailModel.NotesTab, () => Shown(Seed.NoteTitle)),
            (CampaignDetailModel.MapsTab, () => Present(".page-tab.active[data-name='Maps']")),
            (CampaignDetailModel.EncountersTab, () => Shown(Seed.EncounterName)),
            (CampaignDetailModel.BastionsTab, () => Shown(Seed.BastionName)),
            (CampaignDetailModel.MembersTab, () => Shown(Seed.Player)),
            (CampaignDetailModel.SettingsTab, () => Present(".page-tab.active[data-name='Settings & books']")),
        };

        async Task CampaignPages(string width)
        {
            foreach (var (tab, ready) in campaignTabs)
                await Check($"campaign {tab}{width}", page,
                    At($"/campaigns/{seeded.CampaignId}?tab={Uri.EscapeDataString(tab)}", async () =>
                    {
                        await dm.FollowsAsync();
                        await ready();
                    }));
        }

        async Task HeroPages(string width)
        {
            foreach (var tab in new[]
            {
                HeroPageModel.SheetTab, HeroPageModel.SummaryTab, HeroPageModel.LevelUpTab, HeroPageModel.SimulateTab,
                HeroPageModel.VersionsTab,
            })
                await Check($"hero {tab}{width}", page,
                    At($"/campaigns/{seeded.CampaignId}/heroes/{seeded.HeroId}", async () =>
                    {
                        await Shown(Seed.HeroName);
                        await Tab(tab);
                    }));
        }

        async Task TablePages(string width, string[] tabs)
        {
            foreach (var tab in tabs)
                await Check($"table {tab}{width}", page,
                    At($"/campaigns/{seeded.CampaignId}/table", async () =>
                    {
                        await dm.FollowsAsync();
                        await Shown(Seed.MonsterName);
                        await Tab(tab);
                    }));
        }

        string[] tableTabs =
        [
            CampaignTableModel.FightTab, CampaignTableModel.MapTab, CampaignTableModel.DiceTab, CampaignTableModel.HeroTab,
            CampaignTableModel.LogTab,
        ];

        // The hero page before the fight: a hero in a fight has no Level up tab.
        await CampaignPages("");
        if (only is not { Length: > 0 })
        {
            // A question that takes the place of its button keeps a keyboard user there, and gives the button back.
            await dm.GoToAsync($"/campaigns/{seeded.CampaignId}?tab={CampaignDetailModel.NotesTab}");
            await dm.FollowsAsync();
            var delete = page.GetByRole(AriaRole.Button, new() { Name = $"Delete {Seed.NoteTitle}" });
            var cancel = page.GetByRole(AriaRole.Button, new() { Name = "Cancel" });
            await delete.PressAsync("Enter");
            await Expect(cancel).ToBeFocusedAsync();
            await page.Keyboard.PressAsync("Enter");
            await Expect(delete).ToBeFocusedAsync();
        }

        await HeroPages("");
        await page.SetViewportSizeAsync(390, 844);
        await CampaignPages(" (phone)");
        await HeroPages(" (phone)");

        await Seed.StartFightAsync(app, seeded);
        await TablePages(" (phone)", tableTabs);
        // The compact screen's menu, open over the page.
        await Check("menu (phone)", page, At("/campaigns", async () =>
        {
            await Shown(CampaignName);
            await page.Locator(".menu-button").PressAsync("Enter");
            await Present(".app-layout.menu-open");
        }));
        if (only is not { Length: > 0 })
        {
            await page.Keyboard.PressAsync("Escape");
            await Expect(page.Locator(".menu-button")).ToBeFocusedAsync();
        }

        await page.SetViewportSizeAsync(1600, 900);
        await TablePages("", tableTabs);

        // The players' view of the running fight, with the hidden numbers left out.
        var player = await open(Seed.Player);
        await player.SignInAsync("/campaigns");
        foreach (var tab in tableTabs)
            await Check($"table {tab} (player)", player.Page, async () =>
            {
                await player.GoToAsync($"/campaigns/{seeded.CampaignId}/table");
                await player.FollowsAsync();
                await Expect(player.Page.Locator("li.pf-row").First).ToBeAttachedAsync();
                await Press(player.Page, tab);
            });

        var admin = await open(Admin);
        await admin.SignInAsync("/admin/users"); // "/admin" only sends on to it
        foreach (var path in new[]
        {
            "/admin/users", "/admin/library", "/admin/maintenance", "/admin/eval", "/admin/review",
        })
            await Check(path, admin.Page, async () =>
            {
                await admin.GoToAsync(path);
                await Expect(admin.Page.Locator("h1, h2").First).ToBeVisibleAsync();
            });

        // A dialog, opened by keyboard: the focus is in it, Escape closes it and the focus comes back.
        var newUser = admin.Page.GetByRole(AriaRole.Button, new() { Name = "New user" });
        await Check("dialog New user", admin.Page, async () =>
        {
            await admin.GoToAsync("/admin/users");
            await Expect(admin.Page.Locator("table").First).ToBeVisibleAsync();
            // A press before the page is connected does nothing, so it is pressed until the dialog is there.
            var dialog = admin.Page.GetByRole(AriaRole.Dialog);
            await UntilAsync(() => newUser.PressAsync("Enter"),
                () => Expect(dialog).ToBeFocusedAsync(new() { Timeout = 1000 }));
        });
        if (only is not { Length: > 0 })
        {
            await admin.Page.Keyboard.PressAsync("Escape");
            await Expect(newUser).ToBeFocusedAsync();
        }

        var report = Report(checkedPages, missed, faults);
        if (faults.Count > 0 || missed.Count > 0)
        {
            var folder = TestPaths.RepoFile("DndMcpAICsharpFun.BrowserTests/TestResults/accessibility");
            Directory.CreateDirectory(folder);
            await File.WriteAllLinesAsync(Path.Combine(folder, "faults.tsv"), faults.Select(f =>
                string.Join('\t', f.Page, f.Rule, f.Impact, f.Element, f.Html, f.Why)));
            await File.WriteAllTextAsync(Path.Combine(folder, "report.txt"), report);
            Assert.Fail(report);
        }
    });

    /// <summary>A press before the page is connected does nothing, so it is pressed until what it does shows.</summary>
    private static async Task UntilAsync(Func<Task> press, Func<Task> shown)
    {
        for (var attempt = 1; ; attempt++)
        {
            await press();
            try
            {
                await shown();
                return;
            }
            catch (PlaywrightException) when (attempt < 10)
            {
            }
        }
    }

    private static Task Press(IPage page, string tab)
    {
        var button = page.Locator($"button.page-tab[data-name=\"{tab}\"]").Filter(new() { Visible = true }).First;
        return UntilAsync(() => button.ClickAsync(),
            () => Expect(button).ToHaveAttributeAsync("aria-current", "true", new() { Timeout = 1000 }));
    }

    private static string Report(List<string> pages, List<string> missed, List<Fault> faults)
    {
        var report = new StringBuilder()
            .AppendLine($"{faults.Count} faults on {faults.Select(f => f.Page).Distinct().Count()} of {pages.Count} pages.");
        foreach (var page in missed) report.AppendLine($"not ready: {page}");
        foreach (var fault in faults) report.AppendLine($"{fault.Page} | {fault.Rule} | {fault.Element}");
        return report.ToString();
    }

    private static string OneLine(string text)
    {
        var line = string.Join(' ', text.Split(['\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim()));
        return line.Length > 300 ? line[..300] : line;
    }

    private sealed record Fault(string Page, string Rule, string Impact, string Element, string Html, string Why);
}