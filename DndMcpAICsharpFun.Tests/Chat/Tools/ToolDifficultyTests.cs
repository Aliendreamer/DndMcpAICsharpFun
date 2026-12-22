using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Encounters;

namespace DndMcpAICsharpFun.Tests.Chat.Tools;

public sealed class ToolDifficultyTests
{
    [Theory]
    [InlineData("trivial", Difficulty.Trivial)]
    [InlineData("Easy", Difficulty.Easy)]
    [InlineData("medium", Difficulty.Medium)]
    [InlineData(" HARD ", Difficulty.Hard)]
    [InlineData("deadly", Difficulty.Deadly)]
    [InlineData("brutal", Difficulty.Medium)]
    [InlineData("", Difficulty.Medium)]
    [InlineData(null, Difficulty.Medium)]
    public void A_difficulty_is_read_from_text_and_anything_else_is_medium(string? text, Difficulty expected) =>
        ToolDifficulty.Parse(text).Should().Be(expected);
}
