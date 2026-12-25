using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>
/// FormatEntry must never throw for malformed log payloads (JSON that deserializes but has
/// null required fields) — malformed entries are skipped, not crashed on. No database needed.
/// </summary>
public sealed class CampaignLogFormattingTests
{
    private static CampaignLogEntry Entry(CampaignLogKind kind, string payloadJson, string? label = "Label") => new()
    {
        Id = 1,
        CampaignId = 1,
        UserId = 1,
        Kind = kind,
        Label = label,
        Hidden = false,
        CreatedAt = DateTime.UtcNow,
        PayloadJson = payloadJson,
    };

    [Fact]
    public void A_broken_log_entry_is_skipped_or_shown_partly_and_never_throws()
    {
        (CampaignLogKind Kind, string Json, string? Line)[] rows =
        [
            // "Monsters" explicitly null — deserializes fine, but the old code did
            // payload.Monsters.Select(...) which threw NullReferenceException.
            (CampaignLogKind.Encounter, """{"Difficulty":"Deadly","TotalXp":500,"AdjustedXp":750,"PartyLevels":[3,3],"Monsters":null,"FullyMatched":true,"Note":null}""", null),
            (CampaignLogKind.Encounter, """{"Difficulty":"Deadly","TotalXp":500,"AdjustedXp":750,"PartyLevels":[3,3],"Monsters":[null],"FullyMatched":true}""", "Label · Deadly · ?"),
            (CampaignLogKind.Roll, """{"Expression":"2d6+3","Breakdown":null,"Total":12,"Dice":[4,5],"Kept":[4,5],"Mode":"Normal"}""", "Label · 12"),
            (CampaignLogKind.Encounter, "{not valid json", null),
            (CampaignLogKind.Gift, """{"HeroId":1,"Hero":"Aria","Item":"Cloak"}""", "Magic item · Cloak for Aria"),
            (CampaignLogKind.Gift, """{"HeroId":1,"Hero":"Aria","Item":"Cloak","Encounter":"Ambush"}""",
                "Magic item · Cloak for Aria from Ambush"),
            (CampaignLogKind.Reward,
                """{"Encounter":"Ambush","Heroes":[{"HeroId":1,"Hero":"Aria","Coins":{"gold":51,"silver":3}},{"HeroId":2,"Hero":"Bran","Coins":{"copper":1,"platinum":2}}],"Valuables":[{"Name":"Quartz","Worth":50,"Count":2}],"NotGiven":["Rope","+1 Weapon"]}""",
                "Reward · Ambush · Aria 51 gp 3 sp · Bran 2 pp 1 cp · Quartz ×2 (50 gp each) · not handed out: Rope, +1 Weapon"),
            (CampaignLogKind.Reward, """{"Encounter":"Ambush","Heroes":[],"Valuables":[],"NotGiven":[]}""", "Reward · Ambush"),
            (CampaignLogKind.Reward, """{"Encounter":"Ambush","Heroes":[null],"Valuables":[],"NotGiven":[]}""", null),
        ];

        using var _ = new AssertionScope();
        foreach (var (kind, json, line) in rows)
        {
            var entry = Entry(kind, json);
            var act = () => CampaignLog.FormatEntry(entry);

            act.Should().NotThrow($"that is {json}");
            act().Should().Be(line, $"that is the line for {json}");
        }
    }
}