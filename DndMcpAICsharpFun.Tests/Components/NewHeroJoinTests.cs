using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Pages;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Tests.Components;

public sealed class NewHeroJoinTests
{
    [Fact]
    public async Task A_new_hero_joins_a_free_place_and_otherwise_asks_or_stays_practice()
    {
        const string joined = "/campaigns/7/heroes/40", asked = "/campaigns/7?tab=Party";
        (HeroPlace Place, MoveResult Move, HeroChangeResult Ask, string To)[] rows =
        [
            (HeroPlace.Free, MoveResult.Moved, HeroChangeResult.Gone, joined),
            (HeroPlace.Free, MoveResult.PlaceTaken, HeroChangeResult.Asked, asked), // taken meanwhile
            (HeroPlace.NeedsYes, MoveResult.NotFound, HeroChangeResult.Asked, asked),
            (HeroPlace.Taken, MoveResult.NotFound, HeroChangeResult.Changed, asked), // a DM's own change
            (HeroPlace.AfterFight, MoveResult.NotFound, HeroChangeResult.InFight, "/heroes/40?notice=infight"),
            (HeroPlace.Free, MoveResult.Frozen, HeroChangeResult.Gone, "/heroes/40?notice=joinfailed"),
            (HeroPlace.NeedsYes, MoveResult.NotFound, HeroChangeResult.NotAllowed, "/heroes/40?notice=joinfailed"),
        ];
        using var scope = new AssertionScope();
        foreach (var row in rows)
        {
            var to = await NewHeroJoin.DestinationAsync(
                7, 40, () => Task.FromResult(row.Place), () => Task.FromResult(row.Move), () => Task.FromResult(row.Ask));
            to.Should().Be(row.To, $"{row.Place} {row.Move} {row.Ask}");
        }
    }
}