using System.Text;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.PopularBuilds;
using DndMcpAICsharpFun.Tests.Resolution;

namespace DndMcpAICsharpFun.Tests.Entities;

/// <summary>
/// Every counter the two Player's Handbooks give by class, subclass, species and feat at levels 1 to 20 (every ability
/// at +3), compared with a recorded file, so a changed number shows in the diff. A line stands where something changes.
/// To record again, after a change that is meant: <c>UPDATE_RECORDING=1 dotnet test ... --filter ~FeatureUseRecording</c>.
/// </summary>
public sealed class FeatureUseRecordingTests
{
    private const string Recording = "DndMcpAICsharpFun.Tests/Entities/Recordings/feature-uses.txt";
    private const string NoClass = "Commoner";

    [Fact]
    public async Task EveryCounter_IsAsRecorded()
    {
        var text = new StringBuilder();
        foreach (var (book, edition) in new[] { ("phb14", "2014"), ("phb24", "2024") })
            await RecordAsync(text, book, edition);

        var path = TestPaths.RepoFile(Recording);
        if (Environment.GetEnvironmentVariable("UPDATE_RECORDING") == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, text.ToString(), TestContext.Current.CancellationToken);
            return;
        }

        var recorded = (await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken)).ReplaceLineEndings("\n");
        text.ToString().Split('\n').Should().Equal(recorded.Split('\n'));
    }

    private static async Task RecordAsync(StringBuilder text, string book, string edition)
    {
        var file = await new CanonicalJsonLoader().LoadAsync(
            Path.Combine(CanonicalBooks.Dir(), $"{book}.json"), TestContext.Current.CancellationToken);
        var entities = file.Entities.ToDictionary(e => e.Id);
        var uses = file.FeatureUses.Select(u => StructuredFactProjector.Resolve(file, entities[u.EntityId], u))
            .OfType<FeatureUse>().ToList();
        uses.Should().HaveCount(file.FeatureUses.Count, "no entry may wait for a table");

        foreach (var c in Named(file, EntityType.Class))
            Walk(text, $"{edition} {c.Name}", uses, level => Sheet(c.Name, level, ""));
        foreach (var s in Named(file, EntityType.Subclass))
        {
            var className = FeatureUseColumns.ClassName(s)!;
            var own = uses.Where(u => u.EntityType == EntityType.Subclass).ToList();
            Walk(text, $"{edition} {className} / {s.Name}", own, level => Sheet(className, level, s.Name));
        }

        foreach (var species in uses.Where(u => u.EntityType is EntityType.Race or EntityType.Subrace)
                     .Select(u => u.EntityName).Distinct().Order(StringComparer.Ordinal))
        {
            Walk(text, $"{edition} species {species}", uses, level =>
            {
                var sheet = Sheet(NoClass, level, "");
                sheet.Race = species;
                return sheet;
            });
        }

        foreach (var feat in uses.Where(u => u.EntityType == EntityType.Feat)
                     .Select(u => u.EntityName).Distinct().Order(StringComparer.Ordinal))
        {
            Walk(text, $"{edition} feat {feat}", uses, level =>
            {
                var sheet = Sheet(NoClass, level, "");
                sheet.Features = [new CharacterFeature { Name = feat }];
                return sheet;
            });
        }
    }

    private static IEnumerable<EntityEnvelope> Named(CanonicalJsonFile file, EntityType type) =>
        file.Entities.Where(e => e.Type == type).OrderBy(e => e.Name, StringComparer.Ordinal);

    private static CharacterSheet Sheet(string className, int level, string subclass) => new()
    {
        Strength = 16, Dexterity = 16, Constitution = 16, Intelligence = 16, Wisdom = 16, Charisma = 16,
        Classes = [new ClassLevel { Class = className, Level = level, Subclass = subclass }],
    };

    /// <summary>One line a counter at the level where it appears or changes.</summary>
    private static void Walk(
        StringBuilder text, string who, IReadOnlyList<FeatureUse> uses, Func<int, CharacterSheet> sheet)
    {
        var before = new Dictionary<string, string>();
        for (var level = 1; level <= 20; level++)
        {
            var read = FeatureUseRules.Read(sheet(level), new HeroState(), uses);
            var now = read.Counters.ToDictionary(c => c.Key, Line);
            foreach (var name in read.WithoutCount) now[$"without {name}"] = $"{name}: count not in the books";
            foreach (var (key, line) in now)
                if (before.GetValueOrDefault(key) != line) text.Append($"{who} {level}: {line}\n");
            foreach (var key in before.Keys.Except(now.Keys))
                text.Append($"{who} {level}: {key} gone\n");
            before = now;
        }
    }

    private static string Line(HeroCounter c) =>
        $"{c.Name} [{c.Key}] {c.Max?.ToString() ?? "unlimited"}, short rest {Back(c.ShortRest)}, long rest {Back(c.LongRest)}"
        + (c.CanWait ? ", can wait" : "");

    private static string Back(UsesBack back) => back.All ? "all" : back.Number == 0 ? "nothing" : back.Number.ToString();
}
