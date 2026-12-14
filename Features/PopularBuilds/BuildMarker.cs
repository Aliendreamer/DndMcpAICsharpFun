namespace DndMcpAICsharpFun.Features.PopularBuilds;

/// <summary>The one-line on/off-build marker shown on the hero list and the hero page.</summary>
public static class BuildMarker
{
    public static string Text(HeroBuildStatus status) => status.State switch
    {
        BuildState.OnBuild => $"On build: {status.Build.Name}",
        BuildState.OffBuild => $"Off build since level {status.OffSince}",
        _ => $"Build is for {status.Build.Edition}",
    };
}
