using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain;

public sealed class CharacterSheet : IJsonOnDeserialized
{
    /// <summary>The stored sheet can't be read, so this empty one stands in for it. It must never be saved over the hero.
    /// A copy made through JSON loses the mark.</summary>
    [JsonIgnore] public bool Unreadable { get; init; }

    /// <summary>Secret items were taken out for someone who may not see them, so it must never be saved over the hero.
    /// A copy made through JSON loses the mark.</summary>
    [JsonIgnore] public bool Filtered { get; set; }

    public string Race { get; set; } = "";

    /// <summary>Source of truth for the character's class(es). One entry per class taken.</summary>
    public List<ClassLevel> Classes { get; set; } = [];

    [JsonIgnore] public string Class => Classes.Count > 0 ? Classes[0].Class : "";
    [JsonIgnore] public string Subclass => Classes.Count > 0 ? Classes[0].Subclass : "";
    [JsonIgnore] public int Level => Classes.Sum(c => c.Level);

    public string Background { get; set; } = "";
    public string Alignment { get; set; } = "";
    public int ExperiencePoints { get; set; }

    public int Strength { get; set; }
    public int Dexterity { get; set; }
    public int Constitution { get; set; }
    public int Intelligence { get; set; }
    public int Wisdom { get; set; }
    public int Charisma { get; set; }

    public int MaxHitPoints { get; set; }

    /// <summary>Hit points a player added or removed by hand on a hero the level-up engine rebuilds; the replay adds
    /// it to the computed maximum so the hand edit survives the next level.</summary>
    public int MaxHpAdjustment { get; set; }
    public int CurrentHitPoints { get; set; }
    public int ArmorClass { get; set; }
    public int Speed { get; set; }
    public int Initiative { get; set; }

    /// <summary>Armour class, speed and initiative a player typed on a hero the app works them out for, as the difference
    /// from the worked-out number (like <see cref="MaxHpAdjustment"/>); the replay adds it back.</summary>
    public int ArmorClassAdjustment { get; set; }
    public int SpeedAdjustment { get; set; }
    public int InitiativeAdjustment { get; set; }
    public static int ProficiencyBonusForLevel(int level) => 2 + (Math.Max(1, level) - 1) / 4;

    /// <summary>What attuned magic items add to the proficiency bonus (the level-up engine writes it on every replay).</summary>
    public int ItemProficiencyBonus { get; set; }
    [JsonIgnore] public int ProficiencyBonus => ProficiencyBonusForLevel(Level) + ItemProficiencyBonus;

    public string SpellcastingAbility { get; set; } = "";
    public int SpellSaveDC { get; set; }
    public int SpellAttackBonus { get; set; }
    public int[] SpellSlots { get; set; } = new int[9];

    /// <summary>Spell save DC, attack bonus and slots a player typed on a hero the level-up engine rebuilds, as the
    /// difference from what the engine computes (like <see cref="MaxHpAdjustment"/>); the replay adds them back so a
    /// +1 from an item survives the next level.</summary>
    public int SpellSaveDcAdjustment { get; set; }
    public int SpellAttackAdjustment { get; set; }
    public int[] SpellSlotAdjustment { get; set; } = new int[9];
    public int[] UsedSpellSlots { get; set; } = new int[9];
    public List<string> SpellsKnown { get; set; } = [];

    public List<string> ArmorProficiencies { get; set; } = [];
    public List<string> WeaponProficiencies { get; set; } = [];
    public List<string> ToolProficiencies { get; set; } = [];
    public List<string> Languages { get; set; } = [];
    public List<string> SkillProficiencies { get; set; } = [];

    public List<CharacterFeature> Features { get; set; } = [];
    [JsonConverter(typeof(EquipmentLinesConverter))]
    public List<EquipmentLine> Equipment { get; set; } = [];

    /// <summary>The equipment names for what needs no quantity: trimmed, without blanks, each once.</summary>
    [JsonIgnore]
    public IReadOnlyList<string> EquipmentNames =>
        [.. Equipment.Select(l => l.Name?.Trim() ?? "").Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase)];

    /// <summary>The names of the equipment items the hero is attuned to (at most <see cref="MaxAttunedItems"/>); a magic item
    /// that needs attunement gives its bonuses only while it is listed here.</summary>
    public List<string> AttunedItems { get; set; } = [];
    public const int MaxAttunedItems = 3;

    /// <summary>How many items the hero may be attuned to: three, more for an Artificer of level 10 (four), 14 (five) or
    /// 18 (six), and four for a 2024 Thief from level 13 (Use Magic Device).</summary>
    public int AttunementLimit(DndVersion edition) => Classes.Aggregate(MaxAttunedItems, (limit, c) => Math.Max(limit,
        string.Equals(c.Class, "Artificer", StringComparison.OrdinalIgnoreCase)
            ? c.Level switch { >= 18 => 6, >= 14 => 5, >= 10 => 4, _ => MaxAttunedItems }
            : edition == DndVersion.Edition2024 && c.Level >= 13
                && string.Equals(c.Subclass, "Thief", StringComparison.OrdinalIgnoreCase) ? 4 : MaxAttunedItems));
    public Dictionary<string, string> ResolvedChoices { get; set; } = new();

    public WornArmor WornArmor { get; set; } = new();

    /// <summary>Scores before origin and level-up increases (practice heroes); null for older heroes.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public AbilityScores? BaseScores { get; set; }

    /// <summary>Species, background and how the scores were set; null for older heroes.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HeroOrigin? Origin { get; set; }

    /// <summary>One entry per level taken; replayed by the engine. Empty for older heroes.</summary>
    public List<LevelStep> LevelHistory { get; set; } = [];

    /// <summary>Frozen sheet an imported hero started from; null for practice heroes. Never nested further.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CharacterSheet? Baseline { get; set; }

    /// <summary>List items the player added or removed by hand on a hero the level-up engine rebuilds; the replay lays
    /// them over the rebuilt lists.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HandEditedLists? HandEdits { get; set; }

    /// <summary>The values the level-up engine last wrote; the hand-edit check compares the saved sheet with it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DerivedValues? Derived { get; set; }

    public static int Modifier(int score) => (int)Math.Floor((score - 10) / 2.0);
    public static string ModifierStr(int score)
    {
        var m = Modifier(score);
        return m >= 0 ? $"+{m}" : $"{m}";
    }

    // Legacy deserialization sinks: pre-multiclass HeroSnapshot rows wrote flat "Class"/"Subclass"/"Level".
    // The [JsonIgnore] derived getters shadow those keys from [JsonExtensionData], so capture them here.
    // Set-only (no getter) => deserialized but never re-serialized. Consumed in OnDeserialized.
    private string? _legacyClass;
    private string? _legacySubclass;
    private int? _legacyLevel;

    [JsonInclude, JsonPropertyName("Class")]
    internal string LegacyClassSink { set => _legacyClass = value; }
    [JsonInclude, JsonPropertyName("Subclass")]
    internal string LegacySubclassSink { set => _legacySubclass = value; }
    [JsonInclude, JsonPropertyName("Level")]
    internal int LegacyLevelSink { set => _legacyLevel = value; }

    void IJsonOnDeserialized.OnDeserialized()
    {
        Classes ??= []; // a file may say "Classes": null
        // Tolerant migration: legacy single-class snapshots have flat "Class"/"Level" and no "Classes".
        // Back-fill a one-entry list, only when Classes is empty AND a flat class name was present.
        if (Classes.Count == 0 && !string.IsNullOrWhiteSpace(_legacyClass))
            Classes.Add(new ClassLevel
            {
                Class = _legacyClass,
                Subclass = _legacySubclass ?? "",
                Level = _legacyLevel ?? 1,
            });
    }

    /// <summary>Sets the character to a single class (the common non-multiclass path).</summary>
    public void SetSingleClass(string @class, string subclass, int level)
        => Classes = [new ClassLevel { Class = @class, Subclass = subclass, Level = level }];
}

public sealed class CharacterFeature
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}

public sealed class ClassLevel
{
    public string Class { get; set; } = "";
    public int Level { get; set; }
    public string Subclass { get; set; } = "";
}

public sealed class WornArmor
{
    /// <summary>PHB armor name (see ArmorCatalog); empty or "None" = unarmored.</summary>
    public string ArmorName { get; set; } = "";
    public bool Shield { get; set; }
    public int MagicBonus { get; set; }
}