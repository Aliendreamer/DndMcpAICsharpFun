using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Lore;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Lore;

public sealed class SettingCatalogTests
{
    [Fact]
    public void A_setting_resolves_in_any_case_to_its_book_plus_core_and_anything_else_to_nothing()
    {
        var books = SettingCatalog.Resolve("Eberron");

        books.Should().Contain("ERLW");
        books.Should().Contain(new[] { "PHB", "DMG", "MM" }); // core always included

        SettingCatalog.Resolve(null).Should().BeEmpty();
        SettingCatalog.Resolve("").Should().BeEmpty();
        SettingCatalog.Resolve("Generic").Should().BeEmpty();
        SettingCatalog.Resolve("NotARealSetting").Should().BeEmpty();

        SettingCatalog.Resolve("eberron").Should().Contain("ERLW");
    }
}