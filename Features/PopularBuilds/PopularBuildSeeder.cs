using System.Text.Json;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.PopularBuilds;

/// <summary>Adds the starting list of popular builds from a JSON file; never overwrites an existing build.</summary>
public sealed class PopularBuildSeeder(
    PopularBuildRepository repo, TimeProvider time, ILogger<PopularBuildSeeder> logger)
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
                if (!known.Add(build!.Slug))
                    continue;

                if (present.Contains(build.Slug))
                {
                    await repo.MarkSeededAsync(build.Slug, time.GetUtcNow(), ct);
                    continue;
                }

                build.Id = 0;
                build.CreatedAt = build.UpdatedAt = time.GetUtcNow();
                await repo.AddSeededAsync(build, build.CreatedAt, ct);
                added++;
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
}