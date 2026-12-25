using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Stash;

using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The stash on the Party tab: who gets buttons, and what a button sends.</summary>
public sealed class StashPanelTests
{
    private static readonly StashLine[] Items = [new(7, "Potion", 3)];

    private static IRenderedComponent<StashPanel> Render(BunitContext ctx, IStashSource source, bool canChange)
    {
        source.ReadAsync(1, Arg.Any<CancellationToken>())
            .Returns(new StashView(new Coins(Gold: 40), Items, canChange));
        ctx.Services.AddSingleton(source);
        ctx.Services.AddLogging();
        return ctx.Render<StashPanel>(p => p
            .Add(x => x.CampaignId, 1L)
            .Add(x => x.Heroes, [new Hero(5, 1, "Aria", DateTime.UnixEpoch)]));
    }

    [Fact]
    public async Task Everyone_who_reads_it_sees_what_is_in_it_and_only_the_DMs_get_buttons()
    {
        await using var player = new BunitContext();
        var seen = Render(player, Substitute.For<IStashSource>(), canChange: false);
        await using var dm = new BunitContext();
        var run = Render(dm, Substitute.For<IStashSource>(), canChange: true);

        seen.Markup.Should().Contain("40 gp").And.Contain("Potion");
        seen.FindAll("button, input, select").Should().BeEmpty();
        run.FindAll("button").Should().NotBeEmpty();
    }

    [Fact]
    public async Task A_refused_hand_out_keeps_what_was_picked_and_says_why()
    {
        await using var ctx = new BunitContext();
        var source = Substitute.For<IStashSource>();
        source.HandOutAsync(1, 5, new Coins(), 7, 2, Arg.Any<CancellationToken>()).Returns(StashResult.InFight);
        var cut = Render(ctx, source, canChange: true);

        await cut.Find("select.stash-what").ChangeAsync(new() { Value = "item:7" });
        await cut.Find("input.stash-move-number").InputAsync(new() { Value = "2" });
        await cut.Find("select.stash-hero").ChangeAsync(new() { Value = "5" });
        await cut.Find("button.stash-hand-out").ClickAsync(new());

        cut.Markup.Should().Contain("is in a fight");
        cut.Find("input.stash-move-number").GetAttribute("value").Should().Be("2");
    }
}