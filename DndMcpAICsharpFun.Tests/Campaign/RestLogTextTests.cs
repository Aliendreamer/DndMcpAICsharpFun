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
    public void A_rest_entry_names_the_heroes_and_what_each_got_back()
    {
        var payload = RestLog.Write(new RestLogPayload(RestKind.Short,
            [new(1, "Alda", new RestLine(9, 0, 2, 0, 0, 0)), new(2, "Bren", null)]));

        Read(payload)!.Should().Be(new LogText("Short rest", "Alda +9 HP, 2 warlock slots · Bren"));
    }

    [Fact]
    public void Every_gain_has_its_words_and_no_gain_is_the_name_alone()
    {
        var payload = RestLog.Write(new RestLogPayload(RestKind.Long,
            [new(1, "Alda", new RestLine(1, 1, 1, 3, 1, 4)), new(2, "Bren", new RestLine(0, 0, 0, 0, 0, 0))]));

        Read(payload)!.Should().Be(new LogText("Long rest",
            "Alda +1 HP, 1 spell slot, 1 warlock slot, 3 Hit Dice, 1 level of exhaustion, temporary HP ended · Bren"));
    }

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

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"Kind":"Short","Heroes":[null]}""")]
    [InlineData("{broken")]
    public void A_broken_rest_entry_is_left_out(string payload) => Read(payload).Should().BeNull();
}
