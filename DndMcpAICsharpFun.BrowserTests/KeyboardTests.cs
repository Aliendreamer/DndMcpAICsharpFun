using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

using Microsoft.Playwright;

using static Microsoft.Playwright.Assertions;

namespace DndMcpAICsharpFun.BrowserTests;

/// <summary>The keyboard alone: "Skip to content", Escape on a small question, and the dialogs opened and closed.</summary>
[Collection(BrowserCollection.Name)]
public sealed class KeyboardTests(BrowserApp app)
{
    private const string Admin = "alice";

    [Fact]
    public Task The_keyboard_skips_the_menu_and_opens_uses_and_closes_dialogs() => BrowserSession.RunAsync(app, "keyboard", async open =>
    {
        var seeded = await Seed.ContentAsync(app, open, "The keyboard table");
        var dm = await open(Seed.Dm);
        await dm.SignInAsync("/campaigns");
        var page = dm.Page;
        var campaign = $"/campaigns/{seeded.CampaignId}";

        ILocator Button(string name) => page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true });

        async Task SkipLink()
        {
            await dm.GoToAsync("/campaigns");
            await Expect(page.GetByText("The keyboard table").First).ToBeVisibleAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await page.EvaluateAsync("() => { window.notReloaded = true; }");
            var skip = page.Locator(".skip-link");
            await Expect(skip).Not.ToBeInViewportAsync();
            await page.Keyboard.PressAsync("Tab"); // the first one on the page
            await Expect(skip).ToBeFocusedAsync();
            await Expect(skip).ToBeInViewportAsync();
            await page.Keyboard.PressAsync("Enter");
            await Expect(page.Locator("#main")).ToBeFocusedAsync();
            await Expect(page).ToHaveURLAsync(BrowserApp.BaseUrl + "/campaigns");
            Assert.True(await page.EvaluateAsync<bool>("() => window.notReloaded === true"));
        }

        await SkipLink();
        await page.SetViewportSizeAsync(390, 844);
        await SkipLink();
        await page.SetViewportSizeAsync(1600, 900);
        // the links still go without a reload
        await page.Locator("#app-menu a[href='/heroes']").PressAsync("Enter");
        await Expect(page).ToHaveURLAsync(BrowserApp.BaseUrl + "/heroes");
        Assert.True(await page.EvaluateAsync<bool>("() => window.notReloaded === true"));

        // Escape on a question that replaced its button, with the focus on the confirming one: nothing is deleted.
        await dm.GoToAsync($"{campaign}?tab={CampaignDetailModel.NotesTab}");
        await dm.FollowsAsync();
        var delete = Button($"Delete {Seed.NoteTitle}");
        await delete.PressAsync("Enter");
        await Expect(Button("Cancel")).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Shift+Tab");
        await page.Keyboard.PressAsync("Escape");
        await Expect(delete).ToBeFocusedAsync();
        await Expect(page.GetByText(Seed.NoteTitle).First).ToBeVisibleAsync();

        // Escape never closes a form: what was typed stays.
        await Button("+ Add Note").PressAsync("Enter");
        var title = page.GetByPlaceholder("Title").First;
        await title.FillAsync("Half written");
        await title.PressAsync("Escape");
        await Button("Cancel").FocusAsync();
        await page.Keyboard.PressAsync("Escape");
        await Button("Save").FocusAsync();
        await page.Keyboard.PressAsync("Escape");
        await Expect(title).ToHaveValueAsync("Half written");

        // The questions that are not modal: the chat's "Clear", "Public campaign" and "Mark dead".
        async Task Question(ILocator opener, string key)
        {
            var box = page.GetByRole(AriaRole.Alertdialog);
            await UntilAsync(() => opener.PressAsync(key),
                () => Expect(Button("Cancel")).ToBeFocusedAsync(new() { Timeout = 1000 }));
            await page.Keyboard.PressAsync("Shift+Tab"); // on the confirming button
            await page.Keyboard.PressAsync("Escape");
            await Expect(box).ToHaveCountAsync(0);
            await Expect(opener).ToBeFocusedAsync();
        }

        await dm.GoToAsync("/");
        await Question(page.Locator("button.clear-conversation"), "Enter");

        await dm.GoToAsync($"{campaign}?tab={Uri.EscapeDataString(CampaignDetailModel.SettingsTab)}");
        await dm.FollowsAsync();
        var isPublic = page.GetByLabel("Public campaign");
        await Question(isPublic, "Space");
        await Expect(isPublic).Not.ToBeCheckedAsync();

        // A modal dialog: the focus goes in, Tab stays in, Escape closes it and the focus comes back.
        async Task Modal(BrowserSession user, ILocator opener, string key = "Enter")
        {
            var at = user.Page;
            var dialog = at.Locator("[aria-modal='true']");
            var inside = at.Locator("[aria-modal='true']:focus, [aria-modal='true'] :focus");
            await UntilAsync(() => opener.PressAsync(key),
                () => Expect(inside).ToHaveCountAsync(1, new() { Timeout = 1000 }));
            foreach (var tab in new[] { "Tab", "Tab", "Tab", "Tab", "Tab", "Shift+Tab", "Shift+Tab" })
            {
                await at.Keyboard.PressAsync(tab);
                await Expect(inside).ToHaveCountAsync(1);
            }

            await at.Keyboard.PressAsync("Escape");
            await Expect(dialog).ToHaveCountAsync(0);
            await Expect(opener).ToBeFocusedAsync();
        }

        await dm.GoToAsync($"{campaign}/heroes/{seeded.HeroId}");
        await Expect(page.GetByText(Seed.HeroName).First).ToBeVisibleAsync();
        await Question(Button("Mark dead"), "Enter");
        await Modal(dm, page.GetByRole(AriaRole.Button, new() { Name = "Fire Bolt" }).First);

        // The simulated fight of the saved encounter.
        await dm.GoToAsync("/encounter-builder");
        var mine = page.GetByRole(AriaRole.Tab, new() { Name = "My encounters" });
        var load = page.GetByRole(AriaRole.Button, new() { Name = $"Edit {Seed.EncounterName}" });
        var simulate = page.Locator(".encounter-simulate");
        await UntilAsync(() => mine.ClickAsync(), () => Expect(load).ToBeVisibleAsync(new() { Timeout = 1000 }));
        await load.ClickAsync();
        await simulate.PressAsync("Enter");
        await Expect(page.Locator(".encounter-sim-summary")).ToBeVisibleAsync();
        var show = page.Locator(".encounter-sim-open");
        await Modal(dm, show);

        var admin = await open(Admin);
        await admin.SignInAsync("/admin/users");
        await Expect(admin.Page.Locator("table").First).ToBeVisibleAsync();
        await Modal(admin, admin.Page.GetByRole(AriaRole.Button, new() { Name = "New user" }));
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
}
