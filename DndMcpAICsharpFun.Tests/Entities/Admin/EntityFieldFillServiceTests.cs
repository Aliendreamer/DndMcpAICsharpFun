using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Admin;

/// <summary>
/// Tests for the per-book <see cref="EntityFieldFillService"/>: merges allowlisted (<see cref="FieldFillAllowlist"/>)
/// structured 5etools fields onto canonical entities via <see cref="FivetoolsFieldMerger"/>, scoped to one
/// book's <see cref="IngestionRecord.FivetoolsSourceKey"/>. The temp-dir + <see cref="IngestionRecord"/> setup
/// mirrors <see cref="EntityBackfillServiceTests"/>. Because <see cref="FivetoolsSourceRegistry.AllEntries"/> is
/// built once from the real "5etools/class" directory (proven by <c>FivetoolsSourceRegistryTests</c>), the fake
/// 5etools fixture below is placed at "class/class-barbarian.json" under a private temp fivetoolsDir — matching
/// the real registry entry's remapped tail exactly — so only that one synthetic file is ever read.
/// </summary>
public sealed class EntityFieldFillServiceTests : IDisposable
{
    private const string SourceKey = "PHB";

    private readonly string _root;
    private readonly string _fivetoolsDir;
    private readonly string _canonicalDir;
    private readonly string _canonicalPath;
    private readonly CanonicalJsonLoader _loader;
    private readonly EntityFieldFillService _service;

    public EntityFieldFillServiceTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "entity-field-fill-" + Guid.NewGuid().ToString("N"));
        _fivetoolsDir = Path.Combine(_root, "5etools");
        _canonicalDir = Path.Combine(_root, "canonical");
        _canonicalPath = Path.Combine(_canonicalDir, "phb14.json");
        Directory.CreateDirectory(Path.Combine(_fivetoolsDir, "class"));
        Directory.CreateDirectory(_canonicalDir);

        // Fake 5etools roster, at the exact relative path ("class/class-barbarian.json") the real registry
        // entry for the real "class-barbarian.json" file remaps onto when rooted at a custom fivetoolsDir.
        File.WriteAllText(Path.Combine(_fivetoolsDir, "class", "class-barbarian.json"), """
        {
          "class": [
            {
              "name": "Barbarian",
              "source": "PHB",
              "page": 46,
              "hd": { "number": 1, "faces": 12 },
              "classFeatures": [ "Rage|Barbarian||1", "Unarmored Defense|Barbarian||1" ],
              "subclassTitle": "Primal Path"
            }
          ]
        }
        """);

        // canonical phb14.json — Barbarian (prose/extraction, "entries" untouched by the merge), Wizard
        // ("manual" data source, never touched by field-fill regardless of allowlist).
        File.WriteAllText(_canonicalPath, """
        {
          "schemaVersion": "1",
          "book": { "sourceBook": "PHB", "edition": "Edition2014", "fileHash": "", "displayName": "Player's Handbook 2014" },
          "entities": [
            { "id": "phb14.class.barbarian", "type": "Class", "name": "Barbarian", "sourceBook": "PHB",
              "edition": "Edition2014", "page": 46,
              "firstAppearedIn": { "book": "PHB", "edition": "Edition2014", "page": 46 },
              "revisedIn": [], "settingTags": [], "canonicalText": "",
              "fields": { "entries": [] }, "dataSource": "", "srd": false, "srd52": false,
              "basicRules2024": false, "needsReview": false, "disposition": "Accepted", "keywords": [] },
            { "id": "phb14.class.wizard", "type": "Class", "name": "Wizard", "sourceBook": "PHB",
              "edition": "Edition2014", "page": 112,
              "firstAppearedIn": { "book": "PHB", "edition": "Edition2014", "page": 112 },
              "revisedIn": [], "settingTags": [], "canonicalText": "",
              "fields": { "entries": [ "hand-authored prose" ] }, "dataSource": "manual", "srd": false, "srd52": false,
              "basicRules2024": false, "needsReview": false, "disposition": "Accepted", "keywords": [] }
          ]
        }
        """);

        _loader = new CanonicalJsonLoader();
        _service = new EntityFieldFillService(_loader, new CanonicalJsonWriter(), _canonicalDir, _fivetoolsDir);
    }

    private static IngestionRecord Record(string? sourceKey) => new()
    {
        Id = 1,
        FilePath = "/tmp/x.pdf",
        FileName = "x.pdf",
        FileHash = "h",
        Version = "5e",
        DisplayName = "Player's Handbook 2014",
        Status = IngestionStatus.JsonIngested,
        FivetoolsSourceKey = sourceKey,
    };

    [Fact]
    public async Task Fill_MergesAllowlistedFields_OnNonManualEntity_LeavingEntriesUntouched()
    {
        var result = await _service.FillAsync(Record(SourceKey), CancellationToken.None);

        Assert.True(result.HasSourceKey);
        Assert.Equal(_canonicalPath, result.CanonicalPath);
        Assert.True(result.FilledByType.TryGetValue(EntityType.Class, out var filled) && filled >= 1);
        Assert.True(result.EntitiesTouched >= 1);

        var file = await _loader.LoadAsync(_canonicalPath, CancellationToken.None);
        var barbarian = file.Entities.Single(e => e.Name == "Barbarian");

        Assert.True(barbarian.Fields.TryGetProperty("hd", out var hd));
        Assert.Equal(12, hd.GetProperty("faces").GetInt32());
        Assert.True(barbarian.Fields.TryGetProperty("classFeatures", out _));
        Assert.True(barbarian.Fields.TryGetProperty("subclassTitle", out var title));
        Assert.Equal("Primal Path", title.GetString());

        Assert.True(barbarian.Fields.TryGetProperty("_fivetoolsFilledFields", out var prov));
        var provenance = prov.EnumerateArray().Select(e => e.GetString()).ToList();
        Assert.Contains("hd", provenance);
        Assert.Contains("classFeatures", provenance);
        Assert.Contains("subclassTitle", provenance);

        // entries is extraction-owned; the merge never touches it.
        Assert.True(barbarian.Fields.TryGetProperty("entries", out var entries));
        Assert.Equal(JsonValueKind.Array, entries.ValueKind);
        Assert.Empty(entries.EnumerateArray());
    }

    [Fact]
    public async Task Fill_LeavesManualEntityUnchanged()
    {
        await _service.FillAsync(Record(SourceKey), CancellationToken.None);

        var file = await _loader.LoadAsync(_canonicalPath, CancellationToken.None);
        var wizard = file.Entities.Single(e => e.Name == "Wizard");

        Assert.False(wizard.Fields.TryGetProperty("hd", out _));
        Assert.False(wizard.Fields.TryGetProperty("_fivetoolsFilledFields", out _));
        Assert.True(wizard.Fields.TryGetProperty("entries", out var entries));
        Assert.Equal("hand-authored prose", entries.EnumerateArray().Single().GetString());
    }

    [Fact]
    public async Task Fill_NoSourceKey_ReturnsNoOpAndDoesNotWrite()
    {
        var before = File.ReadAllText(_canonicalPath);

        var result = await _service.FillAsync(Record(null), CancellationToken.None);

        Assert.False(result.HasSourceKey);
        Assert.Null(result.CanonicalPath);
        Assert.Empty(result.FilledByType);
        Assert.Equal(0, result.EntitiesTouched);
        Assert.Equal(before, File.ReadAllText(_canonicalPath));
    }

    [Fact]
    public async Task Fill_NoCanonicalFile_ReturnsNoOpWithoutThrowing()
    {
        var otherKey = "XDMG"; // slugs to dmg24.json, which was never seeded in this fixture
        var result = await _service.FillAsync(Record(otherKey), CancellationToken.None);

        Assert.True(result.HasSourceKey);
        Assert.NotNull(result.CanonicalPath);
        Assert.False(File.Exists(result.CanonicalPath));
        Assert.Equal(0, result.EntitiesTouched);
    }

    [Fact]
    public async Task Fill_WrittenCanonical_RoundTrips_WithUniqueIds()
    {
        await _service.FillAsync(Record(SourceKey), CancellationToken.None);

        // CanonicalJsonLoader itself throws on a duplicate id, so a successful load already proves
        // uniqueness; the explicit distinct-count assertion below documents the intent.
        var file = await _loader.LoadAsync(_canonicalPath, CancellationToken.None);

        Assert.Equal(2, file.Entities.Count);
        Assert.Equal(file.Entities.Count, file.Entities.Select(e => e.Id).Distinct().Count());
    }

    [Fact]
    public async Task Fill_IsIdempotent_SecondRunChangesNothing()
    {
        var first = await _service.FillAsync(Record(SourceKey), CancellationToken.None);
        Assert.True(first.EntitiesTouched >= 1);

        var afterFirst = File.ReadAllText(_canonicalPath);
        var second = await _service.FillAsync(Record(SourceKey), CancellationToken.None);

        Assert.Equal(0, second.EntitiesTouched);
        Assert.Equal(afterFirst, File.ReadAllText(_canonicalPath));
    }

    private static string Envelope(string id, string type, string name, string fields, string dataSource) => $$"""
        { "id": "{{id}}", "type": "{{type}}", "name": "{{name}}", "sourceBook": "PHB",
          "edition": "Edition2014", "page": 1,
          "firstAppearedIn": { "book": "PHB", "edition": "Edition2014", "page": 1 },
          "revisedIn": [], "settingTags": [], "canonicalText": "",
          "fields": {{fields}}, "dataSource": "{{dataSource}}", "srd": false, "srd52": false,
          "basicRules2024": false, "needsReview": false, "disposition": "Accepted", "keywords": [] }
        """;

    private void Seed(string fivetoolsClassFile, params string[] entities)
    {
        File.WriteAllText(Path.Combine(_fivetoolsDir, "class", "class-barbarian.json"), fivetoolsClassFile);
        File.WriteAllText(_canonicalPath, $$"""
        {
          "schemaVersion": "1",
          "book": { "sourceBook": "PHB", "edition": "Edition2014", "fileHash": "", "displayName": "Player's Handbook 2014" },
          "entities": [ {{string.Join(",", entities)}} ]
        }
        """);
    }

    private const string ProgressionFixture = """
        {
          "class": [
            { "name": "Barbarian", "source": "PHB", "hd": { "number": 1, "faces": 12 },
              "cantripProgression": [1, 2], "spellsKnownProgression": [3, 4] }
          ],
          "subclass": [
            { "name": "Path of the Berserker", "shortName": "Berserker", "source": "PHB", "className": "Barbarian",
              "classSource": "PHB", "casterProgression": "1/3", "cantripProgression": [0, 0, 2],
              "spellsKnownProgression": [0, 0, 3], "subclassFeatures": [ "Frenzy|Barbarian||Berserker||3" ] }
          ]
        }
        """;

    [Fact]
    public async Task FillFields_ProgrammaticSubclass_GetsMissingProgressionOnly()
    {
        Seed(ProgressionFixture, Envelope("phb14.subclass.berserker", "Subclass", "Path of the Berserker",
            """{ "className": "Barbarian", "spellsKnownProgression": [9, 9, 9] }""", DataSources.Programmatic));

        var result = await _service.FillAsync(Record(SourceKey), TestContext.Current.CancellationToken);

        Assert.Equal(1, result.FilledByType.GetValueOrDefault(EntityType.Subclass));
        var file = await _loader.LoadAsync(_canonicalPath, TestContext.Current.CancellationToken);
        var f = file.Entities.Single().Fields;
        Assert.Equal(2, f.GetProperty("cantripProgression")[2].GetInt32());     // missing, filled
        Assert.Equal("1/3", f.GetProperty("casterProgression").GetString());   // missing, filled
        Assert.Equal(9, f.GetProperty("spellsKnownProgression")[0].GetInt32()); // present, never overwritten
        Assert.False(f.TryGetProperty("subclassFeatures", out _));              // not in the progression subset
    }

    [Fact]
    public async Task FillFields_ProgrammaticClass_FillsMissingClassTableGroupsOnly()
    {
        const string fixture = """
            {
              "class": [
                { "name": "Rogue", "source": "PHB", "hd": { "number": 1, "faces": 8 },
                  "classTableGroups": [ { "colLabels": ["Sneak Attack"], "rows": [ [ { "type": "dice", "toRoll": [ { "number": 1, "faces": 6 } ] } ] ] } ] },
                { "name": "Bard", "source": "PHB", "hd": { "number": 1, "faces": 8 },
                  "classTableGroups": [ { "colLabels": ["Bardic"], "rows": [ [ "d6" ] ] } ] }
              ]
            }
            """;
        Seed(fixture,
            Envelope("phb14.class.rogue", "Class", "Rogue", """{ "name": "Rogue" }""", DataSources.Programmatic),
            Envelope("phb14.class.bard", "Class", "Bard", """{ "classTableGroups": [ { "colLabels": ["Kept"], "rows": [] } ] }""", DataSources.Programmatic));

        await _service.FillAsync(Record(SourceKey), TestContext.Current.CancellationToken);

        var file = await _loader.LoadAsync(_canonicalPath, TestContext.Current.CancellationToken);
        var rogue = file.Entities.Single(e => e.Name == "Rogue").Fields;
        var bard = file.Entities.Single(e => e.Name == "Bard").Fields;
        Assert.Equal("Sneak Attack", rogue.GetProperty("classTableGroups")[0].GetProperty("colLabels")[0].GetString());
        Assert.Equal("Kept", bard.GetProperty("classTableGroups")[0].GetProperty("colLabels")[0].GetString());
    }

    [Fact]
    public async Task FillFields_ProgrammaticClass_ExistingFieldNotOverwritten()
    {
        Seed(ProgressionFixture, Envelope("phb14.class.barbarian", "Class", "Barbarian",
            """{ "cantripProgression": [7, 7] }""", DataSources.Programmatic));

        await _service.FillAsync(Record(SourceKey), TestContext.Current.CancellationToken);

        var file = await _loader.LoadAsync(_canonicalPath, TestContext.Current.CancellationToken);
        var f = file.Entities.Single().Fields;
        Assert.Equal(7, f.GetProperty("cantripProgression")[0].GetInt32());
        Assert.Equal(3, f.GetProperty("spellsKnownProgression")[0].GetInt32());
        Assert.False(f.TryGetProperty("hd", out _)); // outside the progression subset: still skipped for programmatic
    }

    [Fact]
    public async Task FillFields_ProgrammaticSpell_StillSkipped()
    {
        Seed("""{ "class": [] }""", Envelope("phb14.spell.fireball", "Spell", "Fireball", """{ "entries": [] }""", DataSources.Programmatic));
        Directory.CreateDirectory(Path.Combine(_fivetoolsDir, "spells"));
        File.WriteAllText(Path.Combine(_fivetoolsDir, "spells", "spells-phb.json"),
            """{ "spell": [ { "name": "Fireball", "source": "PHB", "level": 3, "school": "V" } ] }""");
        var before = File.ReadAllText(_canonicalPath);

        var result = await _service.FillAsync(Record(SourceKey), TestContext.Current.CancellationToken);

        Assert.Equal(0, result.EntitiesTouched);
        Assert.Equal(before, File.ReadAllText(_canonicalPath));
    }

    private const string FullSubclass = """
        { "name": "Path of the Berserker", "shortName": "Berserker", "source": "PHB", "className": "Barbarian",
          "classSource": "PHB", "casterProgression": "1/3", "cantripProgression": [0, 0, 2], "spellsKnownProgression": [0, 0, 3] }
        """;

    private const string CopyStub = """
        { "name": "Path of the Berserker", "shortName": "Berserker", "source": "PHB", "className": "Barbarian",
          "classSource": "XPHB", "_copy": { "name": "Path of the Berserker", "source": "XPHB", "className": "Barbarian", "classSource": "XPHB" } }
        """;

    [Theory]
    [InlineData(true)]   // full record first, stub after
    [InlineData(false)]  // stub first, full record after
    public async Task FillFields_CopyStubNeverReplacesTheFullRecord(bool fullFirst)
    {
        var subclasses = fullFirst ? $"{FullSubclass}, {CopyStub}" : $"{CopyStub}, {FullSubclass}";
        Seed($$"""{ "class": [], "subclass": [ {{subclasses}} ] }""", Envelope("phb14.subclass.berserker", "Subclass",
            "Path of the Berserker", """{ "className": "Barbarian" }""", DataSources.Programmatic));

        await _service.FillAsync(Record(SourceKey), TestContext.Current.CancellationToken);

        var file = await _loader.LoadAsync(_canonicalPath, TestContext.Current.CancellationToken);
        var f = file.Entities.Single().Fields;
        Assert.Equal(2, f.GetProperty("cantripProgression")[2].GetInt32());
        Assert.Equal("1/3", f.GetProperty("casterProgression").GetString());
    }

    // ---- origin types: Race, Subrace, Background, Feat (programmatic entities are filled too) ----

    private async Task<JsonElement> FillOriginAsync(
        string fivetoolsFile, string fivetoolsJson, string type, string name, string existingFields, string dataSource)
    {
        File.WriteAllText(Path.Combine(_fivetoolsDir, fivetoolsFile), fivetoolsJson);
        File.WriteAllText(_canonicalPath, $$"""
        {
          "schemaVersion": "1",
          "book": { "sourceBook": "PHB", "edition": "Edition2014", "fileHash": "", "displayName": "Player's Handbook 2014" },
          "entities": [ {{Envelope("phb14." + type.ToLowerInvariant() + ".x", type, name, existingFields, dataSource)}} ]
        }
        """);
        await _service.FillAsync(Record(SourceKey), TestContext.Current.CancellationToken);
        return (await _loader.LoadAsync(_canonicalPath, TestContext.Current.CancellationToken)).Entities.Single().Fields;
    }

    [Theory]
    [InlineData("Programmatic")]
    [InlineData("")]
    public async Task FillFields_Race_AddsMissingGrants_NeverOverwrites_LeavesProseAlone(string dataSource)
    {
        var f = await FillOriginAsync("races.json", """
            { "race": [ { "name": "Half-Elf", "source": "PHB", "speed": 30, "darkvision": 60,
                "ability": [ { "cha": 2, "choose": { "from": ["str","dex"], "count": 2 } } ],
                "skillProficiencies": [ { "any": 2 } ], "languageProficiencies": [ { "common": true, "anyStandard": 1 } ],
                "entries": [ "5etools prose" ] } ] }
            """, "Race", "Half-Elf", """{ "speed": 25, "entries": ["extracted prose"] }""",
            dataSource == "" ? "" : DataSources.Programmatic);

        Assert.Equal(25, f.GetProperty("speed").GetInt32());                          // present: kept
        Assert.Equal(60, f.GetProperty("darkvision").GetInt32());                     // missing: filled
        Assert.Equal(2, f.GetProperty("skillProficiencies")[0].GetProperty("any").GetInt32());
        Assert.Equal(2, f.GetProperty("ability")[0].GetProperty("choose").GetProperty("count").GetInt32());
        Assert.Equal("extracted prose", f.GetProperty("entries")[0].GetString());     // prose untouched
    }

    [Fact]
    public async Task FillFields_Subrace_AddsMissingGrants_NeverOverwrites_LeavesProseAlone()
    {
        var f = await FillOriginAsync("races.json", """
            { "race": [], "subrace": [ { "name": "Wood Elf", "source": "PHB", "raceName": "Elf", "raceSource": "PHB",
                "speed": 35, "ability": [ { "wis": 1 } ], "weaponProficiencies": [ { "longsword": true } ],
                "entries": [ "5etools prose" ] } ] }
            """, "Subrace", "Wood Elf", """{ "raceName": "Elf", "ability": [ { "wis": 9 } ], "entries": ["extracted prose"] }""",
            DataSources.Programmatic);

        Assert.Equal(35, f.GetProperty("speed").GetInt32());
        Assert.True(f.GetProperty("weaponProficiencies")[0].GetProperty("longsword").GetBoolean());
        Assert.Equal(9, f.GetProperty("ability")[0].GetProperty("wis").GetInt32());   // present: kept
        Assert.Equal("extracted prose", f.GetProperty("entries")[0].GetString());
    }

    [Fact]
    public async Task FillFields_Background_AddsMissingGrants_NeverOverwrites_LeavesProseAlone()
    {
        var f = await FillOriginAsync("backgrounds.json", """
            { "background": [ { "name": "Acolyte", "source": "PHB",
                "skillProficiencies": [ { "insight": true, "religion": true } ], "languageProficiencies": [ { "anyStandard": 2 } ],
                "feats": [ { "any": 1 } ], "entries": [ "5etools prose" ] } ] }
            """, "Background", "Acolyte", """{ "skillProficiencies": [ { "arcana": true } ], "entries": ["extracted prose"] }""",
            DataSources.Programmatic);

        Assert.True(f.GetProperty("skillProficiencies")[0].TryGetProperty("arcana", out _));  // present: kept
        Assert.Equal(2, f.GetProperty("languageProficiencies")[0].GetProperty("anyStandard").GetInt32());
        Assert.Equal(1, f.GetProperty("feats")[0].GetProperty("any").GetInt32());
        Assert.Equal("extracted prose", f.GetProperty("entries")[0].GetString());
    }

    [Theory]
    [InlineData("Programmatic")]
    [InlineData("")]
    public async Task FillFields_MagicItem_AddsBonusFields_NeverOverwrites_LeavesEntriesAlone(string dataSource)
    {
        var f = await FillOriginAsync("items.json", """
            { "item": [ { "name": "Robe of the Archmagi", "source": "PHB", "rarity": "legendary", "reqAttune": "by a wizard",
                "bonusSpellAttack": "+2", "bonusSpellSaveDc": "+2", "bonusAc": "+1", "entries": [ "5etools prose" ] } ] }
            """, "MagicItem", "Robe of the Archmagi", """{ "rarity": "legendary", "bonusAc": "+9", "entries": ["extracted prose"] }""",
            dataSource == "" ? "" : DataSources.Programmatic);

        Assert.Equal("+2", f.GetProperty("bonusSpellSaveDc").GetString());            // missing: filled
        Assert.Equal("+2", f.GetProperty("bonusSpellAttack").GetString());
        Assert.Equal("+9", f.GetProperty("bonusAc").GetString());                      // present: kept
        Assert.Equal("extracted prose", f.GetProperty("entries")[0].GetString());      // prose untouched
        Assert.False(f.TryGetProperty("reqAttune", out _));                            // not an allowlisted field
    }

    [Fact]
    public void FieldFillAllowlist_Subclass_CoversTheOptionalFeaturePicks_ForProgrammaticToo()
    {
        Assert.Contains("optionalfeatureProgression", FieldFillAllowlist.For(EntityType.Subclass)!);
        Assert.Contains("optionalfeatureProgression", FieldFillAllowlist.ForProgrammatic(EntityType.Subclass)!);
    }

    [Fact]
    public void FieldFillAllowlist_Monster_ProgrammaticGetsOnlyEnvironment()
    {
        Assert.Equal(new[] { "environment" }, FieldFillAllowlist.ForProgrammatic(EntityType.Monster)!.ToArray());
        Assert.Contains("traitTags", FieldFillAllowlist.For(EntityType.Monster)!);
    }

    [Fact]
    public void FieldFillAllowlist_MagicItem_CoversTheBonusFields_ForProgrammaticToo()
    {
        foreach (var name in new[] { "bonusAc", "bonusSpellAttack", "bonusSpellSaveDc", "bonusSavingThrow", "bonusAbilityCheck",
                     "bonusProficiencyBonus", "bonusWeapon", "bonusWeaponAttack", "bonusWeaponDamage", "ability", "modifySpeed", "resist" })
        {
            Assert.Contains(name, FieldFillAllowlist.For(EntityType.MagicItem)!);
            Assert.Contains(name, FieldFillAllowlist.ForProgrammatic(EntityType.MagicItem)!);
        }
        Assert.DoesNotContain("entries", FieldFillAllowlist.For(EntityType.MagicItem)!);
    }

    [Fact]
    public async Task FillFields_Feat_AddsCategory_NeverOverwrites_LeavesProseAlone()
    {
        var f = await FillOriginAsync("feats.json", """
            { "feat": [ { "name": "Alert", "source": "PHB", "category": "O", "repeatable": false,
                "prerequisite": [ { "level": 4 } ], "entries": [ "5etools prose" ] } ] }
            """, "Feat", "Alert", """{ "prerequisite": [ { "level": 1 } ], "entries": ["extracted prose"] }""",
            DataSources.Programmatic);

        Assert.Equal("O", f.GetProperty("category").GetString());
        Assert.False(f.GetProperty("repeatable").GetBoolean());
        Assert.Equal(1, f.GetProperty("prerequisite")[0].GetProperty("level").GetInt32()); // present: kept
        Assert.Equal("extracted prose", f.GetProperty("entries")[0].GetString());
    }

    [Fact]
    public async Task FillFields_2024Book_NeverFilledFrom2014Record()
    {
        // The XPHB canonical book only matches XPHB records; a same-named PHB record must not leak in.
        File.WriteAllText(Path.Combine(_fivetoolsDir, "races.json"), """
            { "race": [ { "name": "Human", "source": "PHB", "ability": [ { "str": 1 } ] } ] }
            """);
        File.WriteAllText(Path.Combine(_canonicalDir, "phb24.json"), $$"""
        {
          "schemaVersion": "1",
          "book": { "sourceBook": "XPHB", "edition": "Edition2024", "fileHash": "", "displayName": "Player's Handbook 2024" },
          "entities": [ {{Envelope("phb24.race.human", "Race", "Human", """{ "speed": 30 }""", DataSources.Programmatic)}} ]
        }
        """);

        var result = await _service.FillAsync(Record("XPHB"), TestContext.Current.CancellationToken);

        Assert.Equal(0, result.EntitiesTouched);
        var f = (await _loader.LoadAsync(Path.Combine(_canonicalDir, "phb24.json"), TestContext.Current.CancellationToken)).Entities.Single().Fields;
        Assert.False(f.TryGetProperty("ability", out _));
    }

    [Fact]
    public async Task FillFields_CopyStubOfARace_NeverReplacesTheFullRecord()
    {
        var f = await FillOriginAsync("races.json", """
            { "race": [ { "name": "Elf", "source": "PHB", "darkvision": 60 },
                        { "name": "Elf", "source": "PHB", "_copy": { "name": "Elf", "source": "XPHB" } } ] }
            """, "Race", "Elf", """{ "entries": [] }""", DataSources.Programmatic);

        Assert.Equal(60, f.GetProperty("darkvision").GetInt32());
    }

    private async Task<List<EntityEnvelope>> FillSubracesAsync(string fivetoolsJson, params (string name, string? raceName)[] canonical)
    {
        File.WriteAllText(Path.Combine(_fivetoolsDir, "races.json"), fivetoolsJson);
        var entities = string.Join(",", canonical.Select((c, i) => Envelope(
            $"phb14.subrace.s{i}", "Subrace", c.name,
            c.raceName is null ? """{ "entries": [] }""" : $$"""{ "raceName": "{{c.raceName}}", "entries": [] }""",
            DataSources.Programmatic)));
        File.WriteAllText(_canonicalPath, $$"""
        {
          "schemaVersion": "1",
          "book": { "sourceBook": "PHB", "edition": "Edition2014", "fileHash": "", "displayName": "Player's Handbook 2014" },
          "entities": [ {{entities}} ]
        }
        """);
        await _service.FillAsync(Record(SourceKey), TestContext.Current.CancellationToken);
        return (await _loader.LoadAsync(_canonicalPath, TestContext.Current.CancellationToken)).Entities.ToList();
    }

    [Fact]
    public async Task FillFields_SameNamedSubracesUnderDifferentRaces_EachGetsItsOwnRacesFields()
    {
        var entities = await FillSubracesAsync("""
            { "race": [], "subrace": [
                { "name": "Variant; Mark of Finding", "source": "PHB", "raceName": "Half-Orc", "darkvision": 60 },
                { "name": "Variant; Mark of Finding", "source": "PHB", "raceName": "Human", "darkvision": 0, "speed": 30 } ] }
            """, ("Variant; Mark of Finding", "Human"), ("Variant; Mark of Finding", "Half-Orc"));

        var human = entities[0].Fields;
        var halfOrc = entities[1].Fields;
        Assert.Equal(30, human.GetProperty("speed").GetInt32());
        Assert.False(human.TryGetProperty("darkvision", out var hd) && hd.GetInt32() == 60);
        Assert.Equal(60, halfOrc.GetProperty("darkvision").GetInt32());
        Assert.False(halfOrc.TryGetProperty("speed", out _));
    }

    [Fact]
    public async Task FillFields_AmbiguousSubraceKey_AndMissingRaceName_AreLeftUntouched()
    {
        var entities = await FillSubracesAsync("""
            { "race": [], "subrace": [
                { "name": "Ixalan", "source": "PHB", "raceName": "Goblin", "darkvision": 60 },
                { "name": "Ixalan", "source": "PHB", "raceName": "Goblin", "darkvision": 30 },
                { "name": "Wood Elf", "source": "PHB", "raceName": "Elf", "speed": 35 } ] }
            """, ("Ixalan", "Goblin"), ("Wood Elf", null));

        Assert.False(entities[0].Fields.TryGetProperty("darkvision", out _));   // same name + race twice: skipped
        Assert.False(entities[0].Fields.TryGetProperty("_fivetoolsFilledFields", out _));
        Assert.False(entities[1].Fields.TryGetProperty("speed", out _));        // no raceName on the canonical entity
    }

    [Fact]
    public async Task FillFields_PresentButNullKey_IsFilled_NullCountsAsMissing()
    {
        // A key whose stored value is JSON null counts as missing, so the merger fills it (a non-null value is never replaced).
        var f = await FillOriginAsync("races.json", """
            { "race": [ { "name": "Elf", "source": "PHB", "darkvision": 60 } ] }
            """, "Race", "Elf", """{ "darkvision": null, "entries": [] }""", DataSources.Programmatic);

        Assert.Equal(60, f.GetProperty("darkvision").GetInt32());
    }

    /// <summary>
    /// Real-data spot check (don't trust the fixture): the actual corpus file backing the Class/Subclass
    /// registry entries really does carry the allowlisted "hd"/"classFeatures" fields, so the field-fill has
    /// something to merge against real books, not just the hand-built fixture above.
    /// </summary>
    [Fact]
    public void RealFivetoolsClassFile_Carries_AllowlistedFields()
    {
        var path = TestPaths.RepoFile("5etools/class/class-fighter.json");

        using var doc = JsonDocument.Parse(File.ReadAllBytes(path));
        var fighter = doc.RootElement.GetProperty("class")[0];

        Assert.True(fighter.TryGetProperty("hd", out _));
        Assert.True(fighter.TryGetProperty("classFeatures", out _));
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); } catch { /* best effort */ }
    }
}