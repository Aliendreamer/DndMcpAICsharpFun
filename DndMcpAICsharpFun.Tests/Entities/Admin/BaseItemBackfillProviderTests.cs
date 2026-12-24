using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers;

namespace DndMcpAICsharpFun.Tests.Entities.Admin;

/// <summary>
/// Covers ItemBackfillProvider, WeaponBackfillProvider, and ArmorBackfillProvider — the
/// base-item PARTITION set (design D2). Each mundane items-base.json/items.json element must be
/// claimed by exactly one of the three, and magic items (rarity present, handled by
/// MagicItemBackfillProvider) must be claimed by none of them. See
/// <see cref="BackfillRenderCompatTests"/> for what the built entities carry. A magic weapon (rarity AND
/// weaponCategory) must be claimed by none of the three.
/// </summary>
public sealed class BaseItemBackfillProviderTests
{
    [Fact]
    public void BaseItemProviders_Partition_ClaimsEachMundaneItemExactlyOnceAndExcludesMagicItems()
    {
        var root = Path.Combine(Path.GetTempPath(), "baseitem-backfill-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "items-base.json"), """
                { "baseitem": [
                    { "name": "Dagger", "source": "PHB", "type": "M", "rarity": "none",
                      "weaponCategory": "simple", "weight": 1, "value": 200,
                      "property": [ "F", "L", "T" ], "range": "20/60", "dmg1": "1d4", "dmgType": "P" },
                    { "name": "Leather Armor", "source": "PHB", "type": "LA", "rarity": "none",
                      "weight": 10, "value": 1000, "ac": 11 },
                    { "name": "Crowbar", "source": "PHB", "type": "AT", "rarity": "none",
                      "weight": 5, "value": 200,
                      "entries": [ "Using a crowbar grants advantage to Strength checks." ] }
                  ]
                }
                """);

            File.WriteAllText(Path.Combine(root, "items.json"), """
                { "item": [
                    { "name": "Bag of Holding", "source": "DMG", "type": "AT", "rarity": "uncommon",
                      "reqAttune": false,
                      "entries": [ "This bag has an interior space considerably larger than its outside dimensions." ] },
                    { "name": "+1 Longsword", "source": "DMG", "type": "M", "rarity": "rare",
                      "weaponCategory": "martial", "reqAttune": false, "weight": 3, "value": 1500,
                      "property": [ "V" ], "dmg1": "1d8", "dmg2": "1d10", "dmgType": "S", "bonusWeapon": "+1" }
                  ]
                }
                """);

            var weaponNames = new WeaponBackfillProvider().EnumerateRoster(root)
                .Select(e => e.GetProperty("name").GetString()).ToList();
            var armorNames = new ArmorBackfillProvider().EnumerateRoster(root)
                .Select(e => e.GetProperty("name").GetString()).ToList();
            var itemNames = new ItemBackfillProvider().EnumerateRoster(root)
                .Select(e => e.GetProperty("name").GetString()).ToList();

            Assert.Equal(new[] { "Dagger" }, weaponNames);
            Assert.Equal(new[] { "Leather Armor" }, armorNames);
            Assert.Equal(new[] { "Crowbar" }, itemNames);

            Assert.DoesNotContain("Bag of Holding", weaponNames);
            Assert.DoesNotContain("Bag of Holding", armorNames);
            Assert.DoesNotContain("Bag of Holding", itemNames);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}