using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Tests.Combat;

public sealed class CombatantConditionsTests
{
    [Fact]
    public void Saved_conditions_read_back_in_the_new_shape_and_the_legacy_string_array()
    {
        var json = CombatantConditions.Serialize(new[]
        {
            new ConditionTimer(Condition.Poisoned, 2),
            new ConditionTimer(Condition.Prone, null),
        });
        var back = CombatantConditions.Deserialize(json);
        back.Should().HaveCount(2);
        back.Single(t => t.Condition == Condition.Poisoned).RoundsRemaining.Should().Be(2);
        back.Single(t => t.Condition == Condition.Prone).RoundsRemaining.Should().BeNull();

        var legacy = CombatantConditions.Deserialize("[\"Poisoned\",\"Prone\"]");
        legacy.Select(t => t.Condition).Should().BeEquivalentTo(new[] { Condition.Poisoned, Condition.Prone });
        legacy.Should().OnlyContain(t => t.RoundsRemaining == null);
    }
}