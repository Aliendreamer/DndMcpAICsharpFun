using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Tests.Components;

public sealed class EquipmentPickerTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    // Two lines of one name are equal values: each row still is its own.
    [Fact]
    public void Rows_of_one_name_are_changed_and_removed_one_by_one()
    {
        List<EquipmentLine> lines = [new("Rope", 3), new("Rope", 3), new("Tent")];
        var changes = 0;
        var cut = _ctx.Render<EquipmentPicker>(p => p
            .Add(c => c.Values, lines)
            .Add(c => c.OnChanged, () => changes++));
        AngleSharp.Dom.IElement Field(int row, string name) =>
            cut.FindAll(".equip-row")[row].QuerySelector($"[data-field='{name}']")!;

        Field(1, "quantity").Change("20000");
        var corrected = Field(1, "quantity").GetAttribute("value");
        Field(0, "carried").Change(false);
        Field(0, "weight").Change("4.5");
        cut.FindAll(".equip-row")[2].QuerySelector(".chip-x")!.Click();

        using var scope = new AssertionScope();
        lines.Should().Equal(new EquipmentLine("Rope", 3, Carried: false, Weight: 4.5m), new EquipmentLine("Rope", 9999));
        corrected.Should().Be("9999");
        changes.Should().Be(4);
    }
}