using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

using Xunit;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

public class SlotTableReaderTests
{
    [Fact]
    public void FullCaster_level3_hasTwoFirstAndTwoSecond()
    {
        var slots = MulticlassSlotTableSeeder.SlotsForCasterLevel(new(MulticlassSpellcasting.SlotKind.Multiclass, 3), DndVersion.Edition2014);
        slots.Should().Equal(4, 2, 0, 0, 0, 0, 0, 0, 0);
    }

    [Fact]
    public void HalfCaster_level1_hasNoSlots()
    {
        MulticlassSlotTableSeeder.SlotsForCasterLevel(new(MulticlassSpellcasting.SlotKind.Half, 1), DndVersion.Edition2014)
            .Should().OnlyContain(x => x == 0);
    }

    [Fact]
    public void None_orOutOfRange_isAllZero()
    {
        MulticlassSlotTableSeeder.SlotsForCasterLevel(new(MulticlassSpellcasting.SlotKind.None, 0), DndVersion.Edition2014).Should().OnlyContain(x => x == 0);
        MulticlassSlotTableSeeder.SlotsForCasterLevel(new(MulticlassSpellcasting.SlotKind.Multiclass, 25), DndVersion.Edition2014).Should().OnlyContain(x => x == 0);
    }
}