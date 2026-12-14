using System.Text.Json;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.PopularBuilds;

/// <summary>Adds the starting list of popular builds from a JSON file; never overwrites an existing build. Once per
/// build it also fills the allowed subclass and feat lists of rows that have none.</summary>
/// <remarks>The pick validator is scoped (it reads the scoped class data), so each run resolves it in its own scope.</remarks>
public sealed class PopularBuildSeeder(
    PopularBuildRepository repo, IServiceScopeFactory scopes, TimeProvider time, ILogger<PopularBuildSeeder> logger)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>Returns the number of builds added. Missing or malformed files add nothing and never throw.</summary>
    public async Task<int> SeedAsync(string path, CancellationToken ct)
    {
        List<PopularBuild>? builds;
        try
        {
            if (!File.Exists(path))
            {
                logger.LogError("Popular builds seed file not found at {Path}; nothing seeded", path);
                return 0;
            }
            await using var stream = File.OpenRead(path);
            builds = await JsonSerializer.DeserializeAsync<List<PopularBuild>>(stream, Json, ct);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            logger.LogError(ex, "Popular builds seed file {Path} could not be read; nothing seeded", path);
            return 0;
        }
        if (builds is null)
            return 0;

        var present = await repo.SlugsAsync(ct);
        var known = new HashSet<string>(await repo.SeededSlugsAsync(ct), StringComparer.Ordinal);
        using var scope = scopes.CreateScope();
        var validator = scope.ServiceProvider.GetRequiredService<BuildPickValidator>();
        var added = 0;
        for (var i = 0; i < builds.Count; i++)
        {
            var build = builds[i];
            try
            {
                var errors = PopularBuildService.Validate(build);
                if (errors.Count > 0)
                {
                    logger.LogWarning("Skipping seed build #{Index} '{Slug}': {Errors}",
                        i, build?.Slug, string.Join(" ", errors));
                    continue;
                }

                var isNew = known.Add(build!.Slug);
                if (isNew && present.Contains(build.Slug))
                {
                    await repo.MarkSeededAsync(build.Slug, time.GetUtcNow(), ct);
                    isNew = false;
                }
                else if (!isNew && !present.Contains(build.Slug))
                {
                    continue; // seeded before, then deleted or renamed by an admin: stays gone
                }

                var orderErrors = BuildPickValidator.AbilityOrderErrors(build);
                if (orderErrors.Count > 0)
                {
                    logger.LogWarning("Seed build '{Slug}': ability order not stored: {Errors}", build.Slug, string.Join(" ", orderErrors));
                    build.AbilityOrder = null;
                }
                var hasOrder = build.AbilityOrder is { Count: > 0 };
                var picksValid = await PicksAreValidAsync(validator, build, ct);
                var picks = PicksByLevel(build);
                var now = time.GetUtcNow();

                if (isNew)
                {
                    if (!picksValid)
                        build.Progression = [.. build.Progression.Select(s => s with { Subclasses = null, Feats = null })];
                    build.Id = 0;
                    build.CreatedAt = build.UpdatedAt = now;
                    await repo.AddSeededAsync(build, now, ct,
                        picksSeededAt: picksValid ? now : null, abilityOrderSeededAt: hasOrder ? now : null);
                    added++;
                }
                else
                {
                    if (picksValid && await repo.GetPicksSeededAtAsync(build.Slug, ct) is null)
                        await repo.BackfillPicksAsync(build.Slug, picks, now, ct);
                    if (hasOrder && await repo.GetAbilityOrderSeededAtAsync(build.Slug, ct) is null)
                        await repo.BackfillAbilityOrderAsync(build.Slug, build.AbilityOrder!, now, ct);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Skipping seed build #{Index} '{Slug}': it could not be saved", i, build?.Slug);
            }
        }
        if (added > 0)
            logger.LogInformation("Seeded {Count} popular builds", added);
        return added;
    }

    /// <summary>True when every pick of the file entry is a real option. A failure (bad value, lists not loaded, store
    /// error) is logged by slug and means nothing is stored or stamped now; the next run tries again.</summary>
    private async Task<bool> PicksAreValidAsync(BuildPickValidator validator, PopularBuild build, CancellationToken ct)
    {
        try
        {
            var errors = await validator.ValidateAsync(build, ct);
            if (errors.Count == 0) return true;
            logger.LogWarning("Seed build '{Slug}': picks not stored this run: {Errors}", build.Slug, string.Join(" ", errors));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Seed build '{Slug}': picks not stored this run, option lists unavailable", build.Slug);
        }
        return false;
    }

    private static Dictionary<int, (string Class, IReadOnlyList<string>? Subclasses, IReadOnlyList<string>? Feats)> PicksByLevel(PopularBuild build) =>
        build.Progression
            .Where(s => s.Subclasses is { Count: > 0 } || s.Feats is { Count: > 0 })
            .GroupBy(s => s.Level)
            .ToDictionary(g => g.Key, g => (g.First().Class, g.First().Subclasses, g.First().Feats));
}