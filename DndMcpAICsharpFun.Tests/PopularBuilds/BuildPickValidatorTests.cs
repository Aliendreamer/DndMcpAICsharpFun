using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

/// <summary>Small option lists for pick validation; empty lists when constructed without them.</summary>
internal sealed class PickListData(
    Dictionary<string, string[]>? subclasses = null, string[]? feats = null) : IClassDataSource
{
    public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
        Task.FromResult<ClassData?>(null);

    public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
        Task.FromResult<SubclassFields?>(null);

    public Task<IReadOnlyList<CitedOption>> OptionsAsync(
        ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
    {
        string[] names = kind switch
        {
            ChoiceListKind.Subclass => subclasses is not null && subclasses.TryGetValue(className, out var s) ? s : [],
            ChoiceListKind.Feat => feats ?? [],
            _ => [],
        };
        return Task.FromResult<IReadOnlyList<CitedOption>>([.. names.Select(n => new CitedOption(n, n, "PHB"))]);
    }
}

public sealed class BuildPickValidatorTests
{
    private static BuildPickValidator Validator(
        Dictionary<string, string[]>? subclasses = null, string[]? feats = null) =>
        new(new PickListData(
            subclasses ?? new() { ["Fighter"] = ["Champion", "Battle Master"], ["Wizard"] = ["Evoker"] },
            feats ?? ["Alert", "War Caster"]));

    private static PopularBuild Build(params ProgressionStep[] steps) => new()
    {
        Slug = "b",
        Name = "b",
        Edition = "2014",
        Classes = ["Fighter"],
        Progression = [.. steps],
    };

    [Fact]
    public void AbilityOrder_LowerCaseWithSpaces_AcceptedAndUpperCased()
    {
        BuildPickValidator.TryParseAbilityOrder("cha, con", out var order, out var error).Should().BeTrue();

        error.Should().BeNull();
        order.Should().Equal("CHA", "CON");
    }

    [Fact]
    public void AbilityOrder_EmptyText_IsNoOrder()
    {
        BuildPickValidator.TryParseAbilityOrder("  ", out var order, out var error).Should().BeTrue();

        order.Should().BeNull();
        error.Should().BeNull();
    }

    [Fact]
    public void AbilityOrder_UnknownAbility_RefusedNamingIt()
    {
        BuildPickValidator.TryParseAbilityOrder("CHR", out _, out var error).Should().BeFalse();

        error.Should().Contain("\"CHR\"");
    }

    [Fact]
    public void AbilityOrder_Duplicate_Refused()
    {
        BuildPickValidator.TryParseAbilityOrder("CHA, CHA", out _, out var error).Should().BeFalse();

        error.Should().Contain("CHA");
    }

    [Fact]
    public void AbilityOrder_MoreThanSix_Refused()
    {
        BuildPickValidator.TryParseAbilityOrder("STR DEX CON INT WIS CHA STR", out _, out _).Should().BeFalse();
    }

    [Fact]
    public void AbilityOrderErrors_StoredLowerCase_IsUpperCasedInPlace_AndBadValueRefused()
    {
        var build = Build();
        build.AbilityOrder = ["cha", "con"];
        BuildPickValidator.AbilityOrderErrors(build).Should().BeEmpty();
        build.AbilityOrder.Should().Equal("CHA", "CON");

        build.AbilityOrder = ["CHA", "CHR"];
        BuildPickValidator.AbilityOrderErrors(build).Should().ContainSingle().Which.Should().Contain("\"CHR\"");
    }

    [Fact]
    public async Task Validate_UnknownFeat_NamesTheValue()
    {
        var errors = await Validator().ValidateAsync(
            Build(new ProgressionStep(6, "Fighter", 6, "x", null, ["feat:Warcaster Supreme"])), TestContext.Current.CancellationToken);

        errors.Should().ContainSingle().Which.Should().Be("Unknown feat \"Warcaster Supreme\" at level 6.");
    }

    [Fact]
    public async Task Validate_KnownFeat_CaseInsensitive_Accepted()
    {
        var errors = await Validator().ValidateAsync(
            Build(new ProgressionStep(4, "Fighter", 4, "x", null, ["feat:war caster|CHA+1"])), TestContext.Current.CancellationToken);

        errors.Should().BeEmpty();
    }

    [Fact]
    public async Task Validate_UnknownSubclass_NamesTheValue()
    {
        var errors = await Validator().ValidateAsync(
            Build(new ProgressionStep(3, "Fighter", 3, "x", ["Eldritch Knight Supreme"])), TestContext.Current.CancellationToken);

        errors.Should().ContainSingle().Which.Should().Be("Unknown subclass \"Eldritch Knight Supreme\" at level 3.");
    }

    [Fact]
    public async Task Validate_SubclassOfWrongClass_Refused()
    {
        var errors = await Validator().ValidateAsync(
            Build(new ProgressionStep(3, "Fighter", 3, "x", ["Evoker"])), TestContext.Current.CancellationToken);

        errors.Should().ContainSingle().Which.Should().Contain("\"Evoker\"");
    }

    [Fact]
    public async Task Validate_KnownSubclass_Accepted()
    {
        var errors = await Validator().ValidateAsync(
            Build(new ProgressionStep(3, "Fighter", 3, "x", ["Champion", "battle master"])), TestContext.Current.CancellationToken);

        errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData("CHA+2")]
    [InlineData("STR+1,CON+1")]
    [InlineData("CHA+1|CON+1")]
    public async Task Validate_AbilityEntries_Accepted(string entry)
    {
        var errors = await Validator().ValidateAsync(
            Build(new ProgressionStep(4, "Fighter", 4, "x", null, [entry])), TestContext.Current.CancellationToken);

        errors.Should().BeEmpty();
    }

    [Fact]
    public async Task Validate_BadAbilityEntries_Refused()
    {
        string[] rows = ["CHA+3", "XYZ+2", "CHA+1,CON+1,DEX+1", "CHA+0", "CHA+1"];

        using var _ = new AssertionScope();
        foreach (var entry in rows)
        {
            var errors = await Validator().ValidateAsync(
                Build(new ProgressionStep(4, "Fighter", 4, "x", null, [entry])), TestContext.Current.CancellationToken);

            errors.Should().ContainSingle($"{entry} is refused").Which.Should().Contain($"\"{entry}\"");
        }
    }

    [Fact]
    public async Task Validate_FeatList_EmptyFromStore_RefusedNotAccepted()
    {
        var validator = Validator(feats: []);

        var errors = await validator.ValidateAsync(
            Build(new ProgressionStep(4, "Fighter", 4, "x", null, ["feat:Alert"])), TestContext.Current.CancellationToken);

        errors.Should().Equal("Option lists for 2014 are not loaded; try again in a moment");
    }

    [Fact]
    public async Task Validate_SubclassList_EmptyFromStore_RefusedNotAccepted()
    {
        var validator = Validator(subclasses: []);

        var errors = await validator.ValidateAsync(
            Build(new ProgressionStep(3, "Fighter", 3, "x", ["Champion"])), TestContext.Current.CancellationToken);

        errors.Should().Equal("Option lists for 2014 are not loaded; try again in a moment");
    }

    [Fact]
    public async Task Validate_NoPicks_NoErrors_EvenWhenListsEmpty()
    {
        var validator = Validator(subclasses: [], feats: []);

        var errors = await validator.ValidateAsync(
            Build(new ProgressionStep(1, "Fighter", 1, "x"), new ProgressionStep(2, "Fighter", 2, "y", [], [])), TestContext.Current.CancellationToken);

        errors.Should().BeEmpty();
    }
}
