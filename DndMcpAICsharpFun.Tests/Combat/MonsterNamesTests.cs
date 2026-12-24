using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Tests.Combat;

public sealed class MonsterNamesTests
{
    [Fact]
    public void Copies_are_numbered_after_the_highest_present_number()
    {
        MonsterNames.Number(["Ogre", "Goblin", "Goblin"], []).Should().Equal("Ogre", "Goblin 1", "Goblin 2");
        MonsterNames.Number(["Goblin"], ["Goblin 1", "Goblin 2"]).Should().Equal("Goblin 3");
        MonsterNames.Number(["Goblin"], ["Goblin 5"]).Should().Equal("Goblin 6");
        MonsterNames.Number(["Goblin"], ["Goblin"]).Should().Equal(["Goblin 2"], "a present plain name counts as number one");
        MonsterNames.Number(["Goblin"], ["Goblin Boss"]).Should().Equal(["Goblin"], "a longer name is not a copy");
    }
}