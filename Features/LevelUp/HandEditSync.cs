using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>Keeps a player's hand edits to the engine-rebuilt lists across replays: <see cref="Snapshot"/> records
/// what the engine wrote; <see cref="Capture"/> compares the saved sheet with that record (never with a fresh replay,
/// which can differ when the book data changed); <see cref="Apply"/> lays the recorded edits over a rebuilt sheet.</summary>
internal static class HandEditSync
{
    private static readonly (string Key, Func<CharacterSheet, List<string>> Get, Func<DerivedValues, List<string>> Was)[] Lists =
    [
        ("Spells", s => s.SpellsKnown, d => d.Spells),
        ("Armor", s => s.ArmorProficiencies, d => d.Armor),
        ("Weapons", s => s.WeaponProficiencies, d => d.Weapons),
        ("Tools", s => s.ToolProficiencies, d => d.Tools),
        ("Skills", s => s.SkillProficiencies, d => d.Skills),
        ("Languages", s => s.Languages, d => d.Languages),
    ];

    private static bool Same(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    /// <summary>A hero with a level history is managed by the level-up engine: the values it computes are read-only.</summary>
    public static bool IsEngineManaged(CharacterSheet? sheet) => sheet is { LevelHistory.Count: > 0 };

    /// <summary>The engine-owned values of a freshly rebuilt sheet.</summary>
    public static DerivedValues Snapshot(CharacterSheet w) => new()
    {
        Str = w.Strength, Dex = w.Dexterity, Con = w.Constitution, Int = w.Intelligence, Wis = w.Wisdom, Cha = w.Charisma,
        MaxHitPoints = w.MaxHitPoints,
        SpellSaveDC = w.SpellSaveDC, SpellAttackBonus = w.SpellAttackBonus, SpellSlots = [.. w.SpellSlots],
        Features = [.. w.Features.Select(f => f.Name)],
        Spells = [.. w.SpellsKnown], Armor = [.. w.ArmorProficiencies], Weapons = [.. w.WeaponProficiencies],
        Tools = [.. w.ToolProficiencies], Skills = [.. w.SkillProficiencies], Languages = [.. w.Languages],
    };

    public static void Apply(CharacterSheet w)
    {
        if (w.HandEdits is not { } h) return;
        foreach (var f in h.AddedFeatures)
            if (!w.Features.Any(x => Same(x.Name, f.Name)))
                w.Features.Add(new CharacterFeature { Name = f.Name, Description = f.Description });
        w.Features.RemoveAll(f => h.RemovedFeatures.Any(r => Same(r, f.Name)));
        foreach (var (key, get, _) in Lists)
        {
            var list = get(w);
            foreach (var item in h.Added.GetValueOrDefault(key) ?? [])
                if (!list.Any(x => Same(x, item))) list.Add(item);
            var removed = h.Removed.GetValueOrDefault(key) ?? [];
            list.RemoveAll(x => removed.Any(r => Same(r, x)));
        }
    }

    /// <summary>The classes, subclasses and levels of a hero with a level history are the history itself: whatever the
    /// Sheet tab sent for them is replaced by the saved ones (the Level up tab is where they change).</summary>
    public static void LockClasses(CharacterSheet edited, CharacterSheet? stored)
    {
        if (stored is null || stored.LevelHistory.Count == 0) return;
        edited.Classes = [.. stored.Classes.Select(c => new ClassLevel { Class = c.Class, Level = c.Level, Subclass = c.Subclass })];
    }

    /// <summary>Lays the stored spell save DC, attack bonus and slot adjustments over the engine's computed values.</summary>
    public static void ApplySpellAdjustments(CharacterSheet w)
    {
        w.SpellSaveDC += w.SpellSaveDcAdjustment;
        w.SpellAttackBonus += w.SpellAttackAdjustment;
        var adjust = w.SpellSlotAdjustment ?? [];
        for (var i = 0; i < w.SpellSlots.Length && i < adjust.Length; i++)
            w.SpellSlots[i] = Math.Max(0, w.SpellSlots[i] + adjust[i]);
    }

    /// <summary>Adds what the player typed over the engine's last output (DC, attack bonus, slots) to the stored
    /// adjustments of <paramref name="adjusted"/>, a copy of <paramref name="saved"/>.</summary>
    public static void CaptureSpellStats(CharacterSheet adjusted, CharacterSheet saved, DerivedValues was)
    {
        if (was.SpellSaveDC is { } dc) adjusted.SpellSaveDcAdjustment += saved.SpellSaveDC - dc;
        if (was.SpellAttackBonus is { } attack) adjusted.SpellAttackAdjustment += saved.SpellAttackBonus - attack;
        if (was.SpellSlots is not { } slots) return;
        var adjust = adjusted.SpellSlotAdjustment is { Length: 9 } a ? a : new int[9];
        for (var i = 0; i < 9 && i < slots.Length && i < saved.SpellSlots.Length; i++)
            adjust[i] += saved.SpellSlots[i] - slots[i];
        adjusted.SpellSlotAdjustment = adjust;
    }

    /// <summary>The same for a typed armour class, speed and initiative; the engine adds them back where it works them out.</summary>
    public static void CaptureBasics(CharacterSheet adjusted, CharacterSheet saved, DerivedValues was)
    {
        if (was.ArmorClass is { } ac) adjusted.ArmorClassAdjustment += saved.ArmorClass - ac;
        if (was.Speed is { } speed) adjusted.SpeedAdjustment += saved.Speed - speed;
        if (was.Initiative is { } initiative) adjusted.InitiativeAdjustment += saved.Initiative - initiative;
    }

    /// <summary>The edit record after taking the saved sheet's differences from <paramref name="derived"/> (what the engine
    /// last wrote) into account; null when no edits remain.</summary>
    public static HandEditedLists? Capture(CharacterSheet saved, DerivedValues derived)
    {
        var h = Clone(saved.HandEdits);

        foreach (var f in saved.Features.Where(f => !derived.Features.Any(x => Same(x, f.Name))))
        {
            h.RemovedFeatures.RemoveAll(r => Same(r, f.Name));
            h.AddedFeatures.RemoveAll(a => Same(a.Name, f.Name));
            h.AddedFeatures.Add(new CharacterFeature { Name = f.Name, Description = f.Description });
        }
        foreach (var name in derived.Features.Where(n => !saved.Features.Any(x => Same(x.Name, n))))
        {
            h.AddedFeatures.RemoveAll(a => Same(a.Name, name));
            if (!h.RemovedFeatures.Any(r => Same(r, name))) h.RemovedFeatures.Add(name);
        }

        foreach (var (key, get, was) in Lists)
        {
            var have = get(saved);
            var wrote = was(derived);
            var added = h.Added.TryGetValue(key, out var a) ? a : h.Added[key] = [];
            var removed = h.Removed.TryGetValue(key, out var r) ? r : h.Removed[key] = [];
            foreach (var item in have.Where(i => !wrote.Any(x => Same(x, i))))
            {
                removed.RemoveAll(x => Same(x, item));
                added.RemoveAll(x => Same(x, item));
                added.Add(item);
            }
            foreach (var item in wrote.Where(i => !have.Any(x => Same(x, i))))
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
