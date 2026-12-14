using System.Security.Claims;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;

using Microsoft.AspNetCore.Authorization;

namespace DndMcpAICsharpFun.Features.PopularBuilds;

public sealed record SaveResult(bool Saved, IReadOnlyList<string> Errors);

/// <summary>Validation, admin-gated writes and filtering for popular builds.</summary>
public sealed partial class PopularBuildService(
    PopularBuildRepository repo, IAuthorizationService authz, TimeProvider time, BuildPickValidator picks)
{
    private const string AdminOnly = "Only admins can change builds.";

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex SlugPattern();

    public static IReadOnlyList<string> Validate(PopularBuild? b)
    {
        if (b is null)
            return ["Build is required."];
        var errors = new List<string>();
        if (string.IsNullOrEmpty(b.Slug) || b.Slug.Length > 60 || !SlugPattern().IsMatch(b.Slug))
            errors.Add("Short name must be lowercase letters, digits and hyphens (max 60).");
        if (string.IsNullOrWhiteSpace(b.Name))
            errors.Add("Name is required.");
        if (b.Edition is not ("2014" or "2024"))
            errors.Add("Edition must be 2014 or 2024.");
        if (b.Classes is null || b.Classes.Count == 0 || b.Classes.Any(string.IsNullOrWhiteSpace))
            errors.Add("At least one class is required.");
        if (b.Tags is null)
            errors.Add("Tags are required (use an empty list for none).");
        if (!Uri.TryCreate(b.SourceUrl, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https"))
            errors.Add("Source URL must be an absolute http or https address.");
        if (b.Progression is null)
        {
            errors.Add("Progression is required (use an empty list for none).");
            return errors;
        }
        foreach (var step in b.Progression)
        {
            if (step.Level is < 1 or > 20)
                errors.Add($"Progression level {step.Level} must be between 1 and 20.");
            if (step.ClassLevel is < 1 or > 20)
                errors.Add($"Progression class level {step.ClassLevel} must be between 1 and 20.");
        }
        return errors;
    }

    public async Task<SaveResult> SaveAsync(ClaimsPrincipal user, PopularBuild build, CancellationToken ct = default)
    {
        if (!await IsAdminAsync(user))
            return new SaveResult(false, [AdminOnly]);

        var errors = Validate(build).ToList();
        if (errors.Count > 0)
            return new SaveResult(false, errors);

        var orderErrors = BuildPickValidator.AbilityOrderErrors(build);
        if (orderErrors.Count > 0)
            return new SaveResult(false, [.. orderErrors]);

        var pickErrors = await picks.ValidateAsync(build, ct);
        if (pickErrors.Count > 0)
            return new SaveResult(false, [.. pickErrors]);

        if (await repo.SlugExistsAsync(build.Slug, build.Id == 0 ? null : build.Id, ct))
            return new SaveResult(false, ["A build with this short name already exists."]);

        if (build.Id != 0)
        {
            var stored = await repo.GetAsync(build.Id, ct);
            if (stored is not null && stored.Edition != build.Edition)
            {
                var followers = await repo.CountFollowersAsync(build.Id, ct);
                if (followers > 0)
                    return new SaveResult(false,
                        [$"{followers} {(followers == 1 ? "hero follows" : "heroes follow")} this build; its edition can't change."]);
            }
        }

        var now = time.GetUtcNow();
        build.UpdatedAt = now;
        if (build.Id == 0)
        {
            build.CreatedAt = now;
            await repo.AddAsync(build, ct);
        }
        else
        {
            await repo.UpdateAsync(build, ct);
        }
        return new SaveResult(true, []);
    }

    public async Task<bool> DeleteAsync(ClaimsPrincipal user, int id, CancellationToken ct = default) =>
        await IsAdminAsync(user) && await repo.DeleteAsync(id, ct);

    public static IReadOnlyList<PopularBuild> Filter(
        IEnumerable<PopularBuild> builds, string? edition, string? @class, string? tag) =>
        [.. builds.Where(b =>
            (string.IsNullOrEmpty(edition) || b.Edition == edition)
            && (string.IsNullOrEmpty(@class) || b.Classes.Contains(@class, StringComparer.OrdinalIgnoreCase))
            && (string.IsNullOrEmpty(tag) || b.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase)))];

    private async Task<bool> IsAdminAsync(ClaimsPrincipal user) =>
        (await authz.AuthorizeAsync(user, AuthPolicies.Admin)).Succeeded;
}