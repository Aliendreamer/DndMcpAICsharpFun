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
            b.Progression.Count.Should().BeInRange(6, 20, $"'{b.Slug}' progression rows");
            b.Summary.Should().NotBeNullOrWhiteSpace();
            b.HowItWorks.Should().NotBeNullOrWhiteSpace();
            b.SourceTitle.Should().NotBeNullOrWhiteSpace();
        }
        builds.Select(b => b.Slug).Should().OnlyHaveUniqueItems();
        builds.Count(b => b.Edition == "2014").Should().Be(12);
        builds.Count(b => b.Edition == "2024").Should().Be(7);
    }

    [Fact]
    public async Task SeedFile_EveryDraftedPick_PassesTheValidatorAgainstCanonicalBooks()
    {
        var validator = new BuildPickValidator(new CanonicalBooks.OptionData());

        foreach (var b in Load())
        {
            var errors = await validator.ValidateAsync(b, TestContext.Current.CancellationToken);
            errors.Should().BeEmpty($"'{b.Slug}' picks must be real option names");
        }
    }

    [Fact]
    public void SeedFile_EveryBuildHasAValidAbilityOrder()
    {
        foreach (var b in Load())
        {
            b.AbilityOrder.Should().NotBeNullOrEmpty($"'{b.Slug}' needs an ability order");
            BuildPickValidator.AbilityOrderErrors(b).Should().BeEmpty($"'{b.Slug}' ability order");
        }
    }

    [Fact]
    public void SeedFile_AtLeastOneBuildHasPicks()
    {
        var steps = Load().SelectMany(b => b.Progression).ToList();

        steps.Any(s => s.Subclasses is { Count: > 0 }).Should().BeTrue();
        steps.Any(s => s.Feats is { Count: > 0 }).Should().BeTrue();
    }

    [Fact]
    public void SeedFile_EveryProgressionRunsToLevel20_WithConsistentClassSplit()
    {
        foreach (var b in Load())
        {
            var rows = b.Progression;
            rows[^1].Level.Should().Be(20, $"'{b.Slug}' must end at level 20");
            rows.Select(r => r.Level).Should().BeInAscendingOrder($"'{b.Slug}' levels").And.OnlyHaveUniqueItems();

            var reached = new Dictionary<string, int>();
            foreach (var row in rows)
            {
                reached[row.Class] = row.ClassLevel;
                row.Level.Should().Be(reached.Values.Sum(),
                    $"'{b.Slug}' level {row.Level} ({row.Class} {row.ClassLevel}) must equal the class levels reached so far");
            }

            foreach (var group in rows.GroupBy(r => r.Class))
            {
                b.Classes.Should().Contain(group.Key, $"'{b.Slug}' row class");
                group.Select(r => r.ClassLevel).Should().BeInAscendingOrder($"'{b.Slug}' {group.Key} class levels")
                    .And.OnlyHaveUniqueItems();
            }

            rows.GroupBy(r => r.Class).Sum(g => g.Max(r => r.ClassLevel))
                .Should().Be(20, $"'{b.Slug}' final class levels must sum to 20");
        }
    }
}