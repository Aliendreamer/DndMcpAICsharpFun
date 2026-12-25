using System.Text.RegularExpressions;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

using Microsoft.Playwright;

using static Microsoft.Playwright.Assertions;

namespace DndMcpAICsharpFun.BrowserTests;

[Collection(BrowserCollection.Name)]
public sealed class SignInPathTests(BrowserApp app)
{
    [Fact]
    public Task A_player_signs_in_sees_the_campaign_and_signs_out() => BrowserSession.RunAsync(app, "sign-in", async open =>
    {
        const string name = "The signed-in table";
        var (campaign, _, _) = await Seed.CampaignAsync(app, open, name);
        var player = await open(Seed.Player);
        var page = player.Page;

        await player.SignInAsync($"/campaigns/{campaign}");
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = name })).ToBeVisibleAsync();
        // Another tab only shows when the page is connected.
        await player.FollowsAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = CampaignDetailModel.HistoryTab, Exact = true }).ClickAsync();
        await Expect(page.GetByText(CampaignDetailModel.HistoryEmptyText)).ToBeVisibleAsync();

        // A link of the app that ends at Keycloak must get there.
        await page.GetByTitle("Change password").ClickAsync();
        await Expect(page).ToHaveURLAsync(new Regex("^" + Regex.Escape(app.KeycloakAddress) + "/"));

        await page.GotoAsync("/admin/users");
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Users" })).ToBeHiddenAsync();
        await Expect(page).Not.ToHaveURLAsync(new Regex("/admin/users$"));

        await page.GotoAsync($"/campaigns/{campaign}");
        await page.GetByTitle("Logout").ClickAsync();
        // Keycloak asks before it signs out, as the app keeps no id token to prove who asks.
        await page.GetByRole(AriaRole.Button, new() { Name = "Logout" }).ClickAsync();
        // Back at the app, which sends a signed-out browser to Keycloak again: its form means both sessions ended.
        await Expect(page.GetByLabel("Username or email")).ToBeVisibleAsync();

        await page.GotoAsync($"/campaigns/{campaign}");
        await Expect(page.GetByLabel("Username or email")).ToBeVisibleAsync();
    });
}