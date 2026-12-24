using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers;

namespace DndMcpAICsharpFun.Tests.Entities.Admin;

/// <summary>
/// Whole-branch review regression (I-1): the backfill providers used to build <c>Fields</c> in
/// the curated domain <c>*Fields</c> shape, but the actual <c>ISimpleEntityRenderer</c>s (and
/// real extraction output) read the RAW 5etools shape off <c>envelope.Fields</c> — so a
/// backfilled entity rendered NAME-ONLY at ingest (e.g. "Alert.") and embedded no rules text.
/// This drives each provider's <c>BuildEntity</c> output through the SAME
/// <see cref="EntityCanonicalTextDispatcher"/> the real ingestion pipeline uses and asserts the
/// rendered <c>canonicalText</c> carries the source element's prose.
/// </summary>
public sealed class BackfillRenderCompatTests
{
    private readonly EntityCanonicalTextDispatcher _dispatcher = new();

    [Fact]
    public void Every_backfilled_entity_is_accepted_and_renders_its_rules_text_not_only_its_name()
    {
        using var _ = new AssertionScope();
        foreach (var (provider, book, name, json, id, expected) in new (IFivetoolsBackfillProvider, string, string, string, string?, string[])[]
        {
            (new FeatBackfillProvider(), "PHB", "Alert", """
                { "name": "Alert", "source": "PHB", "page": 165,
                  "prerequisite": [ { "level": 4 } ],
                  "entries": [ "Always on the lookout for danger, you gain the following benefits." ] }
                """, "phb14.feat.alert", ["Always on the lookout for danger", "4"]),
            (new WeaponBackfillProvider(), "PHB", "Dagger", """
                { "name": "Dagger", "source": "PHB", "page": 149,
                  "weaponCategory": "simple", "dmg1": "1d4", "dmgType": "P",
                  "entries": [ "A simple blade, easily concealed and thrown." ] }
                """, "phb14.weapon.dagger", ["1d4", "simple blade, easily concealed"]),
            (new ConditionBackfillProvider(), "PHB", "Blinded", """
                { "name": "Blinded", "source": "PHB", "page": 290,
                  "entries": [
                    { "type": "list", "items": [
                        "A blinded creature can't see and automatically fails any ability check that requires sight.",
                        "Attack rolls against the creature have advantage, and the creature's attack rolls have disadvantage."
                      ]
                    }
                  ] }
                """, "phb14.condition.blinded", ["automatically fails any ability check"]),
            (new BackgroundBackfillProvider(), "PHB", "Acolyte", """
                { "name": "Acolyte", "source": "PHB", "page": 127,
                  "skillProficiencies": [ { "insight": true, "religion": true } ],
                  "entries": [ "You have spent your life in the service of a temple." ] }
                """, "phb14.background.acolyte", ["insight", "service of a temple"]),
            (new TrapBackfillProvider(), "DMG", "Pit Trap", """
                { "name": "Pit Trap", "source": "DMG", "page": 122,
                  "trapHazType": "SMPL",
                  "entries": [ "A simple pit dug in the ground, camouflaged with dirt and debris." ] }
                """, "dmg14.trap.pit-trap", ["SMPL", "camouflaged with dirt and debris"]),
            (new DiseasePoisonBackfillProvider(), "DMG", "Cackle Fever", """
                { "name": "Cackle Fever", "source": "DMG", "page": 257,
                  "entries": [ "Any humanoid that drinks water tainted by this disease must succeed on a saving throw or become infected." ] }
                """, "dmg14.diseasepoison.cackle-fever", ["tainted by this disease"]),
            (new VehicleBackfillProvider(), "PHB", "Keelboat", """
                { "name": "Keelboat", "source": "PHB", "page": 119,
                  "vehicleType": "SHIP",
                  "entries": [ "A keelboat has a solid keel that allows it to sail on the roughest waters." ] }
                """, "phb14.vehiclemount.keelboat", ["SHIP", "solid keel"]),
            (new ItemBackfillProvider(), "PHB", "Crowbar", """
                { "name": "Crowbar", "source": "PHB", "page": 153,
                  "type": "AT", "value": 200,
                  "entries": [ "Using a crowbar grants advantage to Strength checks where the crowbar's leverage can be applied." ] }
                """, "phb14.item.crowbar", ["AT", "advantage to Strength checks"]),
            (new ArmorBackfillProvider(), "PHB", "Chain Mail", """
                { "name": "Chain Mail", "source": "PHB", "page": 145,
                  "type": "HA", "ac": 16,
                  "entries": [ "Made of interlocking metal rings, chain mail includes a layer of quilted fabric." ] }
                """, "phb14.armor.chain-mail", ["16", "interlocking metal rings"]),
            (new GodBackfillProvider(), "DMG", "Asmodeus", """
                { "name": "Asmodeus", "source": "DMG", "alignment": ["L", "E"],
                  "domains": ["Trickery", "Order"], "symbol": "Three triangles",
                  "pantheon": "Dawn War",
                  "entries": [ "Asmodeus rules the Nine Hells with cold calculation." ] }
                """, null, ["Trickery", "rules the Nine Hells"]),
            (new MagicItemBackfillProvider(), "DMG", "+1 Rod of the Pact Keeper", """
                { "name": "+1 Rod of the Pact Keeper", "source": "DMG", "rarity": "uncommon",
                  "type": "RD|DMG", "reqAttune": "by a warlock",
                  "entries": [ "While holding this rod, you gain a +1 bonus to spell attack rolls." ] }
                """, null, ["uncommon", "attunement", "+1 bonus to spell attack rolls"]),
        })
        {
            using var doc = JsonDocument.Parse(json);
            var entity = provider.BuildEntity(book, "Edition2014", name, doc.RootElement);
            var text = _dispatcher.Render(entity);

            text.Should().NotBe(name, "{0}", name);
            text.Should().NotBe(name + ".", "{0}", name);
            foreach (var part in expected)
                text.Should().Contain(part, "{0}", name);
            entity.DataSource.Should().Be("5etools-backfill", "{0}", name);
            entity.Disposition.Should().Be(EntityDisposition.Accepted, "{0}", name);
            if (id is not null) entity.Id.Should().Be(id, "{0}", name);
        }
    }
}
