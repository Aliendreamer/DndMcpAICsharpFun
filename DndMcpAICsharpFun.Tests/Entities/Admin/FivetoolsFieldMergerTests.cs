using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Admin;

public class FivetoolsFieldMergerTests
{
    private static JsonElement J(string json) => JsonDocument.Parse(json).RootElement.Clone();
    private static readonly IReadOnlySet<string> ClassAllow =
        new HashSet<string> { "hd", "classFeatures", "subclassTitle" };

    [Fact]
    public void FillsMissingAllowlistedFields_recordsProvenance_leavesEntriesAlone()
    {
        var entity = J("""{ "entries": ["prose"] }""");
        var five = J("""{ "hd": {"faces":12}, "classFeatures": ["Rage"], "subclassTitle": "Path", "entries": ["5e prose"], "hasFluff": true }""");

        var (merged, changed) = FivetoolsFieldMerger.Merge(entity, ClassAllow, five);

        changed.Should().BeTrue();
        merged.GetProperty("hd").GetProperty("faces").GetInt32().Should().Be(12);
        merged.GetProperty("classFeatures").GetArrayLength().Should().Be(1);
        merged.GetProperty("entries")[0].GetString().Should().Be("prose");   // extraction prose untouched
        merged.TryGetProperty("hasFluff", out _).Should().BeFalse();          // non-allowlisted 5etools field NOT pulled
        merged.GetProperty("_fivetoolsFilledFields").EnumerateArray()
            .Select(x => x.GetString()).Should().BeEquivalentTo(["hd", "classFeatures", "subclassTitle"]);
    }

    [Fact]
    public void NeverOverwritesAnExtractionProducedField()
    {
        var entity = J("""{ "hd": {"faces":10} }""");           // extraction already has hd, NOT provenance-marked
        var five = J("""{ "hd": {"faces":12} }""");
        var (merged, changed) = FivetoolsFieldMerger.Merge(entity, ClassAllow, five);
        merged.GetProperty("hd").GetProperty("faces").GetInt32().Should().Be(10);   // extraction wins
    }

    [Fact]
    public void Phb14FighterMulticlassingNull_IsFilledFromThe5etoolsPhbRecord()
    {
        // phb14.json stores "multiclassing": null on every class but Wizard; null counts as missing.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "5etools", "class"))) dir = dir.Parent;
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "5etools", "class", "class-fighter.json")));
        var five = doc.RootElement.GetProperty("class").EnumerateArray()
            .First(c => c.GetProperty("name").GetString() == "Fighter" && c.GetProperty("source").GetString() == "PHB").Clone();
        var allow = new HashSet<string> { "multiclassing" };

        var (merged, changed) = FivetoolsFieldMerger.Merge(J("""{ "hd": {"faces":10}, "multiclassing": null }"""), allow, five);

        changed.Should().BeTrue();
        merged.GetProperty("multiclassing").GetProperty("requirements").GetProperty("or").GetArrayLength().Should().Be(1);
        merged.GetProperty("_fivetoolsFilledFields").EnumerateArray().Select(x => x.GetString()).Should().Equal("multiclassing");
        // A non-null value is still never overwritten.
        var (kept, keptChanged) = FivetoolsFieldMerger.Merge(J("""{ "multiclassing": {"requirements": {"str": 99}} }"""), allow, five);
        keptChanged.Should().BeFalse();
        kept.GetProperty("multiclassing").GetProperty("requirements").GetProperty("str").GetInt32().Should().Be(99);
    }

    [Fact]
    public void ReRun_isByteIdentical_idempotent()
    {
        var entity = J("""{ "entries": ["p"] }""");
        var five = J("""{ "hd": {"faces":8}, "classFeatures": ["X"], "subclassTitle": "T" }""");
        var (first, _) = FivetoolsFieldMerger.Merge(entity, ClassAllow, five);
        var (second, changed2) = FivetoolsFieldMerger.Merge(first, ClassAllow, five);
        second.GetRawText().Should().Be(first.GetRawText());
        changed2.Should().BeFalse();
    }
}