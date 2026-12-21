using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class BuffDieLogJsonTests
{
    [Fact]
    public void Buff_is_stored_by_name_and_round_trips()
    {
        var payload = new RollLogPayload("1d20", "d20", 10, [10], [10], "Normal", Buffs: [new BuffDieLog(RollBuff.Bless, 3)]);

        var json = JsonSerializer.Serialize(payload);
        json.Should().Contain("\"Bless\"");

        var back = JsonSerializer.Deserialize<RollLogPayload>(json)!;
        back.Buffs.Should().Equal(new BuffDieLog(RollBuff.Bless, 3));
    }

    [Fact]
    public void Old_numeric_buff_still_reads()
    {
        var back = JsonSerializer.Deserialize<BuffDieLog>("{\"Buff\":3,\"Face\":2}")!;
        back.Buff.Should().Be(RollBuff.HuntersMark);
    }
}
