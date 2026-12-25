using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class MagicItemGiftsTests
{
    [Fact]
    public void The_list_has_named_items_and_ordinary_arms_with_each_bonus_of_the_books()
    {
        MagicItemGifts.Of(
        [
            new CatalogItem("Cloak of Protection", "Wondrous Item", "Uncommon", "DMG", Magic: true),
            new CatalogItem("Weapon, +1, +2, or +3", "Weapon", "Varies", "DMG", Magic: true, Bonuses: [1, 2]),
            new CatalogItem("Club", "Melee Weapon", "Mundane", "PHB"),
            new CatalogItem("Plate", "Heavy Armor", "Mundane", "PHB"), // no "Armor, +1 ..." in these books
            new CatalogItem("Torch", "Adventuring Gear", "Mundane", "PHB"),
        ]).Select(i => (i.Name, i.Rarity)).Should().Equal(("Cloak of Protection", "Uncommon"), ("Club +1", "+1"), ("Club +2", "+2"));
    }

    [Fact]
    public void The_guide_names_every_kind_of_campaign_or_the_one_row_of_the_book()
    {
        static MagicItemGuideRow Row(MagicCampaign? kind, int common, int uncommon, int rare = 0) =>
            new() { Edition = "e", SourceBook = "b", Campaign = kind, Common = common, Uncommon = uncommon, Rare = rare };

        using var _ = new AssertionScope();
        MagicItemGifts.GuideText(true, 10, [Row(null, 1, 1)]).Should().Contain("level 10: 1 common, 1 uncommon");
        MagicItemGifts.GuideText(true, 10, [Row(MagicCampaign.High, 0, 1)]).Should()
            .Contain("low magic campaign none; standard campaign none; high magic campaign 1 uncommon");
        MagicItemGifts.GuideText(true, 1, []).Should().Contain("no magic items at level 1");
        MagicItemGifts.GuideText(false, 10, []).Should().NotContain("level 10");
    }
}