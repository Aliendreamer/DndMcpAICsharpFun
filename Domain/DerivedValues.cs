namespace DndMcpAICsharpFun.Domain;

/// <summary>What the level-up engine itself wrote the last time it rebuilt the sheet: ability totals, maximum hit
/// points and the lists it owns (feature names only). A player's hand edit is whatever the saved sheet has that this
/// does not, or lacks that this has. Absent on older saves, which are then assumed to hold no hand edits.</summary>
public sealed class DerivedValues
{
    public int Str { get; set; }
    public int Dex { get; set; }
    public int Con { get; set; }
    public int Int { get; set; }
    public int Wis { get; set; }
    public int Cha { get; set; }
    public int MaxHitPoints { get; set; }

    /// <summary>Null on saves made before these were recorded: no spell hand edit is assumed for them.</summary>
    public int? SpellSaveDC { get; set; }
    public int? SpellAttackBonus { get; set; }
    public int[]? SpellSlots { get; set; }
    /// <summary>Armour class, speed and initiative as written (hand adjustment included). Null for a hero the app does not
    /// work them out for, and on older saves: no hand edit is assumed then.</summary>
    public int? ArmorClass { get; set; }
    public int? Speed { get; set; }
    public int? Initiative { get; set; }

    /// <summary>What Unarmored Movement adds to the speed without armour and shield (magic items counted), so the editor can
    /// follow a change of armour without the class table.</summary>
    public int UnarmoredMovement { get; set; }
    public List<string> Features { get; set; } = [];
    public List<string> Spells { get; set; } = [];
    public List<string> Armor { get; set; } = [];
    public List<string> Weapons { get; set; } = [];
    public List<string> Tools { get; set; } = [];
    public List<string> Skills { get; set; } = [];
    public List<string> Languages { get; set; } = [];

    /// <summary>"How it is worked out" texts the replay wrote for the ability scores ("STR".."CHA") and "maxHp".</summary>
    public Dictionary<string, string> Breakdowns { get; set; } = new();

    /// <summary>What the attuned or carried magic items add to the armour class (written by the replay).</summary>
    public int ItemArmorClass { get; set; }
}
