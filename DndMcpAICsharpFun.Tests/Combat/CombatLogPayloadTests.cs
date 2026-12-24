using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Tests.Combat;

public sealed class CombatLogPayloadTests
{
    [Fact]
    public void An_old_log_entry_still_reads()
    {
        const string old = """{"CombatName":"Old","Edition":"Edition2014","Rounds":2,"Combatants":[{"Name":"Aria","IsPlayer":true,"InitiativeRoll":17,"CurrentHp":5,"MaxHp":12},{"Name":"Goblin","IsPlayer":false,"InitiativeRoll":null,"CurrentHp":0,"MaxHp":7}]}""";

        var back = JsonSerializer.Deserialize<CombatLogPayload>(old)!;

        back.Combatants.Select(c => c.CurrentHp).Should().Equal(5, 0);
        back.Combatants.Select(c => c.MaxHp).Should().Equal(12, 7);
        var newer = JsonSerializer.Deserialize<CombatLogPayload>(
            """{"CombatName":"New","Edition":"Edition2014","Rounds":1,"Combatants":[{"Name":"Shape","IsPlayer":false,"InitiativeRoll":3,"CurrentHp":null,"MaxHp":null}]}""")!;
        newer.Combatants.Single().CurrentHp.Should().BeNull();
    }
}