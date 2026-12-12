using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>Keeps a player's hand edits to the engine-rebuilt lists across replays: <see cref="Apply"/> lays the
/// recorded edits over a rebuilt sheet; <see cref="Capture"/> records what the saved sheet has that its own replay
/// lacks (added) and what the replay has that the saved sheet lacks (removed).</summary>
internal static class HandEditSync
{
    private static readonly (string Key, Func<CharacterSheet, List<string>> Get)[] Lists =
    [
        ("Spells", s => s.SpellsKnown),
        ("Armor", s => s.ArmorProficiencies),
        ("Weapons", s => s.WeaponProficiencies),
        ("Tools", s => s.ToolProficiencies),
        ("Skills", s => s.SkillProficiencies),
        ("Languages", s => s.Languages),
    ];

    private static bool Same(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    public static void Apply(CharacterSheet w)
    {
        if (w.HandEdits is not { } h) return;
        foreach (var f in h.AddedFeatures)
            if (!w.Features.Any(x => Same(x.Name, f.Name)))
                w.Features.Add(new CharacterFeature { Name = f.Name, Description = f.Description });
        w.Features.RemoveAll(f => h.RemovedFeatures.Any(r => Same(r, f.Name)));
        foreach (var (key, get) in Lists)
        {
            var list = get(w);
            foreach (var item in h.Added.GetValueOrDefault(key) ?? [])
                if (!list.Any(x => Same(x, item))) list.Add(item);
            var removed = h.Removed.GetValueOrDefault(key) ?? [];
            list.RemoveAll(x => removed.Any(r => Same(r, x)));
        }
    }

    /// <summary>The edit record after taking the saved sheet's differences from <paramref name="replayed"/> (the replay of
    /// the saved sheet's own history, edits applied) into account; null when no edits remain.</summary>
    public static HandEditedLists? Capture(CharacterSheet saved, CharacterSheet replayed)
    {
        var h = Clone(saved.HandEdits);

        foreach (var f in saved.Features.Where(f => !replayed.Features.Any(x => Same(x.Name, f.Name))))
        {
            h.RemovedFeatures.RemoveAll(r => Same(r, f.Name));
            h.AddedFeatures.RemoveAll(a => Same(a.Name, f.Name));
            h.AddedFeatures.Add(new CharacterFeature { Name = f.Name, Description = f.Description });
        }
        foreach (var f in replayed.Features.Where(f => !saved.Features.Any(x => Same(x.Name, f.Name))))
        {
            h.AddedFeatures.RemoveAll(a => Same(a.Name, f.Name));
            if (!h.RemovedFeatures.Any(r => Same(r, f.Name))) h.RemovedFeatures.Add(f.Name);
        }

        foreach (var (key, get) in Lists)
        {
            var have = get(saved);
            var rebuilt = get(replayed);
            var added = h.Added.TryGetValue(key, out var a) ? a : h.Added[key] = [];
            var removed = h.Removed.TryGetValue(key, out var r) ? r : h.Removed[key] = [];
            foreach (var item in have.Where(i => !rebuilt.Any(x => Same(x, i))))
            {
                removed.RemoveAll(x => Same(x, item));
                added.RemoveAll(x => Same(x, item));
                added.Add(item);
            }
            foreach (var item in rebuilt.Where(i => !have.Any(x => Same(x, i))))
            {
                added.RemoveAll(x => Same(x, item));
                if (!removed.Any(x => Same(x, item))) removed.Add(item);
            }
        }
        return h.IsEmpty ? null : h;
    }

    private static HandEditedLists Clone(HandEditedLists? h) => h is null ? new() : new()
    {
        AddedFeatures = [.. h.AddedFeatures.Select(f => new CharacterFeature { Name = f.Name, Description = f.Description })],
        RemovedFeatures = [.. h.RemovedFeatures],
        Added = h.Added.ToDictionary(kv => kv.Key, kv => kv.Value.ToList()),
        Removed = h.Removed.ToDictionary(kv => kv.Key, kv => kv.Value.ToList()),
    };
}
