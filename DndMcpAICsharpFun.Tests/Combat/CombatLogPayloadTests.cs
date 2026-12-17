using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Tests.Combat;

public sealed class CombatLogPayloadTests
{
    [Fact]
    public void Combat_payload_round_trips_through_json()
    {
        var payload = new CombatLogPayload(
            "Goblin Ambush",
            "Edition2014",
            3,
            new[] { new CombatCombatantLog("Aria", true, 17, 5, 12), new CombatCombatantLog("Goblin 1", false, 14, 0, 7) });

        var json = JsonSerializer.Serialize(payload);
        var back = JsonSerializer.Deserialize<CombatLogPayload>(json);

        back.Should().NotBeNull();
        back!.CombatName.Should().Be("Goblin Ambush");
        back.Rounds.Should().Be(3);
        back.Combatants.Should().HaveCount(2);
        back.Combatants[0].Name.Should().Be("Aria");
    }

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

    [Fact]
    public void FormatEntry_renders_a_combat_entry_with_name_round_and_count()
    {
        var payload = new CombatLogPayload("Goblin Ambush", "Edition2014", 3,
            new[] { new CombatCombatantLog("Aria", true, 17, 5, 12), new CombatCombatantLog("Goblin 1", false, 14, 0, 7) });
        var entry = new DndMcpAICsharpFun.Domain.CampaignLogEntry
        {
            Kind = DndMcpAICsharpFun.Domain.CampaignLogKind.Combat,
            Label = "Goblin Ambush",
            PayloadJson = System.Text.Json.JsonSerializer.Serialize(payload),
        };

        var line = CampaignLog.FormatEntry(entry);

        line.Should().NotBeNull();
        line.Should().Contain("Goblin Ambush").And.Contain("3 rounds").And.Contain("2 combatants");
    }
}