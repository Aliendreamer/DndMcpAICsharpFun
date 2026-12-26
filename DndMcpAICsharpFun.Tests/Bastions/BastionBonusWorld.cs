using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Bastions;

/// <summary>Made-up facilities and the bonuses they give, for the turn's bonus tests.</summary>
internal static class BastionBonusWorld
{
    private static FacilityData Facility(string name, params OrderOption[] options) =>
        new(name, FacilityType.Special, 5, [], [FacilitySpace.Roomy], 1, [BastionOrder.Empower], options, "", "XDMG", 1);

    private static OrderOption Order(string name, int? days = null) =>
        new(BastionOrder.Empower, name, null, 0, days, "");

    public static readonly IReadOnlyList<FacilityData> Facilities =
    [
        Facility("Gym", Order("Training")),
        Facility("Chamber"),
        Facility("Stage", Order("Show", 14)),
        Facility("Tower", Order("Gaze")),
        Facility("Shed", Order("Tidy")),
        Facility("Hall"),
        Facility("Vault"),
    ];

    /// <summary>The facilities above; five slots from level 5.</summary>
    public sealed class Data : IBastionDataSource
    {
        public Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct) => Task.FromResult(Facilities);

        public Task<BastionRules> GetRulesAsync(CancellationToken ct) => Task.FromResult(new BastionRules(
            [new SlotRow(5, 5)], new Dictionary<FacilitySpace, GpDays>(), [], new Dictionary<string, GpDays>(), []));
    }

    private static BastionBonus Bonus(
        string facility, string key, string name, BonusWhen when, string? option, BonusEffect effect, int? days = 7,
        int? uses = null, bool odd = false) =>
        new(facility, key, name, when, option, days, uses, effect, odd, false, name);

    private static readonly BonusEffect Words = new(BonusEffectKind.Text);

    public static readonly BastionBonusBook Book = new(
    [
        Bonus("Gym", "gym-skills", "Skills", BonusWhen.Order, "Training",
            new BonusEffect(BonusEffectKind.Skill, Count: 1, From: ["Athletics", "Stealth"])),
        Bonus("Gym", "gym-words", "Words", BonusWhen.Order, "Training", Words),
        Bonus("Chamber", "chamber-calm", "Calm", BonusWhen.Stay, null,
            new BonusEffect(BonusEffectKind.Saves, Count: 2, From: ["Strength", "Dexterity", "Wisdom"])),
        Bonus("Stage", "stage-die", "Die", BonusWhen.Order, "Show",
            new BonusEffect(BonusEffectKind.Text, EveryHero: true), days: null, uses: 1),
        Bonus("Tower", "tower-sight", "Sight", BonusWhen.Order, "Gaze", Words, days: null, uses: 3, odd: true),
    ]);

    public sealed class Source : IBastionBonusSource
    {
        public Task<BastionBonusBook> GetAsync(CancellationToken ct) => Task.FromResult(Book);
    }
}