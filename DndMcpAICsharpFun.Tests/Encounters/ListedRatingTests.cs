using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Tests.Encounters;

public sealed class ListedRatingTests
{
    [Fact]
    public void Only_a_2024_row_with_a_party_is_rated_anew()
    {
        // 700 XP for four level 3 heroes (2024: Low 600, Moderate 900) is Medium; "stored" is what the row says.
        (DndVersion Edition, int[] Party, Difficulty Stored, Difficulty Listed)[] rows =
        [
            (DndVersion.Edition2024, [3, 3, 3, 3], Difficulty.Easy, Difficulty.Medium),
            (DndVersion.Edition2024, [], Difficulty.Easy, Difficulty.Easy),
            (DndVersion.Edition2014, [3, 3, 3, 3], Difficulty.Easy, Difficulty.Easy),
        ];

        using var _ = new AssertionScope();
        foreach (var (edition, party, stored, listed) in rows)
            ListedRating.Of(edition, stored, party, 700, [new EncounterMonster("ogre", "Ogre", 1, 3, 700)])
                .Should().Be(listed, $"{edition}, party of {party.Length}");
    }
}