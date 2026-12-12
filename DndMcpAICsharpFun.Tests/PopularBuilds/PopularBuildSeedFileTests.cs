using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

public sealed class PopularBuildSeedFileTests
{
    private static List<PopularBuild> Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "popular-builds.json");
        File.Exists(path).Should().BeTrue("the seed file is copied to the output directory");
        return JsonSerializer.Deserialize<List<PopularBuild>>(File.ReadAllText(path), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }

    [Fact]
    public void SeedFile_EveryEntryIsValid_SlugsUnique_AndCoversBothEditions()
    {
        var builds = Load();

        builds.Should().HaveCount(19);
        foreach (var b in builds)
        {
            PopularBuildService.Validate(b).Should().BeEmpty($"'{b.Slug}' must be valid");
            b.Progression.Count.Should().BeInRange(6, 12, $"'{b.Slug}' progression rows");
            b.Summary.Should().NotBeNullOrWhiteSpace();
            b.HowItWorks.Should().NotBeNullOrWhiteSpace();
            b.SourceTitle.Should().NotBeNullOrWhiteSpace();
        }
        builds.Select(b => b.Slug).Should().OnlyHaveUniqueItems();
        builds.Count(b => b.Edition == "2014").Should().Be(12);
        builds.Count(b => b.Edition == "2024").Should().Be(7);
    }
}