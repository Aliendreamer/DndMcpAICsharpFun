using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.CharacterAdvice;

/// <summary>SpellList null and HighestLevel 0 = learns no spells.</summary>
public sealed record SpellAccess(string? SpellList, int HighestLevel)
{
    private static readonly SpellAccess None = new(null, 0);

    /// <summary>Which class's spell list this class level learns from, and the highest spell level that class
    /// level alone can learn: Warlock by pact slot level, third casters by their own slots with the Wizard list,
    /// other casters by their own slots, non-casters none.</summary>
    public static SpellAccess For(ClassLevel c, DndVersion edition)
    {
        var type = MulticlassSpellcasting.Classify(c);
        if (type == CasterType.None) return None;

        var highest = type == CasterType.Pact
            ? MulticlassSpellcasting.WarlockPact([c])?.SlotLevel ?? 0
            : HighestSlotLevel(MulticlassSlotTableSeeder.SlotsForCasterLevel(
                MulticlassSpellcasting.ResolveSlotSource([c], edition), edition));
        if (highest == 0) return None;

        return new SpellAccess(type == CasterType.Third ? "Wizard" : c.Class, highest);
    }

    private static int HighestSlotLevel(IReadOnlyList<int> slots)
    {
        for (var i = slots.Count - 1; i >= 0; i--)
            if (slots[i] > 0) return i + 1;
        return 0;
    }
}