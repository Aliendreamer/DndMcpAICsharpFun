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
            faults.AddRange(result.Violations.SelectMany(v => v.Nodes.Select(n => new Fault(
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

        // A press before the page is connected does nothing, so it is pressed until the tab says it is open.
        async Task Tab(string tab)
        {
            var button = page.Locator($"button.page-tab[data-name=\"{tab}\"]").Filter(new() { Visible = true }).First;
            for (var attempt = 1; ; attempt++)
            {
                await button.ClickAsync();
                try
                {
                    await Expect(button).ToHaveAttributeAsync("aria-current", "true", new() { Timeout = 1000 });
                    return;
                }
                catch (PlaywrightException) when (attempt < 10)
                {
                }
            }
        }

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
                HeroPageModel.HistoryTab,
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
        await HeroPages("");
        await page.SetViewportSizeAsync(390, 844);
        await CampaignPages(" (phone)");
        await HeroPages(" (phone)");

        await Seed.StartFightAsync(app, seeded);
        await TablePages(" (phone)", tableTabs);
        await page.SetViewportSizeAsync(1600, 900);
        await TablePages("", tableTabs);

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
