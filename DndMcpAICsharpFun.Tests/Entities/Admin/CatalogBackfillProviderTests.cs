using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers;

namespace DndMcpAICsharpFun.Tests.Entities.Admin;

/// <summary>
/// The catalog providers' rosters take their own kind of record only. What each built entity carries is
/// checked through the renderers in <see cref="BackfillRenderCompatTests"/>.
/// </summary>
public sealed class CatalogBackfillProviderTests
{
    [Fact]
    public void A_roster_takes_only_its_own_kind_of_record_from_a_shared_file()
    {
        var root = Path.Combine(Path.GetTempPath(), "catalog-backfill-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "conditionsdiseases.json"), """
                { "condition": [
                    { "name": "Blinded", "source": "PHB" },
                    { "name": "Charmed", "source": "PHB" }
                  ],
                  "disease": [
                    { "name": "Cackle Fever", "source": "DMG" },
                    { "name": "Sewer Plague", "source": "DMG" }
                  ]
                }
                """);
            File.WriteAllText(Path.Combine(root, "trapshazards.json"), """
                { "trap": [
                    { "name": "Pit Trap", "source": "DMG" },
                    { "name": "Poison Dart Trap", "source": "DMG" }
                  ],
                  "hazard": [
                    { "name": "Falling Rubble", "source": "DMG" }
                  ]
                }
                """);
            File.WriteAllText(Path.Combine(root, "vehicles.json"), """
                { "vehicle": [
                    { "name": "Keelboat", "source": "PHB" },
                    { "name": "Longship", "source": "PHB" }
                  ],
                  "vehicleUpgrade": [
                    { "name": "Ballista", "source": "GoS" }
                  ]
                }
                """);

            using var _ = new AssertionScope();
            foreach (var (provider, expected) in new (IFivetoolsBackfillProvider, string[])[]
            {
                (new ConditionBackfillProvider(), ["Blinded", "Charmed"]),
                (new DiseasePoisonBackfillProvider(), ["Cackle Fever", "Sewer Plague"]),
                (new TrapBackfillProvider(), ["Pit Trap", "Poison Dart Trap"]),
                (new VehicleBackfillProvider(), ["Keelboat", "Longship"]),
            })
                provider.EnumerateRoster(root).Select(e => e.GetProperty("name").GetString()).Should()
                    .Equal(expected, "{0}", provider.Type);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
