using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Rests;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class RestLogTextTests
{
    private static LogText? Read(string payload) =>
        CampaignLogTexts.Read(new CampaignLogEntry { Kind = CampaignLogKind.Rest, PayloadJson = payload });

    [Fact]
    public void Feature_uses_are_counted_and_an_entry_from_before_them_still_reads()
    {
        var payload = RestLog.Write(new RestLogPayload(RestKind.Long,
            [new(1, "Alda", new RestLine(0, 0, 0, 0, 0, 0, 3)), new(2, "Bren", new RestLine(0, 0, 0, 0, 0, 0, 1))]));

        Read(payload)!.Line.Should().Be("Long rest · Alda 3 feature uses · Bren 1 feature use");
        Read("""
             {"Kind":"Short","Heroes":[{"HeroId":1,"Name":"Alda",
               "Gains":{"Hp":9,"Slots":0,"PactSlots":0,"HitDice":0,"Exhaustion":0,"TempHpLost":0}}]}
             """)!.Line.Should().Be("Short rest · Alda +9 HP");
    }

    [Fact]
    public void A_broken_rest_entry_is_left_out()
    {
        Read("""{"Kind":"Short","Heroes":[null]}""").Should().BeNull();
        Read("{broken").Should().BeNull();
    }
}
