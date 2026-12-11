namespace DndMcpAICsharpFun.Features.Combat;

/// <summary>Numbers monsters that share a name so a fight can tell the copies apart.</summary>
public static class MonsterNames
{
    /// <summary>
    /// Returns the joining names with duplicates numbered. A name already present in the fight (plain, or
    /// followed by a number) counts as taken: numbering continues after the highest number present, and a plain
    /// name present counts as number 1. Longer names such as "Goblin Boss" are not copies of "Goblin".
    /// </summary>
    public static IReadOnlyList<string> Number(IReadOnlyList<string> joining, IReadOnlyList<string> present)
    {
        var result = new string[joining.Count];
        foreach (var group in joining.Select((name, index) => (name, index))
                     .GroupBy(x => x.name, StringComparer.OrdinalIgnoreCase))
        {
            var highest = 0;
            foreach (var p in present)
            {
                if (string.Equals(p, group.Key, StringComparison.OrdinalIgnoreCase))
                    highest = Math.Max(highest, 1);
                else if (p.Length > group.Key.Length + 1
                         && p.StartsWith(group.Key + " ", StringComparison.OrdinalIgnoreCase)
                         && int.TryParse(p.AsSpan(group.Key.Length + 1), out var n) && n > 0)
                    highest = Math.Max(highest, n);
            }

            if (highest == 0 && group.Count() == 1)
            {
                result[group.First().index] = group.Key;
                continue;
            }

            var next = highest + 1;
            foreach (var item in group)
                result[item.index] = $"{item.name} {next++}";
        }
        return result;
    }
}