using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Resolution;

/// <summary>
/// A resolved sub-value for one dimension of a character feature, including its provenance citation.
/// </summary>
public sealed record ResolvedComponent(string Label, string Value, ProvenanceRef? Provenance);

/// <summary>
/// The fully resolved value for a character feature, with all contributing components and a
/// confidence indicator ("ok" or "needsReview").
/// </summary>
public sealed record ResolvedFact(
    string Feature,
    string Value,
    IReadOnlyList<ResolvedComponent> Components,
    string Confidence);

/// <summary>
/// Deterministic resolution engine: resolves character features (e.g. breath weapon stats) from
/// structured facts stored in Postgres, citing provenance for every component.
/// </summary>
public sealed class CharacterResolutionService(
    IDbContextFactory<AppDbContext> dbf,
    HeroRepository heroes,
    IClassDataSource? classes = null)
{
    private static readonly JsonSerializerOptions JsonOpts = new();

    // The casting ability of the class, or of an Eldritch Knight / Arcane Trickster, whose class has none.
    private static string? CastingAbility(ClassLevel c) =>
        MulticlassSpellcasting.SpellcastingAbility(c.Class)
        ?? (MulticlassSpellcasting.Classify(c) == CasterType.Third ? MulticlassSpellcasting.SpellcastingAbility(c.Subclass) : null);

    public async Task<ResolvedFact> ResolveAsync(
        long heroSnapshotId,
        string feature,
        DndVersion edition,
        CancellationToken ct = default)
    {
        var snapshot = await heroes.GetSnapshotAsync(heroSnapshotId);
        if (snapshot is null)
            throw new InvalidOperationException("snapshot not found");

        // Internal, non-user path: no campaign to read the edition from, so the caller states it.
        return await ResolveForSheetAsync(snapshot.Sheet, feature, edition, ct);
    }

    /// <summary>
    /// User-scoped resolution: loads the snapshot only if it belongs to a campaign owned by
    /// <paramref name="userId"/>, throwing <see cref="UnauthorizedAccessException"/> otherwise.
    /// This is the security boundary for character-scoped resolution (SEC-08) — the ownership
    /// check is enforced here, server-side, so a caller can never resolve another user's snapshot.
    /// </summary>
    public async Task<ResolvedFact> ResolveForUserAsync(
        long heroSnapshotId, long userId, string feature, CancellationToken ct = default)
    {
        var found = await heroes.GetSnapshotWithEditionForUserAsync(heroSnapshotId, userId);
        if (found is null)
            throw new UnauthorizedAccessException(
                "Hero snapshot not found or not owned by the caller.");
        return await ResolveForSheetAsync(found.Value.Snapshot.Sheet, feature, found.Value.Edition, ct);
    }

    private Task<ResolvedFact> ResolveForSheetAsync(
        CharacterSheet sheet, string feature, DndVersion edition, CancellationToken ct)
    {
        if (feature.Equals("breath weapon", StringComparison.OrdinalIgnoreCase))
            return ResolveBreathWeaponAsync(sheet, edition, ct);
        if (feature.Equals("spell slots", StringComparison.OrdinalIgnoreCase))
            return ResolveSpellSlotsAsync(sheet, edition, ct);
        if (feature.Equals("spell save dc", StringComparison.OrdinalIgnoreCase))
            return ResolveSpellSaveDcAsync(sheet, ct);
        if (feature.Equals("spell attack", StringComparison.OrdinalIgnoreCase))
            return ResolveSpellAttackAsync(sheet, ct);
        if (feature.Equals("class features", StringComparison.OrdinalIgnoreCase))
            return ResolveClassFeaturesAsync(sheet, edition, ct);
        if (feature.Equals("class resources", StringComparison.OrdinalIgnoreCase))
            return ResolveClassResourcesAsync(sheet, edition, ct);
        if (feature.Equals("spell count", StringComparison.OrdinalIgnoreCase))
            return ResolveSpellCountAsync(sheet, edition, ct);
        if (feature.Equals("subclass spells", StringComparison.OrdinalIgnoreCase))
            return ResolveSubclassSpellsAsync(sheet, edition, ct);
        if (feature.Equals("saving throws", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(ResolveSavingThrows(sheet));
        if (feature.Equals("armor class", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(ResolveArmorClass(sheet));

        throw new NotSupportedException($"feature not supported: {feature}");
    }

    /// <summary>
    /// The edition's own class/subclass tables. 2024 reads only <c>phb24.table.*</c>; 2014 keeps reading every
    /// table with the suffix (so a homebrew duplicate is still flagged ambiguous) except the 2024 books'.
    /// </summary>
    internal static IQueryable<StructuredTable> TablesBySuffix(AppDbContext db, string suffix, DndVersion edition) =>
        edition == DndVersion.Edition2024
            ? db.StructuredTables.Where(t => t.CanonicalId.StartsWith("phb24.table.") && t.CanonicalId.EndsWith(suffix))
            : db.StructuredTables.Where(t => t.CanonicalId.EndsWith(suffix)
                && !t.CanonicalId.StartsWith("phb24.") && !t.CanonicalId.StartsWith("dmg24.") && !t.CanonicalId.StartsWith("mm24."));

    // 2024 Dragonborn (phb24.race.dragonborn, p.186 - books/canonical/phb24.json): Draconic Ancestors table.
    private static readonly ProvenanceRef Dragonborn2024Prov = new("phb24.race.dragonborn", "XPHB", 186);

    private static readonly Dictionary<string, string> DraconicAncestors2024 = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Black"] = "Acid", ["Blue"] = "Lightning", ["Brass"] = "Fire", ["Bronze"] = "Lightning",
        ["Copper"] = "Acid", ["Gold"] = "Fire", ["Green"] = "Poison", ["Red"] = "Fire",
        ["Silver"] = "Cold", ["White"] = "Cold",
    };

    // 2024: 1d10, +1d10 at character levels 5 (2d10), 11 (3d10) and 17 (4d10).
    private static string BreathDice2024(int level) => level switch { >= 17 => "4d10", >= 11 => "3d10", >= 5 => "2d10", _ => "1d10" };

    private static ResolvedFact ResolveBreathWeapon2024(CharacterSheet sheet)
    {
        sheet.ResolvedChoices.TryGetValue("ancestry", out var raw);
        var key = (raw ?? "").Trim();
        var colon = key.LastIndexOf(':');
        if (colon >= 0) key = key[(colon + 1)..].Trim();
        if (key.EndsWith(" dragon", StringComparison.OrdinalIgnoreCase)) key = key[..^" dragon".Length].Trim();
        if (!DraconicAncestors2024.TryGetValue(key, out var damageType))
            return new ResolvedFact("breath weapon", "unknown", [], "needsReview");

        var pb = BreathWeaponRules.ProficiencyBonus(sheet.Level);
        var dc = 8 + CharacterSheet.Modifier(sheet.Constitution) + pb;
        var dice = BreathDice2024(sheet.Level);
        const string area = "15-foot Cone or 30-foot Line (5 feet wide), choose each time";
        var components = new List<ResolvedComponent>
        {
            new("damageType", damageType, Dragonborn2024Prov),
            new("breathArea", area, Dragonborn2024Prov),
            new("saveAbility", "Dexterity", Dragonborn2024Prov),
            new("dice", dice, Dragonborn2024Prov),
            new("saveDC", dc.ToString(), null),
            new("uses", $"{pb} per Long Rest (Proficiency Bonus)", Dragonborn2024Prov),
        };
        return new ResolvedFact("breath weapon",
            $"{area} of {damageType}, Dexterity save DC {dc}, {dice}", components, "ok");
    }

    private async Task<ResolvedFact> ResolveBreathWeaponAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        if (edition == DndVersion.Edition2024)
            return ResolveBreathWeapon2024(sheet);

        // Step a: parse ancestry choice
        if (!sheet.ResolvedChoices.TryGetValue("ancestry", out var ancestryValue)
            || string.IsNullOrWhiteSpace(ancestryValue))
        {
            return new ResolvedFact("breath weapon", "unknown", [], "needsReview");
        }

        var lastColon = ancestryValue.LastIndexOf(':');
        if (lastColon < 0)
            return new ResolvedFact("breath weapon", "unknown", [], "needsReview");

        var choicesetId = ancestryValue[..lastColon];
        var optionKey = ancestryValue[(lastColon + 1)..];

        await using var db = await dbf.CreateDbContextAsync(ct);

        // Step b: load choice-set and find option
        var choiceSetRow = await db.ChoiceSetRows
            .FirstOrDefaultAsync(c => c.CanonicalId == choicesetId, ct);
        if (choiceSetRow is null)
            return new ResolvedFact("breath weapon", "unknown", [], "needsReview");

        var options = JsonSerializer.Deserialize<List<CanonicalChoiceOption>>(
            choiceSetRow.OptionsJson, JsonOpts);
        var option = options?.Find(o => o.Key == optionKey);
        if (option is null)
            return new ResolvedFact("breath weapon", "unknown", [], "needsReview");

        // Step c: load the ancestry table row
        var structuredTable = await db.StructuredTables
            .FirstOrDefaultAsync(t => t.CanonicalId == option.TableId, ct);
        if (structuredTable is null)
            return new ResolvedFact("breath weapon", "unknown", [], "needsReview");

        var ancestryRow = await db.StructuredTableRows
            .FirstOrDefaultAsync(r => r.TableId == structuredTable.Id && r.RowIndex == option.RowIndex, ct);
        if (ancestryRow is null)
            return new ResolvedFact("breath weapon", "unknown", [], "needsReview");

        var columns = JsonSerializer.Deserialize<List<string>>(structuredTable.ColumnsJson, JsonOpts)
                      ?? [];
        var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(ancestryRow.CellsJson, JsonOpts)
                    ?? [];

        // Map column name → cell
        var cellMap = new Dictionary<string, CanonicalCell>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < columns.Count && i < cells.Count; i++)
            cellMap[columns[i]] = cells[i];

        var damageTypeCell = cellMap.GetValueOrDefault("damageType");
        var breathAreaCell = cellMap.GetValueOrDefault("breathArea");
        var saveAbilityCell = cellMap.GetValueOrDefault("saveAbility");

        // Step d: dice from tier table (best-effort provenance)
        var dice = BreathWeaponRules.DiceForLevel(sheet.Level);
        var tier = sheet.Level switch
        {
            <= 5 => 1,
            <= 10 => 2,
            <= 15 => 3,
            _ => 4,
        };

        ProvenanceRef? tierProv = null;
        var tierTable = await db.StructuredTables
            .FirstOrDefaultAsync(t => t.CanonicalId == "phb14.table.breath-damage-by-tier", ct);
        if (tierTable is not null)
        {
            var tierRow = await db.StructuredTableRows
                .FirstOrDefaultAsync(r => r.TableId == tierTable.Id && r.RowIndex == tier - 1, ct);
            if (tierRow is not null)
            {
                var tierCols = JsonSerializer.Deserialize<List<string>>(tierTable.ColumnsJson, JsonOpts) ?? [];
                var tierCells = JsonSerializer.Deserialize<List<CanonicalCell>>(tierRow.CellsJson, JsonOpts) ?? [];
                var tierCellMap = new Dictionary<string, CanonicalCell>(StringComparer.OrdinalIgnoreCase);
                for (var i = 0; i < tierCols.Count && i < tierCells.Count; i++)
                    tierCellMap[tierCols[i]] = tierCells[i];
                tierProv = tierCellMap.GetValueOrDefault("dice")?.Provenance;
            }
        }

        // Step e: conMod and save DC
        var conMod = CharacterSheet.Modifier(sheet.Constitution);
        var dc = BreathWeaponRules.SaveDc(sheet.Level, conMod);

        // Step f+h: build components, detect missing/needsReview
        var confidence = "ok";

        string CellValue(CanonicalCell? cell, string label)
        {
            if (cell is null || string.IsNullOrWhiteSpace(cell.Value))
            {
                confidence = "needsReview";
                var blockId = cell?.Provenance?.BlockId ?? $"unknown-{label}";
                return $"[see {blockId}]";
            }
            return cell.Value;
        }

        var damageTypeVal = CellValue(damageTypeCell, "damageType");
        var breathAreaVal = CellValue(breathAreaCell, "breathArea");
        var saveAbilityVal = CellValue(saveAbilityCell, "saveAbility");

        var components = (IReadOnlyList<ResolvedComponent>)new List<ResolvedComponent>
        {
            new("damageType",  damageTypeVal,  damageTypeCell?.Provenance),
            new("breathArea",  breathAreaVal,  breathAreaCell?.Provenance),
            new("saveAbility", saveAbilityVal, saveAbilityCell?.Provenance),
            new("dice",        dice,           tierProv),
            // saveDC is COMPUTED (8 + proficiency bonus + CON modifier, via BreathWeaponRules) — it is
            // not sourced from any cell, so it carries no provenance rather than mis-citing the
            // saveAbility cell's source (COR-20).
            new("saveDC",      dc.ToString(),  null),
        };

        var value = $"{breathAreaVal} of {damageTypeVal}, {saveAbilityVal} save DC {dc}, {dice}";

        return new ResolvedFact("breath weapon", value, components, confidence);
    }

    private async Task<ResolvedFact> ResolveSpellSlotsAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        var source = MulticlassSpellcasting.ResolveSlotSource(sheet.Classes, edition);
        var pact = MulticlassSpellcasting.WarlockPact(sheet.Classes);

        if (source.Kind == MulticlassSpellcasting.SlotKind.None && pact is null)
            return new ResolvedFact("spell slots", "no spellcasting", [], "needsReview");

        var components = new List<ResolvedComponent>();
        var rendered = new List<string>();

        if (source.Kind != MulticlassSpellcasting.SlotKind.None && source.Level >= 1)
        {
            var tableId = MulticlassSlotTableSeeder.TableIdFor(source.Kind, edition);

            await using var db = await dbf.CreateDbContextAsync(ct);
            var table = await db.StructuredTables.FirstOrDefaultAsync(t => t.CanonicalId == tableId, ct);
            var row = table is null ? null : await db.StructuredTableRows
                .FirstOrDefaultAsync(r => r.TableId == table.Id && r.RowIndex == source.Level - 1, ct);

            if (table is null || row is null)
            {
                // Table/row missing: still surface the (table-independent) pact component if present.
                if (pact is not null)
                    return new ResolvedFact("spell slots",
                        $"pact {pact.SlotCount}@L{pact.SlotLevel}",
                        [new ResolvedComponent("pact magic", $"{pact.SlotCount} slots at level {pact.SlotLevel}", null)],
                        "needsReview");
                return new ResolvedFact("spell slots", "caster level " + source.Level, [], "needsReview");
            }

            var columns = JsonSerializer.Deserialize<List<string>>(table.ColumnsJson, JsonOpts) ?? [];
            var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(row.CellsJson, JsonOpts) ?? [];
            for (var lvl = 1; lvl <= 9 && lvl < columns.Count && lvl < cells.Count; lvl++)
            {
                var count = cells[lvl].Value;
                if (count == "0" || string.IsNullOrWhiteSpace(count)) continue;
                components.Add(new ResolvedComponent($"level {lvl} slots", count, cells[lvl].Provenance));
                rendered.Add($"L{lvl}:{count}");
            }
        }

        if (pact is not null)
        {
            components.Add(new ResolvedComponent(
                "pact magic", $"{pact.SlotCount} slots at level {pact.SlotLevel}", null));
            rendered.Add($"pact {pact.SlotCount}@L{pact.SlotLevel}");
        }

        var value = rendered.Count > 0 ? string.Join(", ", rendered) : "no spellcasting";
        var confidence = components.Count > 0 ? "ok" : "needsReview";
        return new ResolvedFact("spell slots", value, components, confidence);
    }

    // Shared per-caster-class resolution for computed spellcasting facts (save DC, attack). Each caster
    // class contributes one component using its own spellcasting ability; computed values carry no
    // provenance (COR-20). No caster classes => needsReview.
    private static ResolvedFact PerCasterClass(
        CharacterSheet sheet, string feature, string labelSuffix,
        Func<int, int, int> valueFn, Func<int, string> render)
    {
        var pb = sheet.ProficiencyBonus;
        var components = new List<ResolvedComponent>();
        foreach (var c in sheet.Classes)
        {
            var ability = CastingAbility(c);
            if (ability is null) continue;
            var score = ability switch
            {
                "Strength" => sheet.Strength,
                "Dexterity" => sheet.Dexterity,
                "Constitution" => sheet.Constitution,
                "Intelligence" => sheet.Intelligence,
                "Wisdom" => sheet.Wisdom,
                "Charisma" => sheet.Charisma,
                _ => 10,
            };
            var v = valueFn(pb, CharacterSheet.Modifier(score));
            components.Add(new ResolvedComponent($"{c.Class} {labelSuffix}", render(v), null));
        }
        if (components.Count == 0)
            return new ResolvedFact(feature, "no spellcasting", [], "needsReview");
        var value = string.Join(", ", components.Select(x => $"{x.Label} {x.Value}"));
        return new ResolvedFact(feature, value, components, "ok");
    }

    private Task<ResolvedFact> ResolveSpellSaveDcAsync(CharacterSheet sheet, CancellationToken ct)
        => Task.FromResult(PerCasterClass(
            sheet, "spell save dc", "save DC", (pb, mod) => 8 + pb + mod, v => v.ToString()));

    private Task<ResolvedFact> ResolveSpellAttackAsync(CharacterSheet sheet, CancellationToken ct)
        => Task.FromResult(PerCasterClass(
            sheet, "spell attack", "spell attack", (pb, mod) => pb + mod, v => $"+{v}"));


    private async Task<ResolvedFact> ResolveClassFeaturesAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var components = new List<ResolvedComponent>();
        var rendered = new List<string>();
        var confidence = "ok";

        foreach (var c in sheet.Classes)
        {
            if (string.IsNullOrWhiteSpace(c.Class)) continue;
            var suffix = $".table.{EntityIdSlug.Slug(c.Class)}";
            var tables = await TablesBySuffix(db, suffix, edition).Take(2).ToListAsync(ct);
            if (tables.Count == 0)
            {
                confidence = "needsReview";
                components.Add(new ResolvedComponent(c.Class, "[class table not found]", null));
                continue;
            }
            if (tables.Count > 1)
            {
                confidence = "needsReview";
                components.Add(new ResolvedComponent(c.Class, $"[ambiguous: multiple books define {suffix}]", null));
                continue;
            }
            var table = tables[0];
            var rows = await db.StructuredTableRows
                .Where(r => r.TableId == table.Id && r.RowIndex < c.Level)
                .OrderBy(r => r.RowIndex).ToListAsync(ct);
            ProvenanceRef? prov = null;
            var byLevel = new List<string>();
            string prof = "";
            foreach (var r in rows)
            {
                var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(r.CellsJson, JsonOpts) ?? [];
                prov ??= cells.Count > 0 ? cells[0].Provenance : null;
                var feats = cells.Count > 2 ? cells[2].Value : "";
                if (!string.IsNullOrWhiteSpace(feats)) byLevel.Add($"L{r.RowIndex + 1}: {feats}");
                if (r.RowIndex == c.Level - 1 && cells.Count > 1) prof = cells[1].Value;
            }
            var summary = byLevel.Count > 0 ? string.Join("; ", byLevel) : "no features";
            var val = string.IsNullOrWhiteSpace(prof) ? summary : $"{summary} (proficiency bonus {prof})";
            components.Add(new ResolvedComponent(c.Class, val, prov));
            rendered.Add($"{c.Class}: {val}");
        }

        if (components.Count == 0)
            return new ResolvedFact("class features", "no classes", [], "needsReview");
        return new ResolvedFact("class features", string.Join(" | ", rendered), components, confidence);
    }


    private static readonly HashSet<string> NonResourceColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "Level", "Proficiency Bonus", "Features", "Cantrips Known", "Spells Known", "Cantrips", "Prepared Spells",
        "Spell Slots", "Slot Level", "1st", "2nd", "3rd", "4th", "5th", "6th", "7th", "8th", "9th",
    };

    private async Task<ResolvedFact> ResolveClassResourcesAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var components = new List<ResolvedComponent>();
        var rendered = new List<string>();
        var confidence = "ok";

        foreach (var c in sheet.Classes)
        {
            if (string.IsNullOrWhiteSpace(c.Class)) continue;
            var suffix = $".table.{EntityIdSlug.Slug(c.Class)}";
            var tables = await TablesBySuffix(db, suffix, edition).Take(2).ToListAsync(ct);
            if (tables.Count == 0)
            {
                confidence = "needsReview";
                components.Add(new ResolvedComponent(c.Class, "[class table not found]", null));
                continue;
            }
            if (tables.Count > 1)
            {
                confidence = "needsReview";
                components.Add(new ResolvedComponent(c.Class, $"[ambiguous: multiple books define {suffix}]", null));
                continue;
            }
            var table = tables[0];
            var columns = JsonSerializer.Deserialize<List<string>>(table.ColumnsJson, JsonOpts) ?? [];
            var row = await db.StructuredTableRows
                .FirstOrDefaultAsync(r => r.TableId == table.Id && r.RowIndex == c.Level - 1, ct);
            if (row is null)
            {
                confidence = "needsReview";
                components.Add(new ResolvedComponent(c.Class, "[no row for level]", null));
                continue;
            }
            var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(row.CellsJson, JsonOpts) ?? [];
            var any = false;
            for (var i = 0; i < columns.Count && i < cells.Count; i++)
            {
                if (NonResourceColumns.Contains(columns[i])) continue;
                if (string.IsNullOrWhiteSpace(cells[i].Value)) continue;
                components.Add(new ResolvedComponent($"{c.Class} {columns[i]}", cells[i].Value, cells[i].Provenance));
                rendered.Add($"{c.Class} {columns[i]}: {cells[i].Value}");
                any = true;
            }
            if (!any)
            {
                components.Add(new ResolvedComponent(c.Class, "none", null));
                rendered.Add($"{c.Class}: none");
            }
        }

        if (components.Count == 0)
            return new ResolvedFact("class resources", "no classes", [], "needsReview");
        return new ResolvedFact("class resources", string.Join(" | ", rendered), components, confidence);
    }

    private static int ModForAbility(CharacterSheet s, string ability) => CharacterSheet.Modifier(ability switch
    {
        "Strength" => s.Strength,
        "Dexterity" => s.Dexterity,
        "Constitution" => s.Constitution,
        "Intelligence" => s.Intelligence,
        "Wisdom" => s.Wisdom,
        "Charisma" => s.Charisma,
        _ => 10,
    });

    private async Task<ResolvedFact> ResolveSpellCountAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var components = new List<ResolvedComponent>();
        var rendered = new List<string>();
        var confidence = "ok";
        var contributed = false;

        foreach (var c in sheet.Classes)
        {
            if (string.IsNullOrWhiteSpace(c.Class)) continue;

            // A third caster's counts are in its subclass, not in the class table.
            if (MulticlassSpellcasting.Classify(c) == CasterType.Third)
            {
                var counts = await ThirdCasterCountsAsync(c, edition, ct);
                if (counts is null) confidence = "needsReview";
                else contributed = true;
                var text = counts ?? "spell counts not on file";
                components.Add(new ResolvedComponent(c.Class, text, null));
                rendered.Add($"{c.Class}: {text}");
                continue;
            }

            // Load the class table row (needed for the known-caster read + cantrips).
            var suffix = $".table.{EntityIdSlug.Slug(c.Class)}";
            var tables = await TablesBySuffix(db, suffix, edition).Take(2).ToListAsync(ct);
            var ambiguous = tables.Count > 1;
            var table = tables.Count == 1 ? tables[0] : null;

            List<string> columns = [];
            List<CanonicalCell> cells = [];
            if (table is not null)
            {
                columns = JsonSerializer.Deserialize<List<string>>(table.ColumnsJson, JsonOpts) ?? [];
                var row = await db.StructuredTableRows
                    .FirstOrDefaultAsync(r => r.TableId == table.Id && r.RowIndex == c.Level - 1, ct);
                cells = row is null ? [] : JsonSerializer.Deserialize<List<CanonicalCell>>(row.CellsJson, JsonOpts) ?? [];
            }

            CanonicalCell? Cell(string col)
            {
                for (var i = 0; i < columns.Count && i < cells.Count; i++)
                    if (string.Equals(columns[i], col, StringComparison.OrdinalIgnoreCase)) return cells[i];
                return null;
            }

            // 2014 tables say "Spells Known"/"Cantrips Known"; the 2024 PHB says "Prepared Spells"/"Cantrips".
            var preparedCol = edition == DndVersion.Edition2024 ? Cell("Prepared Spells") : null;
            var known = preparedCol ?? Cell("Spells Known");
            var knownLabel = preparedCol is not null ? "prepared" : "known";
            var cantrips = Cell("Cantrips Known") ?? Cell("Cantrips");
            var ability = MulticlassSpellcasting.SpellcastingAbility(c.Class);

            List<string> Parts(string head) =>
                cantrips is not null && !string.IsNullOrWhiteSpace(cantrips.Value)
                    ? [head, $"{cantrips.Value} cantrips"] : [head];

            if (known is not null && !string.IsNullOrWhiteSpace(known.Value))
            {
                var val = string.Join(", ", Parts($"{known.Value} {knownLabel}"));
                components.Add(new ResolvedComponent(c.Class, val, known.Provenance));
                rendered.Add($"{c.Class}: {val}");
                contributed = true;
            }
            else if (ambiguous)
            {
                confidence = "needsReview";
                components.Add(new ResolvedComponent(c.Class, $"[ambiguous: multiple books define {suffix}]", null));
                rendered.Add($"{c.Class}: [ambiguous: multiple books define {suffix}]");
            }
            else if (ability is not null)
            {
                var mod = ModForAbility(sheet, ability);
                var prepared = MulticlassSpellcasting.Classify(c) == CasterType.Half ? mod + c.Level / 2 : mod + c.Level;
                prepared = Math.Max(1, prepared);
                var val = string.Join(", ", Parts($"{prepared} prepared"));
                components.Add(new ResolvedComponent(c.Class, val, null));
                rendered.Add($"{c.Class}: {val}");
                contributed = true;
            }
            else
            {
                components.Add(new ResolvedComponent(c.Class, "no spellcasting", null));
                rendered.Add($"{c.Class}: no spellcasting");
            }
        }

        if (!contributed)
            return new ResolvedFact("spell count",
                components.Count > 0 ? string.Join(" | ", rendered) : "no classes", components, "needsReview");
        return new ResolvedFact("spell count", string.Join(" | ", rendered), components, confidence);
    }

    // Null when the subclass carries no counts, or the class is below the level that starts casting.
    private async Task<string?> ThirdCasterCountsAsync(ClassLevel c, DndVersion edition, CancellationToken ct)
    {
        if (classes is null) return null;
        var table = SubclassSpellTable.From(await classes.GetSubclassAsync(c.Subclass, edition, ct), edition);
        if (table is null || table.SpellsKnown(c.Level) == 0) return null;
        var cantrips = table.CantripsKnown(c.Level);
        // The table's Arcane Trickster count leaves out Mage Hand ("mage hand and two other cantrips").
        if (cantrips > 0 && c.Subclass.Equals("Arcane Trickster", StringComparison.OrdinalIgnoreCase)) cantrips++;
        var label = edition == DndVersion.Edition2024 ? "prepared" : "known";
        return $"{table.SpellsKnown(c.Level)} {label}, {cantrips} cantrips";
    }

    private async Task<ResolvedFact> ResolveSubclassSpellsAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var components = new List<ResolvedComponent>();
        var confidence = "ok";

        foreach (var c in sheet.Classes)
        {
            if (string.IsNullOrWhiteSpace(c.Subclass)) continue;
            var suffix = $".table.{EntityIdSlug.Slug(c.Subclass)}-spells";
            var tables = await TablesBySuffix(db, suffix, edition).Take(2).ToListAsync(ct);
            if (tables.Count == 0)
            {
                confidence = "needsReview";
                components.Add(new ResolvedComponent(c.Subclass, "[subclass spells table not found]", null));
                continue;
            }
            if (tables.Count > 1)
            {
                confidence = "needsReview";
                components.Add(new ResolvedComponent(c.Subclass, $"[ambiguous: multiple books define {suffix}]", null));
                continue;
            }
            var table = tables[0];
            var rows = await db.StructuredTableRows
                .Where(r => r.TableId == table.Id).OrderBy(r => r.RowIndex).ToListAsync(ct);
            ProvenanceRef? prov = null;
            var spells = new List<string>();
            foreach (var r in rows)
            {
                var cells = JsonSerializer.Deserialize<List<CanonicalCell>>(r.CellsJson, JsonOpts) ?? [];
                if (cells.Count < 2 || !int.TryParse(cells[0].Value, out var lvl) || lvl > c.Level) continue;
                prov ??= cells[1].Provenance;
                spells.AddRange(cells[1].Value.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            }
            var val = spells.Count > 0 ? string.Join(", ", spells.Distinct()) : "none";
            components.Add(new ResolvedComponent(c.Subclass, val, prov));
        }

        if (components.Count == 0)
            return new ResolvedFact("subclass spells", "no subclass", [], "needsReview");
        var value = string.Join(" | ", components.Select(x => $"{x.Label}: {x.Value}"));
        return new ResolvedFact("subclass spells", value, components, confidence);
    }

    /// <summary>
    /// Deterministic multiclass-validity answer for a target class: prerequisite check + reduced
    /// proficiency subset. Pure (no DB) so it serves non-caster combos with zero spellcasting.
    /// </summary>
    public static ResolvedFact ResolveMulticlassValidity(
        CharacterSheet sheet, string targetClass, Func<string, MulticlassRules.MulticlassInfo?> info)
    {
        var prereq = MulticlassRules.CanMulticlassInto(targetClass, sheet, info);
        var profs = info(targetClass) is { } target ? MulticlassRules.Proficiencies(target) : [];
        var components = new List<ResolvedComponent>
        {
            new("prerequisite", prereq.Allowed ? "met" : prereq.Reason, null),
            new("proficiencies", string.Join(", ", profs), null),
        };
        var value = prereq.Allowed ? "allowed" : $"not allowed: {prereq.Reason}";
        return new ResolvedFact($"multiclass into {targetClass}", value, components, "ok");
    }


    /// <summary>
    /// The general rule when no saved hero is given (heroSnapshotId 0): "which ability scores do I need to multiclass
    /// into monk" asked in a chat with no hero. The model calls the multiclass tool anyway; a failure left it guessing.
    /// </summary>
    public static ResolvedFact ResolveMulticlassRequirement(string targetClass, MulticlassRules.MulticlassInfo? info)
    {
        var requirement = info is null ? null : MulticlassRules.Requirement(info);
        var components = new List<ResolvedComponent>
        {
            new("prerequisite", requirement ?? MulticlassRules.NotOnFile(targetClass), null),
            new("proficiencies", info is null ? "" : string.Join(", ", MulticlassRules.Proficiencies(info)), null),
        };
        var value = requirement is null ? $"{char.ToUpperInvariant(MulticlassRules.NotOnFile(targetClass)[0])}{MulticlassRules.NotOnFile(targetClass)[1..]}." : $"requires {requirement}";
        return new ResolvedFact($"multiclass into {targetClass}", value, components, "ok");
    }

    /// <summary>
    /// Per-ability saving-throw bonus = ability modifier + (proficiency bonus if the STARTING class is
    /// proficient in that save). Pure/computed — no DB, no provenance. Unknown starting class => needsReview.
    /// </summary>
    public static ResolvedFact ResolveSavingThrows(CharacterSheet sheet)
    {
        var starting = sheet.Class;
        var profs = SavingThrowProficiencies.For(starting);
        if (profs is null)
            return new ResolvedFact("saving throws", "unknown class", [], "needsReview");

        var (p1, p2) = profs.Value;
        var pb = sheet.ProficiencyBonus;
        var abilities = new (string Name, int Score)[]
        {
            ("Strength", sheet.Strength), ("Dexterity", sheet.Dexterity), ("Constitution", sheet.Constitution),
            ("Intelligence", sheet.Intelligence), ("Wisdom", sheet.Wisdom), ("Charisma", sheet.Charisma),
        };
        var components = new List<ResolvedComponent>();
        var rendered = new List<string>();
        foreach (var (name, score) in abilities)
        {
            var proficient = string.Equals(name, p1, StringComparison.Ordinal) || string.Equals(name, p2, StringComparison.Ordinal);
            var bonus = CharacterSheet.Modifier(score) + (proficient ? pb : 0);
            var val = (bonus >= 0 ? $"+{bonus}" : bonus.ToString()) + (proficient ? " (proficient)" : "");
            components.Add(new ResolvedComponent(name, val, null));
            rendered.Add($"{name} {val}");
        }
        return new ResolvedFact("saving throws", string.Join(", ", rendered), components, "ok");
    }

    // Best applicable Unarmored Defense base (WITHOUT shield) across the character's classes:
    // Barbarian 10+Dex+Con (shield allowed), Monk 10+Dex+Wis (only when no shield). null if none apply.
    private static int? UnarmoredDefense(CharacterSheet sheet, bool hasShield)
    {
        int? best = null;
        var dex = CharacterSheet.Modifier(sheet.Dexterity);
        foreach (var c in sheet.Classes)
        {
            int? ud = null;
            if (string.Equals(c.Class, "Barbarian", StringComparison.OrdinalIgnoreCase))
                ud = 10 + dex + CharacterSheet.Modifier(sheet.Constitution);
            else if (string.Equals(c.Class, "Monk", StringComparison.OrdinalIgnoreCase) && !hasShield)
                ud = 10 + dex + CharacterSheet.Modifier(sheet.Wisdom);
            if (ud is not null && (best is null || ud > best)) best = ud;
        }
        return best;
    }

    /// <summary>
    /// Armor Class from the structured worn armor: unarmored 10+Dex raised to the best Unarmored Defense;
    /// Light base+Dex, Medium base+min(Dex,2), Heavy base; +2 shield; +magic. Pure/computed (no DB, no
    /// provenance). Unknown armor name => needsReview (no fabricated base AC).
    /// </summary>
    public static ResolvedFact ResolveArmorClass(CharacterSheet sheet)
    {
        var armor = sheet.WornArmor ?? new WornArmor();
        var dex = CharacterSheet.Modifier(sheet.Dexterity);
        var components = new List<ResolvedComponent>();
        static string Signed(int n) => n >= 0 ? $"+{n}" : n.ToString();

        var unarmored = string.IsNullOrWhiteSpace(armor.ArmorName)
                        || string.Equals(armor.ArmorName, "None", StringComparison.OrdinalIgnoreCase);
        int baseAc;
        if (unarmored)
        {
            var plain = 10 + dex;
            var ud = UnarmoredDefense(sheet, armor.Shield);
            if (ud is not null && ud > plain)
            {
                baseAc = ud.Value;
                components.Add(new ResolvedComponent("unarmored defense", ud.Value.ToString(), null));
            }
            else
            {
                baseAc = plain;
                components.Add(new ResolvedComponent("base", "10", null));
                components.Add(new ResolvedComponent("dex", Signed(dex), null));
            }
        }
        else
        {
            var entry = ArmorCatalog.Lookup(armor.ArmorName);
            if (entry is null)
                return new ResolvedFact("armor class", "unknown armor", [], "needsReview");
            var (b, cat) = entry.Value;
            var dexPart = cat switch
            {
                ArmorCategory.Light => dex,
                ArmorCategory.Medium => Math.Min(dex, 2),
                _ => 0, // Heavy
            };
            baseAc = b + dexPart;
            components.Add(new ResolvedComponent("armor", $"{Equipment.MagicVariantName.Split(armor.ArmorName).Base} {b}", null));
            if (cat != ArmorCategory.Heavy)
                components.Add(new ResolvedComponent("dex", Signed(dexPart), null));
        }

        var total = baseAc;
        if (armor.Shield) { total += 2; components.Add(new ResolvedComponent("shield", "+2", null)); }
        // Magic: the +N of the worn armour's name, the +N of a ticked shield found in the equipment, and the typed bonus
        // of a hand-typed hero (an engine-managed hero keeps that field at 0: its bonus comes from the items).
        var magic = ArmorCatalog.MagicBonusOf(armor.ArmorName ?? "")
            + (armor.Shield ? Equipment.MagicVariantName.ShieldBonus(sheet.Equipment) : 0) + armor.MagicBonus;
        if (magic != 0) { total += magic; components.Add(new ResolvedComponent("magic", Signed(magic), null)); }

        return new ResolvedFact("armor class", total.ToString(), components, "ok");
    }

    /// <summary>User-scoped wrapper: enforces snapshot ownership (SEC-08) then runs the pure check.</summary>
    public async Task<ResolvedFact> ResolveMulticlassValidityForUserAsync(
        long heroSnapshotId, long userId, string targetClass, DndVersion fallbackEdition,
        IClassDataSource? classData = null, CancellationToken ct = default)
    {
        // No hero named: the general rule for the chat's edition, reading no one's data.
        if (heroSnapshotId <= 0)
        {
            var general = await MulticlassRules.LoadAsync(classData, [targetClass], fallbackEdition, ct);
            return ResolveMulticlassRequirement(targetClass, general(targetClass));
        }
        // A named hero uses its own campaign's edition.
        var found = await heroes.GetSnapshotWithEditionForUserAsync(heroSnapshotId, userId);
        if (found is null)
            throw new UnauthorizedAccessException("Hero snapshot not found or not owned by the caller.");
        var sheet = found.Value.Snapshot.Sheet;
        var infos = await MulticlassRules.LoadAsync(
            classData, [targetClass, .. sheet.Classes.Select(c => c.Class)], found.Value.Edition, ct);
        return ResolveMulticlassValidity(sheet, targetClass, infos);
    }
}