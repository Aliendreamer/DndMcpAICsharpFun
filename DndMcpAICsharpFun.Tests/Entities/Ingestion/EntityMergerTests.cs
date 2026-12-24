using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Entities;

namespace DndMcpAICsharpFun.Tests.Entities.Ingestion;

public class EntityMergerTests
{
    private static EntityEnvelope MakeEnvelope(
        string id = "tce.class.foo",
        EntityType type = EntityType.Class,
        string fields = "{}",
        string canonicalText = "",
        bool srd = false,
        bool srd52 = false,
        bool basicRules2024 = false,
        IReadOnlyList<string>? keywords = null,
        int? page = null,
        string dataSource = "llm",
        string name = "Foo") =>
        new(
            Id: id, Type: type, Name: name, SourceBook: "TCE", Edition: "Edition2014",
            Page: page,
            FirstAppearedIn: new FirstAppearance("TCE", "Edition2014", page),
            RevisedIn: Array.Empty<Revision>(),
            SettingTags: Array.Empty<string>(),
            CanonicalText: canonicalText,
            Fields: JsonDocument.Parse(fields).RootElement.Clone(),
            DataSource: dataSource,
            Srd: srd, Srd52: srd52, BasicRules2024: basicRules2024,
            Keywords: keywords ?? Array.Empty<string>());

    [Fact]
    public void Fields_structured_values_come_from_5etools_and_narrative_stays_ours()
    {
        using var _ = new AssertionScope();
        foreach (var (row, ours, theirs, key, expected) in new (string, string, string, string, string)[]
        {
            // OCR noise "l/4" gives way to the clean 5etools "1/4".
            ("5etools scalar wins", """{"cr":"l/4"}""", """{"cr":"1/4"}""", "cr", "\"1/4\""),
            ("5etools fills a missing field", """{"level":3}""", """{"level":3,"components":{"v":true,"s":true}}""", "components", """{"v":true,"s":true}"""),
            ("ours kept when 5etools lacks it", """{"level":3,"customField":"ours"}""", """{"level":3}""", "customField", "\"ours\""),
            ("entries", """{"entries":["Our lore prose."]}""", """{"entries":["5etools terse text."]}""", "entries", """["Our lore prose."]"""),
            ("description", """{"description":"Our description."}""", """{"description":"5etools description."}""", "description", "\"Our description.\""),
            ("text", """{"text":"Our text."}""", """{"text":"5etools text."}""", "text", "\"Our text.\""),
            ("*Entries", """{"classEntries":["Canonical class prose."]}""", """{"classEntries":["5etools class prose."]}""", "classEntries", """["Canonical class prose."]"""),
        })
        {
            var merged = EntityMerger.Merge(MakeEnvelope(fields: ours), MakeEnvelope(fields: theirs, dataSource: "5etools"));

            merged.Fields.GetProperty(key).GetRawText().Should().Be(expected, "{0}", row);
        }
    }

    [Fact]
    public void Name_and_data_source_are_protected_when_manual()
    {
        var merged = EntityMerger.Merge(
            MakeEnvelope(name: "OCR Noisy Name", dataSource: "llm"), MakeEnvelope(name: "Clean Name", dataSource: "5etools"));

        merged.Name.Should().Be("Clean Name");
        merged.DataSource.Should().Be("llm");

        var manual = EntityMerger.Merge(
            MakeEnvelope(name: "Hand Corrected", dataSource: "manual"), MakeEnvelope(name: "5etools Name", dataSource: "5etools"));

        manual.Name.Should().Be("Hand Corrected");
        manual.DataSource.Should().Be("manual");
    }

    [Fact]
    public void Srd_flags_win_only_when_the_existing_record_is_5etools()
    {
        var canonical = MakeEnvelope(srd: false, srd52: false, basicRules2024: false);

        var merged = EntityMerger.Merge(canonical, MakeEnvelope(srd: true, srd52: true, basicRules2024: true, dataSource: "5etools"));
        merged.Srd.Should().BeTrue();
        merged.Srd52.Should().BeTrue();
        merged.BasicRules2024.Should().BeTrue();

        var other = EntityMerger.Merge(canonical, MakeEnvelope(srd: true, srd52: true, basicRules2024: true, dataSource: "llm"));
        other.Srd.Should().BeFalse();
        other.Srd52.Should().BeFalse();
        other.BasicRules2024.Should().BeFalse();
    }

    [Fact]
    public void Fivetools_type_wins_only_over_Class()
    {
        var existing = MakeEnvelope(type: EntityType.Subclass, dataSource: "5etools");

        EntityMerger.Merge(MakeEnvelope(type: EntityType.Class), existing).Type.Should().Be(EntityType.Subclass);
        EntityMerger.Merge(MakeEnvelope(type: EntityType.Spell), existing).Type.Should().Be(EntityType.Spell);
    }

    [Fact]
    public void Keywords_are_united_page_comes_from_existing_and_text_from_canonical()
    {
        var merged = EntityMerger.Merge(
            MakeEnvelope(keywords: ["fiend", "demon"], page: 42, canonicalText: "canonical text"),
            MakeEnvelope(keywords: ["demon", "shapechanger"], page: 10, canonicalText: "old", dataSource: "5etools"));

        merged.Keywords.Should().BeEquivalentTo(["fiend", "demon", "shapechanger"]);
        merged.Page.Should().Be(10);
        merged.CanonicalText.Should().Be("canonical text");

        EntityMerger.Merge(MakeEnvelope(page: 42), MakeEnvelope(page: null, dataSource: "5etools")).Page.Should().Be(42);
    }
}
