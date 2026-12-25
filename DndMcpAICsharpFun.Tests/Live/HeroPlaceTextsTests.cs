using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>What a new hero's page promises has to be what the database will do.</summary>
public sealed class HeroPlaceTextsTests
{
    [Fact]
    public void A_fight_turns_a_taken_place_into_a_practice_hero_and_leaves_the_rest()
    {
        using var scope = new AssertionScope();
        foreach (var runs in new[] { true, false })
        {
            string Line(HeroPlace place, bool fight) => HeroPlaceTexts.NewHeroLine(place, runs, fight);

            // the database refuses a change of a taken place during a fight, for the DM too
            Line(HeroPlace.Taken, true).Should().Be(Line(HeroPlace.AfterFight, true), $"runs {runs}");
            Line(HeroPlace.Taken, false).Should().NotBe(Line(HeroPlace.AfterFight, false));
            // a place that needs the DM's yes is asked for during a fight as well
            Line(HeroPlace.NeedsYes, true).Should().Be(Line(HeroPlace.NeedsYes, false));
            Line(HeroPlace.Free, true).Should().Be(Line(HeroPlace.Free, false));
        }
    }
}