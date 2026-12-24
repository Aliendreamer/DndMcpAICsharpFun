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