using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Features.Bastions;

// The Bastion code's closed vocabularies. Text from the book data or from saved JSON is parsed into these once, at the
// boundary (BastionDataSource, the JSON columns); nothing compares such text afterwards.

/// <summary>What a facility prerequisite asks for. Anything the data names that is not one of these is <see cref="Other"/>.</summary>
public enum PrerequisiteKind { Focus, Expertise, FightingStyle, Other }

/// <summary>The spellcasting focus a class gives (a prerequisite may also accept any focus).</summary>
public enum FocusKind { Arcane, Holy, Druid, Tool }

/// <summary>The size of a facility. Saved as its name ("Cramped"), so older rows load unchanged.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FacilitySpace { Cramped, Roomy, Vast }

/// <summary>The kind of order a special facility takes. Saved as its name in a turn's record.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BastionOrder { Craft, Empower, Harvest, Maintain, Recruit, Research, Trade }

public enum FacilityType { Basic, Special }

/// <summary>The one place that words the Bastion kinds for the pages and messages.</summary>
public static class BastionKindText
{
    public const string AnyFocusLabel = "any";

    public static string Label(this FacilitySpace s) => s.ToString();

    public static string Label(this BastionOrder o) => o.ToString();

    public static string Label(this FocusKind f) => f.ToString().ToLowerInvariant();

    public static string Label(this FacilityType t) => t.ToString();

    public static string Label(this PrerequisiteKind k) => k switch
    {
        PrerequisiteKind.Focus => "Spellcasting focus",
        PrerequisiteKind.Expertise => "Expertise",
        PrerequisiteKind.FightingStyle => "Fighting Style",
        _ => "Other",
    };

    public static bool TryParse(string? text, out FacilitySpace space) => Enum.TryParse(text?.Trim(), true, out space) && Enum.IsDefined(space);

    public static bool TryParse(string? text, out BastionOrder order) => Enum.TryParse(text?.Trim(), true, out order) && Enum.IsDefined(order);

    public static bool TryParse(string? text, out FocusKind focus) => Enum.TryParse(text?.Trim(), true, out focus) && Enum.IsDefined(focus);

    /// <summary>The prerequisite kind the data's text names; <see cref="PrerequisiteKind.Other"/> for anything else.</summary>
    public static PrerequisiteKind ParseKind(string? text) =>
        Enum.TryParse<PrerequisiteKind>(text?.Trim(), true, out var kind) && Enum.IsDefined(kind) ? kind : PrerequisiteKind.Other;
}

/// <summary>Rarity names are data (they come from the Magic Item Crafting table); this is the one place they are compared.</summary>
public static class Rarity
{
    public static bool Same(string? a, string? b) => string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
}
