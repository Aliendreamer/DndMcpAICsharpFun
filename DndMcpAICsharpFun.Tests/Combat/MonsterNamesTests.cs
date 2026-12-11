using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Tests.Combat;

public sealed class MonsterNamesTests
{
    [Fact]
    public void Numbers_duplicates_in_a_fresh_fight()
    {
        MonsterNames.Number(["Ogre", "Goblin", "Goblin"], [])
            .Should().Equal("Ogre", "Goblin 1", "Goblin 2");
    }

    [Fact]
    public void Continues_after_the_highest_present_number()
    {
        MonsterNames.Number(["Goblin"], ["Goblin 1", "Goblin 2"]).Should().Equal("Goblin 3");
        MonsterNames.Number(["Goblin"], ["Goblin 5"]).Should().Equal("Goblin 6");
    }

    [Fact]
    public void A_present_plain_name_counts_as_number_one()
    {
        MonsterNames.Number(["Goblin"], ["Goblin"]).Should().Equal("Goblin 2");
    }

    [Fact]
    public void A_longer_name_is_not_a_copy()
    {
        MonsterNames.Number(["Goblin"], ["Goblin Boss"]).Should().Equal("Goblin");
    }

    [Fact]
    public void Compares_ignoring_case()
    {
        MonsterNames.Number(["goblin"], ["GOBLIN 2"]).Should().Equal("goblin 3");
    }
}