# <a id="DndMcpAICsharpFun_Features_PopularBuilds"></a> Namespace DndMcpAICsharpFun.Features.PopularBuilds

### Classes

 [BuildCompare](DndMcpAICsharpFun.Features.PopularBuilds.BuildCompare.md)

 [BuildDrift](DndMcpAICsharpFun.Features.PopularBuilds.BuildDrift.md)

On build or off build per character level (design rules 1-3). Names compare case-insensitively;
only the character level keys the build row, never <code>ClassLevel</code>.

 [BuildEdition](DndMcpAICsharpFun.Features.PopularBuilds.BuildEdition.md)

Maps a build's stored edition text to `DndVersion` in one place.

 [BuildFollowService](DndMcpAICsharpFun.Features.PopularBuilds.BuildFollowService.md)

A hero following a curated build: link, unlink, compare, status and per-level guidance. Never
changes the hero's levels; every call is scoped to the acting user.

 [BuildGuidance](DndMcpAICsharpFun.Features.PopularBuilds.BuildGuidance.md)

 [BuildMarker](DndMcpAICsharpFun.Features.PopularBuilds.BuildMarker.md)

The one-line on/off-build marker shown on the hero list and the hero page.

 [BuildPickValidator](DndMcpAICsharpFun.Features.PopularBuilds.BuildPickValidator.md)

Checks the allowed subclasses and feats of each progression row against the corpus option lists.

 [BuildPrefill](DndMcpAICsharpFun.Features.PopularBuilds.BuildPrefill.md)

Fills the subclass and ability-or-feat answers of a level from the build's row, and turns a
build's allowed values into something the plan's choice really offers. The one place that matching lives
(the level-up wizard and the new-hero page both use it).

 [BuildRequirementService](DndMcpAICsharpFun.Features.PopularBuilds.BuildRequirementService.md)

Works out a build's needs from the class data. Scoped because the class data source is.

 [BuildRequirements](DndMcpAICsharpFun.Features.PopularBuilds.BuildRequirements.md)

The minimum ability scores a build needs to reach level 20, worked out from the books' multiclass rules.

 [HeroBuildStatus](DndMcpAICsharpFun.Features.PopularBuilds.HeroBuildStatus.md)

 [PickDifference](DndMcpAICsharpFun.Features.PopularBuilds.PickDifference.md)

 [PopularBuildRepository](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildRepository.md)

Persistence for `PopularBuild`; short-lived contexts per call (Blazor-safe).

 [PopularBuildSeeder](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildSeeder.md)

Adds the starting list of popular builds from a JSON file; never overwrites an existing build. Once per
build it also fills the allowed subclass and feat lists of rows that have none.

 [PopularBuildService](DndMcpAICsharpFun.Features.PopularBuilds.PopularBuildService.md)

Validation, admin-gated writes and filtering for popular builds.

 [SaveResult](DndMcpAICsharpFun.Features.PopularBuilds.SaveResult.md)

 [ScoreNeed](DndMcpAICsharpFun.Features.PopularBuilds.ScoreNeed.md)

The multiclass ability score a build asks of a hero for one class: <code>Groups</code> are any-of groups of
all-of scores, as `MulticlassInfo` keeps them.

### Enums

 [BuildState](DndMcpAICsharpFun.Features.PopularBuilds.BuildState.md)

 [PickKind](DndMcpAICsharpFun.Features.PopularBuilds.PickKind.md)

