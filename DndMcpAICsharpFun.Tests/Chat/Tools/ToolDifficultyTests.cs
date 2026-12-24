using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Tests.Chat.Tools;

public sealed class ToolDifficultyTests
{
    [Fact]
    public void A_difficulty_is_read_from_text_and_anything_else_is_medium()
    {
        using var _ = new AssertionScope();
        foreach (var (text, expected) in new (string?, Difficulty)[]
        {
            ("trivial", Difficulty.Trivial), ("Easy", Difficulty.Easy), ("medium", Difficulty.Medium),
            (" HARD ", Difficulty.Hard), ("deadly", Difficulty.Deadly), ("brutal", Difficulty.Medium),
            ("", Difficulty.Medium), (null, Difficulty.Medium),
        })
            ToolDifficulty.Parse(text).Should().Be(expected, $"text '{text}'");
    }
}
