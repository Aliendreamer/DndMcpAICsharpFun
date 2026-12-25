using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.StartingGear;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.StartingGear;

/// <summary>The packages and the guide on their way from a book file to a hero.</summary>
[Collection("postgres")]
public sealed class StartingGearBookTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static EntityEnvelope Entity(string source, string id, EntityType type, string name) => new(
        id, type, name, source, "Edition2014", 1, new FirstAppearance(source, "Edition2014", 1), [], [], "t",
        JsonDocument.Parse("{}").RootElement.Clone());

    private static CanonicalStartingEquipment Gives(string id, string item) => new(
        id, [new PackageChoice([new PackageOption(null, [new PackageItem(item, 2)],
            [new PackagePick("Martial weapon", 1, ["Longsword"])], 1500, "note")])], new StartingGold(5, 4, 10));

    private static CanonicalJsonFile Book(string source, string item) => new(
        "2", new CanonicalBookMetadata(source, "Edition2014", "h", source),
        [
            Entity(source, "b.class.fighter", EntityType.Class, "Fighter"),
            Entity(source, "b.background.hermit", EntityType.Background, "Hermit"),
        ])
    {
        StartingEquipment = [Gives("b.class.fighter", item), Gives("b.background.hermit", item)],
        MagicItemGuide = [new("b.class.fighter", 5, 10, MagicCampaign.High, 0, 1, 0, 0), new("b.class.fighter", 11, 16, MagicCampaign.High, 0, 3, 1, 0)],
    };

    private async Task<StartingGearBook> StoredAsync()
    {
        await using var db = pg.NewContext();
        return new StartingGearBook(await db.StartingEquipment.ToListAsync(Ct), await db.MagicItemGuide.ToListAsync(Ct));
    }

    private static string Item(CanonicalStartingEquipment? package) => package!.Choices[0].Options[0].Items![0].Name;

    [Fact]
    public async Task A_package_comes_from_the_picked_book_else_from_the_core_one()
    {
        var projector = new StructuredFactProjector(new TestDb(pg));
        await projector.ProjectAsync(Book("AAA", "Old"), Ct);
        await projector.ProjectAsync(Book("AAA", "Other"), Ct); // a rebuild replaces, and adds no second row
        await projector.ProjectAsync(Book("PHB", "Core"), Ct);
        var book = await StoredAsync();

        using var _ = new AssertionScope();
        var picked = book.Of(DndVersion.Edition2014, "fighter", "Hermit", "AAA");
        picked.Class.Should().BeEquivalentTo(Gives("b.class.fighter", "Core"), "every part of a package is kept");
        Item(picked.Background).Should().Be("Other");
        Item(book.Of(DndVersion.Edition2014, "Fighter", "Hermit", null).Background).Should().Be("Core");
        book.Of(DndVersion.Edition2024, "Fighter", "Hermit", null).Any.Should().BeFalse("those books are 2014");
        book.Of(DndVersion.Edition2014, "Fighter", "Nobody", null).Background.Should().BeNull();
        book.GuideFor(DndVersion.Edition2014, 10).Select(g => g.Uncommon).Should().OnlyContain(n => n == 1).And.NotBeEmpty();
        book.GuideFor(DndVersion.Edition2014, 4).Should().BeEmpty();
    }

    [Fact]
    public async Task A_broken_entry_of_a_book_file_is_refused()
    {
        var path = Path.Combine(Path.GetTempPath(), $"gear-{Guid.NewGuid():N}.json");
        var good = Book("PHB", "Rope");
        static CanonicalStartingEquipment With(params PackageOption[] options) => new("b.class.fighter", [new PackageChoice(options)]);
        var item = new PackageItem("Rope", 1);
        (string Why, CanonicalJsonFile File)[] broken =
        [
            ("unknown entity", good with { StartingEquipment = [Gives("b.class.monk", "Rope")] }),
            ("twice", good with { StartingEquipment = [Gives("b.class.fighter", "Rope"), Gives("b.class.fighter", "Rope")] }),
            ("two options of one key", good with { StartingEquipment = [With(new PackageOption("A", [item]), new PackageOption("A", [item]))] }),
            ("nothing to pick from", good with { StartingEquipment = [With(new PackageOption(null, null, [new PackagePick("Weapon", 1, [])]))] }),
            ("no pieces", good with { StartingEquipment = [With(new PackageOption(null, [new PackageItem("Rope", 0)]))] }),
            ("level 21", good with { MagicItemGuide = [new("b.class.fighter", 17, 21, null, 1, 0, 0, 0)] }),
        ];
        try
        {
            using var _ = new AssertionScope();
            foreach (var (why, file) in broken.Prepend(("good", good)))
            {
                await new CanonicalJsonWriter().WriteAsync(path, file, Ct);
                CanonicalJsonLoader.Invalidate(path);
                var load = () => new CanonicalJsonLoader().LoadAsync(path, Ct);
                if (why == "good") (await load()).StartingEquipment.Should().BeEquivalentTo(good.StartingEquipment);
                else await load.Should().ThrowAsync<CanonicalJsonSchemaException>(why);
            }
        }
        finally
        {
            File.Delete(path);
        }
    }
}