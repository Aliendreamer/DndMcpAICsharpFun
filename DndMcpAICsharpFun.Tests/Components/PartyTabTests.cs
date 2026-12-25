using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat.Live;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Party tab's page part: a hero added after the page was left moves nobody.</summary>
public sealed class PartyTabTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_hero_added_after_the_page_was_left_opens_no_page()
    {
        await using var ctx = new BunitContext();
        ctx.Services.AddSingleton(Substitute.For<DndMcpAICsharpFun.Features.Campaigns.Stash.IStashSource>());
        ctx.Services.AddLogging();
        var source = Substitute.For<ICampaignDetailSource>();
        source.PlaceAsync(CampaignId, Arg.Any<CancellationToken>()).Returns(HeroPlace.Free);
        source.PracticeHeroesAsync(Player, DndVersion.Edition2014, Arg.Any<CancellationToken>())
            .Returns([new Hero(11, null, "Borin", DateTime.UnixEpoch) { UserId = Player }]);
        var saving = new TaskCompletionSource<HeroChangeResult>();
        source.ChangeHeroAsync(CampaignId, 11, Arg.Any<CancellationToken>()).Returns(saving.Task);
        var model = new PartyTabModel(source, Player);
        await model.LoadAsync(AccessFor(Player), [], Ct);
        var left = false;
        var cut = ctx.Render<PartyTab>(p => p
            .Add(x => x.Model, model)
            .Add(x => x.CampaignId, CampaignId)
            .Add(x => x.Edition, DndVersion.Edition2014)
            .Add(x => x.CreateHeroHref, "/heroes/new")
            .Add(x => x.Players, new Dictionary<long, string>())
            .Add(x => x.FightHp, FightHeroHp.None)
            .Add(x => x.MayNavigate, () => !left));
        var nav = ctx.Services.GetRequiredService<NavigationManager>();
        var before = nav.Uri;

        await cut.Find("button.add-card").ClickAsync(new());
        await cut.Find("select").ChangeAsync(new() { Value = "11" });
        var click = cut.Find(".card-actions button.btn--primary").ClickAsync(new());
        left = true;
        saving.SetResult(HeroChangeResult.Changed);
        await click;

        nav.Uri.Should().Be(before);
    }
}