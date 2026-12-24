using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.Tests.Combat;

public sealed class CombatantConditionsTests
{
    [Fact]
    public void New_shape_round_trips_timed_and_indefinite()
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
    }

    [Fact]
    public void Legacy_string_array_reads_as_indefinite()
    {
        var back = CombatantConditions.Deserialize("[\"Poisoned\",\"Prone\"]");
        back.Select(t => t.Condition).Should().BeEquivalentTo(new[] { Condition.Poisoned, Condition.Prone });
        back.Should().OnlyContain(t => t.RoundsRemaining == null);
    }
}