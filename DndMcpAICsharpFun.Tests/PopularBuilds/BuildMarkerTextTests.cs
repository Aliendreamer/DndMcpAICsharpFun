using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

public sealed class BuildMarkerTextTests
{
    private static PopularBuild Build(string edition) => new() { Name = "Sorlock", Edition = edition };

    [Fact]
    public void OffBuild_GivesTheLevel() =>
        BuildMarker.Text(new HeroBuildStatus(Build("2024"), BuildState.OffBuild, 6))
            .Should().Be("Off build since level 6");
}
