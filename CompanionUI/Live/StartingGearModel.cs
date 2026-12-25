using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.StartingGear;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The "Equipment" part of the New hero page: what the books give the class and background picked, what was chosen
/// of it, the gold and the basket. The rules are <see cref="StartingEquipmentRules"/>.</summary>
public sealed class StartingGearModel(
    IStartingGearSource books, IEquipmentCatalog catalog, IRandomSource random, ILogger log)
{
    public const string PackageText = "The books' package";
    public const string GoldText = "Roll gold and buy";
    public const string LaterText = "Decide later";
    public const string NothingText = "The books on file have no starting equipment for this class and background.";
    public const string LaterHint = "The hero starts with nothing. Add equipment on the hero's page.";
    public const string ShopFailedText = "The shop can't be read right now. You can buy things later.";
    public const string BackgroundText = "Pick a background to see what it adds.";

    private readonly Dictionary<OptionSlot, string> _options = [];
    private readonly Dictionary<PickSlot, string[]> _picks = [];
    private readonly List<PackageItem> _basket = [];
    // One roll for a class while the page is open: picking the class again shows the same number.
    private readonly Dictionary<string, int> _rolled = new(StringComparer.OrdinalIgnoreCase);
    private (DndVersion Edition, string Class, string Background, string? Source)? _shown;
    private GearMode? _wanted;
    private Dictionary<string, decimal> _prices = new(StringComparer.OrdinalIgnoreCase);

    public StartingPackages Books { get; private set; } = StartingPackages.None;
    public IReadOnlyList<CatalogItem> Shop { get; private set; } = [];
    public bool ShopFailed { get; private set; }

    public bool CanRollGold => Books.Class?.Gold is not null;

    /// <summary>The packages unless something else was wanted and is possible; nothing yet when the books have none.</summary>
    public GearMode Mode => _wanted switch
    {
        GearMode.Later => GearMode.Later,
        GearMode.Gold when CanRollGold => GearMode.Gold,
        _ => Books.Any ? GearMode.Package : GearMode.Later,
    };

    public int? RolledGold => _shown is { } s && _rolled.TryGetValue(s.Class, out var gold) ? gold : null;

    public IReadOnlyList<PackageItem> Basket => _basket;

    public GearChoice Choice => Mode == GearMode.Later
        ? GearChoice.Later
        : new GearChoice(Mode, _options, _picks.ToDictionary(p => p.Key, p => (IReadOnlyList<string>)[.. p.Value.Where(v => v.Length > 0)]),
            Mode == GearMode.Gold ? RolledGold : null, _basket);

    public StartingGearResult Result => StartingEquipmentRules.Work(Books, Choice, PriceOf);

    public string Search { get; set; } = "";
    public string Category { get; set; } = "";

    public IReadOnlyList<string> Categories => [.. Shop.Select(i => i.Category).Distinct(StringComparer.OrdinalIgnoreCase).Order()];

    public IReadOnlyList<CatalogItem> Offers =>
    [
        .. Shop.Where(i => i.Name.Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase)
            && (Category.Length == 0 || i.Category == Category)),
    ];

    /// <summary>Takes the class and background the page shows now. What was chosen of another one is dropped.</summary>
    public async Task ShowAsync(DndVersion edition, string className, string background, string? backgroundSource, CancellationToken ct = default)
    {
        var now = (edition, className, background, backgroundSource);
        if (_shown == now) return;
        var before = _shown;
        _shown = now;
        if (before?.Edition != edition)
        {
            _basket.Clear();
            _rolled.Clear();
            Shop = [];
            _prices = new(StringComparer.OrdinalIgnoreCase);
            Category = "";
        }
        if (before?.Edition != edition || before?.Class != className) Forget(GearPart.Class);
        if (before?.Edition != edition || before?.Background != background || before?.Source != backgroundSource) Forget(GearPart.Background);

        var packages = StartingPackages.None;
        try
        {
            packages = (await books.GetAsync(ct)).Of(edition, className, background, backgroundSource);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogError(ex, "Loading the starting equipment of {Class} failed", className);
        }
        if (_shown != now) return; // another class or background was picked meanwhile
        Books = packages;
        if (Shop.Count > 0) return;

        try
        {
            var shop = StartingEquipmentRules.Shop(await catalog.GetAsync(edition, ct), edition);
            if (_shown?.Edition != edition) return;
            Shop = shop;
            _prices = shop.DistinctBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(i => i.Name, i => i.Price!.Value, StringComparer.OrdinalIgnoreCase);
            ShopFailed = false;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogError(ex, "Loading the shop for a new hero failed");
            if (_shown?.Edition == edition) ShopFailed = true;
        }
    }

    public void Want(GearMode mode) => _wanted = mode;

    public void RollGold()
    {
        if (_shown is not { } shown || RolledGold is not null || Books.Class?.Gold is not { } dice) return;
        _rolled[shown.Class] = dice.Times * Enumerable.Range(0, dice.Dice).Sum(_ => random.Next(1, dice.Sides + 1));
    }

    public PackageOption? Taken(GearPart part, int choice) =>
        Books.Of(part) is { } package ? StartingEquipmentRules.Taken(package.Choices[choice].Options, part, choice, Choice) : null;

    public void TakeOption(GearPart part, int choice, string key) => _options[new OptionSlot(part, choice)] = key;

    public string Picked(PickSlot slot, int at) => _picks.TryGetValue(slot, out var names) && at < names.Length ? names[at] : "";

    public void Pick(PickSlot slot, int count, int at, string? name)
    {
        if (!_picks.TryGetValue(slot, out var names) || names.Length != count) _picks[slot] = names = [.. Enumerable.Repeat("", count)];
        names[at] = name ?? "";
    }

    public decimal? PriceOf(string name) => _prices.TryGetValue(name, out var price) ? price : null;

    /// <summary>One more fits the money left.</summary>
    public bool CanBuy(string name)
    {
        if (PriceOf(name) is not { } price) return false;
        var have = _basket.Find(i => i.Name == name)?.Quantity ?? 0;
        var more = StartingEquipmentRules.Cost(price, have + 1) - StartingEquipmentRules.Cost(price, have);
        return have < EquipmentLine.MaxQuantity && more <= Result.Left;
    }

    public void Buy(string name)
    {
        if (!CanBuy(name)) return;
        var at = _basket.FindIndex(i => i.Name == name);
        if (at < 0) _basket.Add(new PackageItem(name, 1));
        else _basket[at] = _basket[at] with { Quantity = _basket[at].Quantity + 1 };
    }

    public void PutBack(string name)
    {
        var at = _basket.FindIndex(i => i.Name == name);
        if (at < 0) return;
        if (_basket[at].Quantity <= 1) _basket.RemoveAt(at);
        else _basket[at] = _basket[at] with { Quantity = _basket[at].Quantity - 1 };
    }

    private void Forget(GearPart part)
    {
        foreach (var slot in _options.Keys.Where(k => k.Part == part).ToList()) _options.Remove(slot);
        foreach (var slot in _picks.Keys.Where(k => k.Part == part).ToList()) _picks.Remove(slot);
    }
}