using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

namespace DndMcpAICsharpFun.Tests.Encounters;

public sealed class DifficultyNamesTests
{
    [Fact]
    public void Each_edition_calls_its_bands_by_its_own_names()
    {
        using var _ = new AssertionScope();
        foreach (var (edition, band, name) in new[]
        {
            (DndVersion.Edition2014, Difficulty.Trivial, "Trivial"),
            (DndVersion.Edition2014, Difficulty.Easy, "Easy"),
            (DndVersion.Edition2014, Difficulty.Medium, "Medium"),
            (DndVersion.Edition2014, Difficulty.Hard, "Hard"),
            (DndVersion.Edition2014, Difficulty.Deadly, "Deadly"),
            (DndVersion.Edition2024, Difficulty.Trivial, "Trivial"),
            (DndVersion.Edition2024, Difficulty.Easy, "Low"),
            (DndVersion.Edition2024, Difficulty.Medium, "Moderate"),
            (DndVersion.Edition2024, Difficulty.Hard, "High"),
        })
        {
            DifficultyNames.Of(band, edition).Should().Be(name, $"{edition} {band}");
        }
    }
}
