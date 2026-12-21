using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Mcp;

namespace DndMcpAICsharpFun.Features.Campaigns;

/// <summary>What a hero file held: the checked values, or the one plain message why it was refused.</summary>
public sealed record HeroImport(string? Name, DndVersion Edition, CharacterSheet? Sheet, string? Error);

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
    public const string ArmorClassError = "Armor class must be between 1 and 40.";

    private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };

    public static string Write(string name, DndVersion edition, CharacterSheet sheet)
    {
        var file = new HeroFile(FormatName, FormatVersion, name,
            edition == DndVersion.Edition2024 ? "2024" : "2014", sheet);
        return JsonSerializer.Serialize(file, WriteOptions);
    }

    public static HeroImport Read(string json)
    {
        if (json is null || json.Length > MaxFileBytes) return Refuse(TooBigError);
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
            CharacterSheet? sheet;
            try { sheet = sheetEl.Deserialize<CharacterSheet>(); }
            catch (JsonException) { return Refuse(SheetBadError); }
            if (sheet is null) return Refuse(SheetBadError);

            var problem = CheckSheet(sheet);
            return problem is null ? new HeroImport(name, edition, sheet, null) : Refuse(problem);
        }
        catch (JsonException) { return Refuse(NotJsonError); }
        catch (InvalidOperationException) { return Refuse(SheetBadError); }
        catch (NotSupportedException) { return Refuse(SheetBadError); }
    }

    private static string? CheckSheet(CharacterSheet s)
    {
        if (s.Classes.Any(c => c is null || c.Level < MinClassLevel)) return ClassLevelError;
        if (s.Level is < MinLevel or > MaxLevel) return LevelError;
        int[] scores = [s.Strength, s.Dexterity, s.Constitution, s.Intelligence, s.Wisdom, s.Charisma];
        if (scores.Any(v => v is < MinAbility or > MaxAbility)) return AbilityError;
        if (s.MaxHitPoints < MinMaxHitPoints) return HitPointsError;
        if (s.ArmorClass is < MinArmorClass or > MaxArmorClass) return ArmorClassError;
        return null;
    }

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
        [property: JsonPropertyName("sheet")] CharacterSheet Sheet);
}
