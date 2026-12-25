using System.Collections;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Mcp;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>What a hero file held: the checked values, or the one plain message why it was refused.
/// <see cref="State"/> is null for a file without one: the hero starts with the sheet's hit points and nothing spent.</summary>
public sealed record HeroImport(string? Name, DndVersion Edition, CharacterSheet? Sheet, string? Error, HeroState? State = null);

/// <summary>The hero file format (<c>dnd-hero</c> version 1): writing, and reading with every check. Never logs content.</summary>
public static class HeroJson
{
    public const string FormatName = "dnd-hero";
    public const int FormatVersion = 1;
    public const int MaxFileBytes = 256 * 1024;
    public const int MaxNameLength = 100;
    public const int MaxJsonDepth = 32;
    public const int MinLevel = 1, MaxLevel = 20;
    public const int MinAbility = 1, MaxAbility = 30;
    public const int MinClassLevel = 1;
    public const int MinMaxHitPoints = 1;
    public const int MinArmorClass = 1, MaxArmorClass = 40;

    public const string NotJsonError = "The file is not valid JSON.";
    public const string TooBigError = "The file is larger than 256 KB.";
    public const string WrongFormatError = "This is not a hero file (format must be \"dnd-hero\").";
    public const string WrongVersionError = "This hero file has a version this app cannot read (expected 1).";
    public const string EditionError = "The edition must be exactly \"2014\" or \"2024\".";
    public const string NameError = "The hero needs a name of 1 to 100 characters.";
    public const string SheetMissingError = "The file has no character sheet.";
    public const string SheetBadError = "The character sheet could not be read.";
    public const string LevelError = "The total level must be between 1 and 20.";
    public const string ClassLevelError = "Every class level must be at least 1.";
    public const string AbilityError = "Ability scores must be between 1 and 30.";
    public const string HitPointsError = "Max hit points must be at least 1.";
    public const string BrokenListError = "The sheet has an empty or broken list: ";
    public const string SlotsError = "Spell slots must be 9 values from 0 to 99 (adjustments from -99 to 99).";
    public const int SlotCount = 9, MaxSlots = 99;
    public const string ArmorClassError = "Armor class must be between 1 and 40.";
    public const string NulError = "The file holds a character that cannot be saved.";
    public const string EquipmentError =
        "Every equipment quantity must be a whole number from 1 to 9999, and every weight from 0 to 100000 pounds.";

    public const string StateError = "The hero's current state in the file could not be read, or a value in it is out of range.";

    /// <summary>The die sizes a state may have spent.</summary>
    private static readonly int[] HitDieSizes = [4, 6, 8, 10, 12, 20];

    private const int MaxUsedFeatures = 200, MaxKeyLength = 100, MaxItemCharges = 200;

    private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };

    /// <summary>With a <paramref name="state"/>, the sheet in the file carries its current hit points (at most the maximum)
    /// and the rest goes into the optional <c>state</c> object, so the format reads both ways.</summary>
    public static string Write(string name, DndVersion edition, CharacterSheet sheet, HeroState? state = null)
    {
        // Only the charges of items the file holds go into it.
        var charges = state is null ? [] : ItemChargeRules.Fit(state.ItemCharges, sheet);
        if (state is not null)
        {
            sheet = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
            sheet.CurrentHitPoints = WithinMaximum(state.CurrentHp, sheet);
        }

        var file = new HeroFile(FormatName, FormatVersion, name,
            edition == DndVersion.Edition2024 ? McpEditionRules.Edition2024Text : McpEditionRules.Edition2014Text, sheet,
            state is null
                ? null
                : new StateFile(state.TempHp, state.UsedSlots, state.UsedPactSlots, state.SpentHitDice, state.Exhaustion,
                    state.UsedFeatures.Count > 0 ? state.UsedFeatures : null,
                    state.OwnCounters.Count > 0 ? state.OwnCounters : null,
                    state.Coins.Total > 0 ? state.Coins : null,
                    charges.Count > 0 ? charges : null));
        return JsonSerializer.Serialize(file, WriteOptions);
    }

    private static int WithinMaximum(int hp, CharacterSheet sheet) => Math.Clamp(hp, 0, Math.Max(0, sheet.MaxHitPoints));

    /// <summary>The file's state within the limits of the table; false when it cannot be read or is out of them.</summary>
    private static bool TryReadState(JsonElement root, CharacterSheet sheet, out HeroState? state)
    {
        state = null;
        if (!root.TryGetProperty("state", out var el) || el.ValueKind == JsonValueKind.Null) return true;
        if (el.ValueKind != JsonValueKind.Object) return false;

        StateFile? file;
        try { file = el.Deserialize<StateFile>(); }
        catch (Exception e) when (e is JsonException or ArgumentException) { return false; }
        if (file is null) return false;

        var slots = file.UsedSlots ?? new int[HeroState.SlotLevels];
        var dice = file.SpentHitDice ?? [];
        var used = file.UsedFeatures ?? [];
        var own = file.OwnCounters ?? [];
        var coins = file.Coins ?? new Coins();
        var charges = file.ItemCharges ?? [];
        if (HasNul(el) || !CountersOk(used, own) || !ChargesOk(charges)
            || Enum.GetValues<Coin>().Any(c => coins.Of(c) is < 0 or > Coins.Max)
            || file.TempHp is < 0 or > HeroStateRules.MaxAmount
            || !SlotsOk(slots, 0)
            || file.UsedPactSlots is < 0 or > MaxSlots
            || dice.Any(d => !HitDieSizes.Contains(d.Key) || d.Value is < 0 or > MaxSlots)
            || file.Exhaustion is < 0 or > HeroStateRules.MaxExhaustion)
            return false;

        state = new HeroState
        {
            CurrentHp = WithinMaximum(sheet.CurrentHitPoints, sheet),
            TempHp = file.TempHp,
            UsedSlots = slots,
            UsedPactSlots = file.UsedPactSlots,
            SpentHitDice = dice,
            Exhaustion = file.Exhaustion,
            UsedFeatures = used,
            Coins = coins,
            ItemCharges = ItemChargeRules.Fit(charges, sheet),
            // New ids: one from a file could be the key of a counter of the books.
            OwnCounters = [.. own.Select(c => c with { Id = FeatureUseRules.NewOwnId() })],
        };
        return true;
    }

    private static bool ChargesOk(List<ItemChargeState> charges) =>
        charges.Count <= MaxItemCharges
        && charges.All(i => i is { Name: not null, Copies: not null }
                            && i.Copies.Count <= EquipmentLine.MaxQuantity
                            && i.Copies.All(c => c is { Spent: >= 0 and <= HeroStateRules.MaxAmount }));

    private static bool CountersOk(Dictionary<string, FeatureSpent> used, List<OwnCounter> own) =>
        used.Count <= MaxUsedFeatures
        && used.All(u => u.Key.Length is > 0 and <= MaxKeyLength && u.Value is not null
                         && u.Value.Used is >= 0 and <= HeroStateRules.MaxAmount
                         && u.Value.WaitRests is >= 0 and <= MaxSlots)
        && own.Count <= FeatureUseRules.MaxOwnCounters
        && own.All(c => c is { Id.Length: > 0 and <= MaxKeyLength, Name: not null, ShortRest: not null, LongRest: not null }
                        && FeatureUseRules.CheckOwn(c.Name, c.Max, c.ShortRest, c.LongRest) == StepRefusal.None
                        && c.Used >= 0 && c.Used <= c.Max)
        && own.Select(c => c.Id).Distinct().Count() == own.Count;

    public static HeroImport Read(string json)
    {
        if (json is null || Encoding.UTF8.GetByteCount(json) > MaxFileBytes) return Refuse(TooBigError);
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = MaxJsonDepth });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return Refuse(WrongFormatError);

            if (!TryString(root, "format", out var format) || format != FormatName) return Refuse(WrongFormatError);
            if (!root.TryGetProperty("version", out var ver) || ver.ValueKind != JsonValueKind.Number
                || !ver.TryGetInt32(out var version) || version != FormatVersion) return Refuse(WrongVersionError);

            root.TryGetProperty("edition", out var ed);
            if (!McpEditionRules.TryParse(ed.ValueKind == JsonValueKind.Undefined ? null : ed, out var edition, out _))
                return Refuse(EditionError);

            var name = TryString(root, "name", out var n) ? n?.Trim() : null;
            if (string.IsNullOrEmpty(name) || name.Length > MaxNameLength) return Refuse(NameError);

            if (!root.TryGetProperty("sheet", out var sheetEl) || sheetEl.ValueKind is JsonValueKind.Null)
                return Refuse(SheetMissingError);
            if (sheetEl.ValueKind != JsonValueKind.Object) return Refuse(SheetBadError);
            if (name.Contains('\0') || HasNul(sheetEl)) return Refuse(NulError);
            // Checked in the file itself: reading the sheet mends or drops what is wrong in a line.
            if (CheckEquipment(sheetEl) is { } equipment) return Refuse(equipment);
            CharacterSheet? sheet;
            try { sheet = sheetEl.Deserialize<CharacterSheet>(); }
            catch (JsonException) { return Refuse(SheetBadError); }
            if (sheet is null) return Refuse(SheetBadError);

            var problem = Normalize(sheet) ?? CheckSheet(sheet);
            if (problem is not null) return Refuse(problem);
            if (!TryReadState(root, sheet, out var state)) return Refuse(StateError);
            // An imported hero starts with no edit history: the level-up replay builds its own on the first level.
            sheet.Baseline = null;
            sheet.HandEdits = null;
            sheet.Derived = null;
            sheet.LevelHistory = [];
            // With classes but no history, a kept origin or starting scores would make the replay rebuild the hero from
            // level 0 and wipe its classes; without them the hero levels up from its sheet like one made before histories.
            if (sheet.Classes.Count > 0) { sheet.Origin = null; sheet.BaseScores = null; }
            return new HeroImport(name, edition, sheet, null, state);
        }
        catch (JsonException) { return Refuse(NotJsonError); }
        catch (InvalidOperationException) { return Refuse(SheetBadError); }
        catch (NotSupportedException) { return Refuse(SheetBadError); }
        catch (Exception e) when (e is not OutOfMemoryException) { return Refuse(NotJsonError); }
    }

    private static string? CheckEquipment(JsonElement sheet)
    {
        if (!sheet.TryGetProperty(nameof(CharacterSheet.Equipment), out var lines) || lines.ValueKind != JsonValueKind.Array)
            return null;
        foreach (var line in lines.EnumerateArray())
        {
            if (line.ValueKind == JsonValueKind.Null) return BrokenListError + nameof(CharacterSheet.Equipment);
            if (line.ValueKind == JsonValueKind.String) continue;
            if (line.ValueKind != JsonValueKind.Object) return EquipmentError;
            var named = false;
            foreach (var p in line.EnumerateObject())
            {
                var v = p.Value;
                if (string.Equals(p.Name, nameof(EquipmentLine.Name), StringComparison.OrdinalIgnoreCase))
                    named = v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString());
                if (string.Equals(p.Name, nameof(EquipmentLine.Quantity), StringComparison.OrdinalIgnoreCase)
                    && !(v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var quantity)
                         && quantity is >= 1 and <= EquipmentLine.MaxQuantity))
                    return EquipmentError;
                if (string.Equals(p.Name, nameof(EquipmentLine.Weight), StringComparison.OrdinalIgnoreCase)
                    && v.ValueKind != JsonValueKind.Null
                    && !(v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out var weight)
                         && weight >= 0 && weight <= EquipmentLine.MaxWeight))
                    return EquipmentError;
                if (string.Equals(p.Name, nameof(EquipmentLine.Secret), StringComparison.OrdinalIgnoreCase)
                    && v.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                    return EquipmentError;
            }
            if (!named) return EquipmentError;
        }
        return null;
    }

    private static string? CheckSheet(CharacterSheet s)
    {
        if (s.Classes.Any(c => c.Level < MinClassLevel)) return ClassLevelError;
        if (s.Classes.Any(c => c.Level > MaxLevel)) return LevelError;
        if (s.Level is < MinLevel or > MaxLevel) return LevelError;
        int[] scores = [s.Strength, s.Dexterity, s.Constitution, s.Intelligence, s.Wisdom, s.Charisma];
        if (scores.Any(v => v is < MinAbility or > MaxAbility)) return AbilityError;
        if (s.BaseScores is { } b && new[] { b.Str, b.Dex, b.Con, b.Int, b.Wis, b.Cha }.Any(v => v is < MinAbility or > MaxAbility))
            return AbilityError;
        if (s.MaxHitPoints < MinMaxHitPoints) return HitPointsError;
        if (s.ArmorClass is < MinArmorClass or > MaxArmorClass) return ArmorClassError;
        if (!SlotsOk(s.SpellSlots, 0) || !SlotsOk(s.UsedSpellSlots, 0) || !SlotsOk(s.SpellSlotAdjustment, -MaxSlots))
            return SlotsError;
        return null;
    }

    private static bool SlotsOk(int[] slots, int min) =>
        slots.Length == SlotCount && slots.All(v => v >= min && v <= MaxSlots);

    private static readonly NullabilityInfoContext Nullability = new();

    /// <summary>Walks the sheet and what hangs off it: a missing string becomes "", a missing list or map becomes empty,
    /// and a null element in a list or map is refused (names the property). Optional (nullable) members stay null.</summary>
    private static string? Normalize(object node)
    {
        foreach (var p in node.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (p.GetIndexParameters().Length > 0 || !p.CanRead || !p.CanWrite || p.GetSetMethod() is null) continue;
            var type = p.PropertyType;
            if (type.IsValueType) continue;
            var value = p.GetValue(node);
            if (value is null)
            {
                if (Nullability.Create(p).WriteState == NullabilityState.Nullable) continue;
                value = type == typeof(string) ? "" : type.IsArray ? Array.CreateInstance(type.GetElementType()!, 0) : Activator.CreateInstance(type);
                if (value is null) return BrokenListError + p.Name;
                p.SetValue(node, value);
                continue;
            }
            if (value is string) continue;
            if (value is IDictionary map)
            {
                foreach (DictionaryEntry e in map)
                    if (e.Value is null) return BrokenListError + p.Name;
                continue;
            }
            if (value is IEnumerable items)
            {
                if (value is Array) { if (items.Cast<object?>().Any(i => i is null)) return BrokenListError + p.Name; continue; }
                var list = (IList)value;
                for (var i = 0; i < list.Count; i++)
                {
                    var item = list[i];
                    if (item is null) return BrokenListError + p.Name;
                    if (item is string) continue;
                    if (item.GetType().Assembly == typeof(CharacterSheet).Assembly && Normalize(item) is { } inner) return inner;
                }
                continue;
            }
            if (type.Assembly == typeof(CharacterSheet).Assembly && Normalize(value) is { } nested) return nested;
        }
        return null;
    }

    /// <summary>True when any text or key in the element holds U+0000, which Postgres cannot store.</summary>
    private static bool HasNul(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => e.GetString()!.Contains('\0'),
        JsonValueKind.Array => e.EnumerateArray().Any(HasNul),
        JsonValueKind.Object => e.EnumerateObject().Any(p => p.Name.Contains('\0') || HasNul(p.Value)),
        _ => false,
    };

    private static bool TryString(JsonElement obj, string prop, out string? value)
    {
        value = null;
        if (!obj.TryGetProperty(prop, out var el) || el.ValueKind != JsonValueKind.String) return false;
        value = el.GetString();
        return true;
    }

    private static HeroImport Refuse(string error) => new(null, default, null, error);

    private sealed record HeroFile(
        [property: JsonPropertyName("format")] string Format,
        [property: JsonPropertyName("version")] int Version,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("edition")] string Edition,
        [property: JsonPropertyName("sheet")] CharacterSheet Sheet,
        [property: JsonPropertyName("state"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] StateFile? State);

    /// <summary>The hero's current state in a file; the current hit points stay in the sheet.</summary>
    private sealed record StateFile(
        [property: JsonPropertyName("tempHp")] int TempHp,
        [property: JsonPropertyName("usedSlots")] int[]? UsedSlots,
        [property: JsonPropertyName("usedPactSlots")] int UsedPactSlots,
        [property: JsonPropertyName("spentHitDice")] Dictionary<int, int>? SpentHitDice,
        [property: JsonPropertyName("exhaustion")] int Exhaustion,
        [property: JsonPropertyName("usedFeatures"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        Dictionary<string, FeatureSpent>? UsedFeatures,
        [property: JsonPropertyName("ownCounters"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        List<OwnCounter>? OwnCounters,
        [property: JsonPropertyName("coins"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        Coins? Coins,
        [property: JsonPropertyName("itemCharges"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        List<ItemChargeState>? ItemCharges);
}