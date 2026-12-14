using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.PopularBuilds;

public enum BuildState { OnBuild, OffBuild, OtherEdition }

/// <param name="OffSince">Lowest character level off build; null when on build or the edition differs.</param>
public sealed record HeroBuildStatus(PopularBuild Build, BuildState State, int? OffSince);

public sealed record BuildCompare(bool EditionMatches, int? OffSince);

/// <param name="Row">Null means the build has no guidance for this level.</param>
public sealed record BuildGuidance(PopularBuild Build, ProgressionStep? Row);

/// <summary>Maps a build's stored edition text to <see cref="DndVersion"/> in one place.</summary>
public static class BuildEdition
{
    public const string Text2014 = "2014";
    public const string Text2024 = "2024";

    public static bool TryParse(string? text, out DndVersion edition)
    {
        switch (text)
        {
            case Text2014: edition = DndVersion.Edition2014; return true;
            case Text2024: edition = DndVersion.Edition2024; return true;
            default: edition = default; return false;
        }
    }

    public static bool Matches(PopularBuild build, DndVersion edition) =>
        TryParse(build.Edition, out var e) && e == edition;

    public static string Text(DndVersion edition) =>
        edition == DndVersion.Edition2024 ? Text2024 : Text2014;
}

/// <summary>A hero following a curated build: link, unlink, compare, status and per-level guidance. Never
/// changes the hero's levels; every call is scoped to the acting user.</summary>
public sealed class BuildFollowService(HeroRepository heroes, PopularBuildRepository builds)
{
    public async Task<HeroBuildStatus?> StatusAsync(long heroId, long userId, CancellationToken ct = default)
    {
        var found = await heroes.GetForUserAsync(heroId, userId);
        if (found is null || found.Value.Hero.BuildId is not { } buildId) return null;
        var build = await builds.GetAsync(buildId, ct);
        return StatusFor(found.Value.Hero, found.Value.Edition, build);
    }

    /// <summary>Pure status for a hero whose build is already loaded (the hero list).</summary>
    public HeroBuildStatus? StatusFor(Hero hero, DndVersion edition, PopularBuild? build)
    {
        if (hero.BuildId is null || build is null) return null;
        if (!BuildEdition.Matches(build, edition)) return new HeroBuildStatus(build, BuildState.OtherEdition, null);
        var levels = hero.LatestSnapshot?.Sheet.LevelHistory ?? [];
        var off = BuildDrift.OffBuildSince(build, levels);
        return new HeroBuildStatus(build, off is null ? BuildState.OnBuild : BuildState.OffBuild, off);
    }

    /// <summary>Compares the hero with a build without linking anything; null for an unknown hero or build.</summary>
    public async Task<BuildCompare?> CompareAsync(long heroId, long userId, int buildId, CancellationToken ct = default)
    {
        var found = await heroes.GetForUserAsync(heroId, userId);
        if (found is null) return null;
        var build = await builds.GetAsync(buildId, ct);
        if (build is null) return null;
        if (!BuildEdition.Matches(build, found.Value.Edition)) return new BuildCompare(false, null);
        var levels = found.Value.Hero.LatestSnapshot?.Sheet.LevelHistory ?? [];
        return new BuildCompare(true, BuildDrift.OffBuildSince(build, levels));
    }

    /// <summary>Error text, or null when the link was stored.</summary>
    public async Task<string?> LinkAsync(long heroId, long userId, int buildId, CancellationToken ct = default)
    {
        var found = await heroes.GetForUserAsync(heroId, userId);
        if (found is null) return "Hero not found.";
        var build = await builds.GetAsync(buildId, ct);
        if (build is null) return "Build not found.";
        if (!BuildEdition.Matches(build, found.Value.Edition))
            return $"This build is for {build.Edition}; the hero plays {BuildEdition.Text(found.Value.Edition)}.";
        return await heroes.SetBuildAsync(heroId, userId, buildId) ? null : "Hero not found.";
    }

    public async Task UnlinkAsync(long heroId, long userId, CancellationToken ct = default) =>
        await heroes.SetBuildAsync(heroId, userId, null);

    /// <summary>The build and its row for a character level; null when not linked, the build is gone or its
    /// edition no longer matches the hero's.</summary>
    public async Task<BuildGuidance?> GuidanceAsync(long heroId, long userId, int characterLevel, CancellationToken ct = default)
    {
        var found = await heroes.GetForUserAsync(heroId, userId);
        if (found is null || found.Value.Hero.BuildId is not { } buildId) return null;
        var build = await builds.GetAsync(buildId, ct);
        if (build is null || !BuildEdition.Matches(build, found.Value.Edition)) return null;
        return new BuildGuidance(build, BuildDrift.RowFor(build, characterLevel));
    }
}
