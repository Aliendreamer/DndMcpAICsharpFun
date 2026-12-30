using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed class CosmereChangesTests
{
    private static readonly CosmereSheet Before = MadeUpRulebook.Whole() with { Equipment = [new("Rope", 2)], Goals = [new("Find the sea", 1)] };

    [Fact]
    public void Everything_an_edit_can_change_gives_a_line()
    {
        Dictionary<string, CosmereSheet> changed = new()
        {
            [nameof(SheetEdit.Purpose)] = Before with { Purpose = "x" },
            [nameof(SheetEdit.Obstacle)] = Before with { Obstacle = "x" },
            [nameof(SheetEdit.Goals)] = Before with { Goals = [new("Find the sea", 2)] },
            [nameof(SheetEdit.Connections)] = Before with { Connections = "x" },
            [nameof(SheetEdit.Notes)] = Before with { Notes = "x" },
            [nameof(SheetEdit.Equipment)] = Before with { Equipment = [new("Rope", 2, Carried: false)] },
            [nameof(SheetEdit.Form)] = Before with { Form = MadeUpRulebook.BarkForm },
            [nameof(SheetEdit.Ideals)] = Before with { Ideals = 1 },
            [nameof(SheetEdit.Reached)] = Before with { Powers = [new("Fire", true)] },
            [nameof(SheetEdit.Adjustments)] = Before with { Adjustments = new Dictionary<CosmereNumber, int> { [CosmereNumber.Focus] = 1 } },
        };

        using var scope = new AssertionScope();
        typeof(SheetEdit).GetProperties().Select(p => p.Name).Should().BeSubsetOf(changed.Keys, "a new value gets its line");
        CosmereChanges.Between(Before, Before with { }, MadeUpRulebook.Book).Should().BeEmpty();
        foreach (var (name, after) in changed)
            CosmereChanges.Between(Before, after, MadeUpRulebook.Book).Should().NotBeEmpty(name);
    }

    [Fact]
    public void With_a_secret_item_everyone_reads_only_what_it_can_not_explain()
    {
        var before = Before with { Equipment = [new("Odd ring", Secret: true)] };
        var after = before with
        {
            Purpose = "To sail",
            Equipment = [new("Lamp")],
            Adjustments = new Dictionary<CosmereNumber, int> { [CosmereNumber.Deflect] = 2 },
        };

        var texts = CosmereChanges.Texts(before, after, MadeUpRulebook.Book, "The ring was too strong");

        using var scope = new AssertionScope();
        texts.Open.Should().Contain("To sail").And.Contain("Lamp").And.NotContainAny("ring", "Deflect");
        texts.Secret.Should().Contain("Odd ring").And.Contain("Deflect").And.Contain("The ring was too strong").And.NotContain("Lamp");
    }
}