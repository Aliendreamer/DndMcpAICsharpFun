using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

public sealed class BuildMarkerTextTests
{
    private static PopularBuild Build(string edition) => new() { Name = "Sorlock", Edition = edition };

    [Fact]
    public void OnBuild_NamesTheBuild() =>
        BuildMarker.Text(new HeroBuildStatus(Build("2024"), BuildState.OnBuild, null))
            .Should().Be("On build: Sorlock");

    [Fact]
    public void OffBuild_GivesTheLevel() =>
        BuildMarker.Text(new HeroBuildStatus(Build("2024"), BuildState.OffBuild, 6))
            .Should().Be("Off build since level 6");

    [Fact]
    public void OtherEdition_GivesTheBuildEdition() =>
        BuildMarker.Text(new HeroBuildStatus(Build("2014"), BuildState.OtherEdition, null))
            .Should().Be("Build is for 2014");
}
