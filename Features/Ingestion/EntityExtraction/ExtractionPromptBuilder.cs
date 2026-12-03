using System.Text;

using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

public sealed class ExtractionPromptBuilder(
    IReadOnlyDictionary<EntityType, string>? examples = null)
{
    private readonly IReadOnlyDictionary<EntityType, string> _examples =
        examples ?? new Dictionary<EntityType, string>();

    private const string SizeCodes =
        "Size codes: T=Tiny, S=Small, M=Medium, L=Large, H=Huge, G=Gargantuan. " +
        "Use an array: \"size\": [\"M\"]";

    private const string AlignmentCodes =
        "Alignment codes: L=Lawful, C=Chaotic, G=Good, E=Evil, N=Neutral, U=Unaligned, A=Any. " +
        "Use an array: \"alignment\": [\"L\", \"G\"] for Lawful Good.";

    private const string SchoolCodes =
        "Spell school codes: A=Abjuration, C=Conjuration, D=Divination, E=Enchantment, " +
        "V=Evocation, I=Illusion, N=Necromancy, T=Transmutation. " +
        "Example: \"school\": \"V\"";

    private const string RuleTypeCodes =
        "Rule type codes: C=Core rule, O=Optional rule, V=Variant rule. " +
        "Example: \"ruleType\": \"O\"";

    private const string EntriesGuidance =
        "Produce descriptive text as a JSON `entries` array. " +
        "Plain paragraphs are strings. Named subsections use: " +
        "{\"type\":\"entries\",\"name\":\"Section Name\",\"entries\":[\"...\"]}. " +
        "Lists use: {\"type\":\"list\",\"items\":[\"item1\",\"item2\"]}. " +
        "Use inline tags where appropriate: {@damage 2d8} for damage rolls, " +
        "{@dc 15} for DCs, {@condition prone} for conditions, " +
        "{@item Javelin|PHB} for item references.";

    public string BuildSystemPrompt(string sourceBook, string edition, EntityType type)
    {
        var sb = new StringBuilder();
        sb.AppendLine("You are extracting structured D&D rules data from official rulebook text.");
        sb.AppendLine($"Source book: {sourceBook} ({edition}).");
        sb.AppendLine($"Entity type: {type}.");
        sb.AppendLine();
        sb.AppendLine($"Call the tool `{ToolName(type)}` with a JSON object that conforms exactly to its input_schema.");
        sb.AppendLine("Do not include any prose. The tool's input is the only output we read.");
        sb.AppendLine("If the source text is incomplete or ambiguous, leave optional fields null/absent rather than guessing.");
        sb.AppendLine("The source text may contain OCR artifacts (e.g. 'gons' → 'gods', 'lhe' → 'the'). Use surrounding context to infer the correct meaning.");
        sb.AppendLine("Cross-entity references must use existing slug-style IDs of form `<book-slug>.<type-slug>.<entity-slug>`.");
        sb.AppendLine();
        sb.AppendLine("Do not extract chapter titles, section headings, or table headers as entities. Only extract named, discrete game elements.");
        sb.AppendLine();
        sb.AppendLine(EntriesGuidance);
        sb.AppendLine();
        sb.AppendLine("Type routing guidance:");
        sb.AppendLine("- Use `Lore` for named worldbuilding concepts, cosmology, pantheon overviews, philosophies, and cultural flavour that is not a discrete game entity.");
        sb.AppendLine("- Use `Rule` for mechanical procedures, encounter tables, adventure design guidelines, random tables, and DMing system explanations.");
        sb.AppendLine("- Use `God` only when the entity is a named deity with known alignment and at least one domain.");
        sb.AppendLine("- Use `Plane` only when the entity is a named plane of existence with a defined category (Inner, Outer, Transitive, Material, etc.).");
        sb.AppendLine("- Use `Monster` only when the entity has a stat block with a challenge rating.");
        sb.AppendLine("- Use `Object` for a NON-CREATURE that has a stat block with Armor Class and Hit Points but NO ability scores and NO challenge rating: siege weapons (ballista, cannon, mangonel, ram, trebuchet, siege tower), animated objects, doors, statues, and similar. Prefer `Object` over `Monster` when the thing is not alive.");
        sb.AppendLine();
        sb.AppendLine("IMPORTANT — EntityType classification rules:");
        sb.AppendLine("Valid types: Class, Subclass, Spell, Monster, Object, Race, Subrace, Background, Feat, Item, MagicItem, Weapon, Armor, God, Trap, Condition, DiseasePoison, VehicleMount, BastionFacility, Rule, Lore, Plane, Faction, Location.");
        sb.AppendLine("- Use Subclass for named subclass entries (e.g. Path of Wild Magic, Circle of Spores, Oath of Glory).");
        sb.AppendLine("- Use Spell for any named spell entry with casting time, range, duration, and components.");
        sb.AppendLine("- Use Feat for player feats with prerequisites.");
        sb.AppendLine("- Use Rule for metamagic options, fighting styles, eldritch invocations, maneuvers, and other optional mechanical add-ons.");
        sb.AppendLine("- Use Class ONLY for a full base class entry (e.g. Barbarian, Fighter). Class is a last resort — prefer a more specific type.");
        sb.AppendLine("- Use Faction for named political, religious, or social organisations with membership or hierarchy details (e.g. The Harpers, The Lords' Alliance).");
        sb.AppendLine("- Use Location for named geographic places, settlements, dungeons, planes of existence, or dungeon sites.");
        sb.AppendLine("If uncertain, pick the most specific applicable type over Class.");
        sb.AppendLine();
        sb.AppendLine("IMPORTANT — Entity name casing:");
        sb.AppendLine("Entity names MUST be written in title case following D&D conventions.");
        sb.AppendLine("Capitalize all words except articles and short prepositions " +
                      "(of, the, a, an, in, on, at, to, and, or, but, for, nor) unless they start the name.");
        sb.AppendLine("PDF headings appear in ALL CAPS — you MUST convert them: " +
                      "\"CIRCLE OF SPORES\" → \"Circle of Spores\", \"FIREBALL\" → \"Fireball\".");
        sb.AppendLine("Correct apostrophe-S: \"TASHA'S\" → \"Tasha's\" (not \"Tasha'S\").");
        sb.AppendLine();

        switch (type)
        {
            case EntityType.Spell:
                sb.AppendLine(SchoolCodes);
                sb.AppendLine("Casting time example: \"time\": [{\"number\": 1, \"unit\": \"action\"}]");
                sb.AppendLine("Range example: \"range\": {\"type\": \"point\", \"distance\": {\"type\": \"feet\", \"amount\": 150}}");
                sb.AppendLine("Duration example: \"duration\": [{\"type\": \"instant\"}] or [{\"type\": \"timed\", \"duration\": {\"type\": \"minute\", \"amount\": 1}, \"concentration\": true}]");
                sb.AppendLine("Components: v/s are booleans; m is the material text string, e.g. \"m\": \"a tiny ball of bat guano and sulfur\"");
                break;

            case EntityType.Monster:
                sb.AppendLine(SizeCodes);
                sb.AppendLine(AlignmentCodes);
                sb.AppendLine("Type example: \"type\": {\"type\": \"humanoid\", \"tags\": [\"bullywug\"]}");
                sb.AppendLine("AC example: \"ac\": [15] or \"ac\": [{\"ac\": 17, \"from\": [\"natural armor\"]}]");
                sb.AppendLine("HP example: \"hp\": {\"average\": 11, \"formula\": \"2d8+2\"}");
                sb.AppendLine("Ability scores are flat fields: \"str\": 12, \"dex\": 14, \"con\": 10, \"int\": 8, \"wis\": 10, \"cha\": 8");
                sb.AppendLine("Skills example: \"skill\": {\"perception\": \"+5\", \"stealth\": \"+3\"}");
                sb.AppendLine("CR example: \"cr\": \"1/4\"");
                sb.AppendLine("Traits/actions use entries: \"trait\": [{\"name\": \"Amphibious\", \"entries\": [\"Can breathe air and water.\"]}]");
                sb.AppendLine("keywords: collect the name of each named trait or special ability visible in the stat block (e.g. [\"Pack Tactics\", \"Keen Senses\"]). Use names exactly as they appear in the text. Omit if none.");
                break;

            case EntityType.Object:
                sb.AppendLine("AC example: \"ac\": [15] or \"ac\": [{\"ac\": 17, \"from\": [\"natural armor\"]}]");
                sb.AppendLine("HP example: \"hp\": {\"average\": 50, \"formula\": \"unbroken\"}");
                sb.AppendLine("Damage immunities/resistances/vulnerabilities are string arrays: \"immune\": [\"poison\", \"psychic\"]");
                sb.AppendLine("Attack actions use entries: \"action\": [{\"name\": \"Bolt\", \"entries\": [\"Ranged Weapon Attack: +6 to hit, range 120/480 ft. Hit: 16 (3d10) piercing damage.\"]}]");
                sb.AppendLine("Objects have NO ability scores, NO challenge rating, NO legendary/lair actions — omit those.");
                break;

            case EntityType.Race:
            case EntityType.Subrace:
                sb.AppendLine(SizeCodes);
                sb.AppendLine("Speed example: \"speed\": {\"walk\": 30, \"fly\": 30}");
                sb.AppendLine("Ability bonuses example: \"ability\": [{\"str\": 2, \"dex\": 1}]");
                sb.AppendLine("Language proficiencies example: \"languageProficiencies\": [{\"common\": true, \"anyStandard\": 1}]");
                break;

            case EntityType.God:
                sb.AppendLine(AlignmentCodes);
                sb.AppendLine("Example: \"alignment\": [\"L\", \"G\"] for Lawful Good");
                break;

            case EntityType.Rule:
                sb.AppendLine(RuleTypeCodes);
                break;

            case EntityType.MagicItem:
                sb.AppendLine("If the source text describes multiple tiers of the same item (e.g. +1/+2/+3), extract them as a single entity with a `variants` array.");
                break;

            case EntityType.Trap:
                sb.AppendLine("If the source text describes a group of trap variants (e.g. Simple Pit / Spiked Pit), extract them as a single entity with a `variants` array.");
                sb.AppendLine("trapHazType codes: MECH=Mechanical, MAG=Magical, SMPL=Simple, CMPX=Complex");
                break;
        }

        if (_examples.TryGetValue(type, out var example))
        {
            sb.AppendLine();
            sb.AppendLine("Example output:");
            sb.AppendLine(example);
        }

        return sb.ToString();
    }

    /// <summary>
    /// Builds the content-first system prompt for the discriminated-union extraction path: the model
    /// reads the source text and either picks ONE entity-type branch or declines via "entityType":"none".
    /// </summary>
    public string BuildUnionSystemPrompt(string sourceBook, string edition)
    {
        var sb = new StringBuilder();
        sb.AppendLine("You are extracting structured D&D rules data from official rulebook text.");
        sb.AppendLine($"Source book: {sourceBook} ({edition}).");
        sb.AppendLine();
        sb.AppendLine("Read the SOURCE TEXT and choose exactly ONE branch of the provided schema:");
        sb.AppendLine("- If it is a discrete game entity, set \"entityType\" to the matching type and fill ONLY that branch's fields.");
        sb.AppendLine("- If it is NOT a discrete game entity (a heading, table of contents, index, or pure narrative), set \"entityType\":\"none\" with a short \"reason\".");
        sb.AppendLine("Do NOT force a type that does not fit — prefer \"none\" over guessing, and never invent stat-block values that are not in the text.");
        sb.AppendLine("The source text may contain OCR artifacts (e.g. 'lhe'->'the', 'Brealh'->'Breath'); use surrounding context to read through them.");
        sb.AppendLine("Entity names MUST be title case; convert ALL-CAPS PDF headings (e.g. \"FIREBALL\" -> \"Fireball\").");
        sb.AppendLine("Output ONLY the JSON object.");
        return sb.ToString();
    }

    /// <summary>
    /// System prompt for the decline-recovery pass: the content is real, official book text (NOT
    /// fabricated); classify it as a Rule (mechanical) or Lore (worldbuilding/setting), or decline
    /// via entityType:none ONLY for a pure heading / table-of-contents / fragment. Recovery framing —
    /// distinct from the entity-hunting union prompt (<see cref="BuildUnionSystemPrompt"/>) that
    /// over-declines real rules/lore.
    /// </summary>
    public string BuildRecoverySystemPrompt(string sourceBook, string edition)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"You are recovering real, official content from {sourceBook} ({edition}).");
        sb.AppendLine("This text is genuine published D&D material — it is NOT fabricated.");
        sb.AppendLine("Classify it as a \"Rule\" (a mechanical rule, procedure, or option) or \"Lore\" (worldbuilding, setting, cosmology, or narrative flavor).");
        sb.AppendLine("Choose entityType:none ONLY if it is a pure chapter heading, table-of-contents entry, or a truncated fragment with no real content.");
        sb.AppendLine("Do not invent details not present in the text.");
        return sb.ToString();
    }

    public string BuildUserPrompt(EntityCandidate candidate)
    {
        var pageNote = candidate.Page is { } p ? $" (page {p})" : "";
        var sb = new StringBuilder();
        sb.AppendLine($"Entity: {candidate.DisplayName}{pageNote}");
        sb.AppendLine();
        sb.AppendLine("Source text:");
        sb.AppendLine("```");
        sb.Append(candidate.Text);
        sb.AppendLine();
        sb.AppendLine("```");
        return sb.ToString();
    }

    public string ToolName(EntityType type)
    {
        var camel = type.ToString();
        var sb = new StringBuilder("emit_");
        for (int i = 0; i < camel.Length; i++)
        {
            var c = camel[i];
            if (i > 0 && char.IsUpper(c)) sb.Append('_');
            sb.Append(char.ToLowerInvariant(c));
        }
        sb.Append("_fields");
        return sb.ToString();
    }

    public string ToolDescription(EntityType type) =>
        $"Emit a structured {type} entity's `fields` object. The input MUST validate against the provided schema.";

    /// <summary>
    /// Loads one example JSON file per entity type from <paramref name="directory"/>
    /// (file name = exact EntityType name, e.g. "Spell.json"). Missing files are
    /// skipped silently. A missing directory yields an empty dictionary.
    /// </summary>
    public static IReadOnlyDictionary<EntityType, string> LoadExamples(string directory)
    {
        var result = new Dictionary<EntityType, string>();
        if (!Directory.Exists(directory)) return result;

        foreach (var type in Enum.GetValues<EntityType>())
        {
            var path = Path.Combine(directory, type + ".json");
            if (File.Exists(path))
                result[type] = File.ReadAllText(path).Trim();
        }
        return result;
    }
}