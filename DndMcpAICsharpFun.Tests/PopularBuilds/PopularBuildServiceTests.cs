using System.Security.Claims;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

public sealed class PopularBuildServiceValidationTests
{
    private static PopularBuild Valid() => new()
    {
        Slug = "sorlock",
        Name = "Sorlock",
        Edition = "2024",
        Classes = ["Sorcerer", "Warlock"],
        Tags = ["bg3"],
        Summary = "s",
        HowItWorks = "h",
        SourceTitle = "t",
        SourceUrl = "https://example.com/x",
        Progression = [new(1, "Sorcerer", 1, "Spellcasting")],
    };

    [Fact]
    public void Validate_FullValidBuild_NoErrors() =>
        PopularBuildService.Validate(Valid()).Should().BeEmpty();

    [Fact]
    public void Validate_UppercaseSlug_Refused()
    {
        var b = Valid();
        b.Slug = "Sorlock";
        PopularBuildService.Validate(b).Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_BadEdition_Refused()
    {
        var b = Valid();
        b.Edition = "5e";
        PopularBuildService.Validate(b).Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_NullBuild_Refused() =>
        PopularBuildService.Validate(null).Should().NotBeEmpty();

    [Fact]
    public void Validate_NullClasses_Refused()
    {
        var b = Valid();
        b.Classes = null!;
        PopularBuildService.Validate(b).Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_NullTags_Refused()
    {
        var b = Valid();
        b.Tags = null!;
        PopularBuildService.Validate(b).Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_NullProgression_Refused()
    {
        var b = Valid();
        b.Progression = null!;
        PopularBuildService.Validate(b).Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_NoClasses_Refused()
    {
        var b = Valid();
        b.Classes = [];
        PopularBuildService.Validate(b).Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("rpgbot.net/x")]
    [InlineData("/relative")]
    public void Validate_BadUrl_Refused(string url)
    {
        var b = Valid();
        b.SourceUrl = url;
        PopularBuildService.Validate(b).Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(21)]
    public void Validate_ProgressionLevelOutOfRange_Refused(int level)
    {
        var b = Valid();
        b.Progression = [new(level, "Warlock", 1, "x")];
        PopularBuildService.Validate(b).Should().NotBeEmpty();
    }

    private static PopularBuild Made(string slug, string edition, string[] classes, string[] tags) => new()
    {
        Slug = slug,
        Name = slug,
        Edition = edition,
        Classes = [.. classes],
        Tags = [.. tags],
    };

    private static readonly PopularBuild[] All =
    [
        Made("sorlock", "2024", ["Sorcerer", "Warlock"], ["BG3", "caster"]),
        Made("hexadin", "2014", ["Paladin", "Warlock"], ["melee"]),
        Made("fighter", "2024", ["Fighter"], []),
    ];

    [Fact]
    public void Filter_Class_MatchesCaseInsensitive() =>
        PopularBuildService.Filter(All, null, "warlock", null).Select(b => b.Slug)
            .Should().BeEquivalentTo("sorlock", "hexadin");

    [Fact]
    public void Filter_Tag_MatchesCaseInsensitive() =>
        PopularBuildService.Filter(All, null, null, "bg3").Select(b => b.Slug).Should().Equal("sorlock");

    [Fact]
    public void Filter_Edition_ExcludesOther() =>
        PopularBuildService.Filter(All, "2024", null, null).Select(b => b.Slug)
            .Should().BeEquivalentTo("sorlock", "fighter");

    [Fact]
    public void Filter_Nulls_ReturnAll() =>
        PopularBuildService.Filter(All, null, null, null).Should().HaveCount(3);
}

[Collection("postgres")]
public sealed class PopularBuildServiceSaveTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly FakeTimeProvider _clock = new(DateTimeOffset.Parse("2026-03-04T05:06:07Z"));
    private PopularBuildRepository _repo = null!;
    private PopularBuildService _svc = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _repo = new PopularBuildRepository(new TestDb(pg));
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization(AuthExtensions.AddAdminPolicy);
        var sp = services.BuildServiceProvider();
        _svc = new PopularBuildService(
            _repo, sp.GetRequiredService<IAuthorizationService>(), _clock,
            new BuildPickValidator(new PickListData(feats: ["Alert"])));
    }

    private async Task<PopularBuild> StoredAsync()
    {
        var ct = TestContext.Current.CancellationToken;
        (await _svc.SaveAsync(User("dnd-admin"), Valid(), ct)).Saved.Should().BeTrue();
        return (await _repo.ListAsync(ct)).Single();
    }

    private async Task FollowAsync(int buildId, int heroes)
    {
        using var asUser = pg.Session.RunAsUser(1);
        var repo = new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        for (var i = 0; i < heroes; i++)
            await repo.CreatePracticeAsync(1, $"F{i}", DndVersion.Edition2024, new CharacterSheet(), buildId: buildId);
    }

    [Fact]
    public async Task Save_EditionChangeWithFollowers_Refused_NamingCount()
    {
        using var asAdmin = pg.Session.RunAsUser(1, isAdmin: true);
        var stored = await StoredAsync();
        await FollowAsync(stored.Id, 3);
        stored.Edition = "2014";

        var r = await _svc.SaveAsync(User("dnd-admin"), stored, TestContext.Current.CancellationToken);

        r.Saved.Should().BeFalse();
        r.Errors.Should().Equal("3 heroes follow this build; its edition can't change.");
        (await _repo.GetAsync(stored.Id, TestContext.Current.CancellationToken))!.Edition.Should().Be("2024");
    }

    [Fact]
    public async Task Save_EditionChangeWithOneFollower_UsesSingular()
    {
        using var asAdmin = pg.Session.RunAsUser(1, isAdmin: true);
        var stored = await StoredAsync();
        await FollowAsync(stored.Id, 1);
        stored.Edition = "2014";

        var r = await _svc.SaveAsync(User("dnd-admin"), stored, TestContext.Current.CancellationToken);

        r.Errors.Should().Equal("1 hero follows this build; its edition can't change.");
    }

    [Fact]
    public async Task Save_EditionChangeWithoutFollowers_Saved()
    {
        using var asAdmin = pg.Session.RunAsUser(1, isAdmin: true);
        var stored = await StoredAsync();
        stored.Edition = "2014";

        var r = await _svc.SaveAsync(User("dnd-admin"), stored, TestContext.Current.CancellationToken);

        r.Saved.Should().BeTrue();
        (await _repo.GetAsync(stored.Id, TestContext.Current.CancellationToken))!.Edition.Should().Be("2014");
    }

    [Fact]
    public async Task Save_UnrelatedEditWithFollowers_Saved()
    {
        using var asAdmin = pg.Session.RunAsUser(1, isAdmin: true);
        var stored = await StoredAsync();
        await FollowAsync(stored.Id, 3);
        stored.Name = "Renamed";

        var r = await _svc.SaveAsync(User("dnd-admin"), stored, TestContext.Current.CancellationToken);

        r.Saved.Should().BeTrue();
    }

    [Fact]
    public async Task Save_UnknownFeatInPicks_Refused_NothingStored()
    {
        var b = Valid();
        b.Progression = [new(4, "Sorcerer", 4, "x", null, ["feat:Nope"])];

        var r = await _svc.SaveAsync(User("dnd-admin"), b, TestContext.Current.CancellationToken);

        r.Saved.Should().BeFalse();
        r.Errors.Should().Equal("Unknown feat \"Nope\" at level 4.");
        (await _repo.ListAsync(TestContext.Current.CancellationToken)).Should().BeEmpty();
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static ClaimsPrincipal User(params string[] roles) => new(new ClaimsIdentity(
        roles.Select(r => new Claim(ClaimTypes.Role, r)).Append(new Claim(ClaimTypes.Name, "u")),
        "test", ClaimTypes.Name, ClaimTypes.Role));

    private static PopularBuild Valid(string slug = "sorlock") => new()
    {
        Slug = slug,
        Name = "Sorlock",
        Edition = "2024",
        Classes = ["Sorcerer", "Warlock"],
        Summary = "s",
        HowItWorks = "h",
        SourceTitle = "t",
        SourceUrl = "https://example.com/x",
    };

    [Fact]
    public async Task SaveAsync_NonAdmin_Refused_NothingStored()
    {
        var r = await _svc.SaveAsync(User("player"), Valid(), TestContext.Current.CancellationToken);

        r.Saved.Should().BeFalse();
        r.Errors.Should().Equal("Only admins can change builds.");
        (await _repo.ListAsync(TestContext.Current.CancellationToken)).Should().BeEmpty();
    }

    [Fact]
    public async Task SaveAsync_Admin_StampsDates()
    {
        var r = await _svc.SaveAsync(User("dnd-admin"), Valid(), TestContext.Current.CancellationToken);

        r.Saved.Should().BeTrue();
        var stored = (await _repo.ListAsync(TestContext.Current.CancellationToken)).Single();
        stored.CreatedAt.Should().Be(_clock.GetUtcNow());
        stored.UpdatedAt.Should().Be(_clock.GetUtcNow());

        _clock.Advance(TimeSpan.FromHours(1));
        stored.Name = "Changed";
        (await _svc.SaveAsync(User("dnd-admin"), stored, TestContext.Current.CancellationToken)).Saved.Should().BeTrue();
        var updated = (await _repo.ListAsync(TestContext.Current.CancellationToken)).Single();
        updated.Name.Should().Be("Changed");
        updated.CreatedAt.Should().Be(DateTimeOffset.Parse("2026-03-04T05:06:07Z"));
        updated.UpdatedAt.Should().Be(_clock.GetUtcNow());
    }

    [Fact]
    public async Task SaveAsync_DuplicateSlug_ReturnsError_NotException()
    {
        await _svc.SaveAsync(User("dnd-admin"), Valid(), TestContext.Current.CancellationToken);

        var r = await _svc.SaveAsync(User("dnd-admin"), Valid(), TestContext.Current.CancellationToken);

        r.Saved.Should().BeFalse();
        r.Errors.Should().Contain("A build with this short name already exists.");
    }

    [Fact]
    public async Task SaveAsync_Invalid_ReturnsValidationErrors()
    {
        var b = Valid();
        b.Edition = "5e";

        var r = await _svc.SaveAsync(User("dnd-admin"), b, TestContext.Current.CancellationToken);

        r.Saved.Should().BeFalse();
        r.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public async Task DeleteAsync_NonAdmin_Refused_Admin_Deletes()
    {
        await _svc.SaveAsync(User("dnd-admin"), Valid(), TestContext.Current.CancellationToken);
        var id = (await _repo.ListAsync(TestContext.Current.CancellationToken)).Single().Id;

        (await _svc.DeleteAsync(User("player"), id, TestContext.Current.CancellationToken)).Should().BeFalse();
        (await _repo.ListAsync(TestContext.Current.CancellationToken)).Should().HaveCount(1);
        (await _svc.DeleteAsync(User("dnd-admin"), id, TestContext.Current.CancellationToken)).Should().BeTrue();
    }
}