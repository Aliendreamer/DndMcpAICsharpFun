using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Features.Cosmere.Play;

namespace DndMcpAICsharpFun.Features.Campaigns.Rests;

/// <summary>What one hero got back, as counts.</summary>
public sealed record RestLine(
    int Hp, int Slots, int PactSlots, int HitDice, int Exhaustion, int TempHpLost, int Uses = 0, int Charges = 0,
    int TempHp = 0, IReadOnlyList<string>? Boons = null)
{
    public static RestLine From(RestGains gains) => new(
        gains.Hp + gains.ExtraHp, gains.Slots.Sum(s => s.Left), gains.PactSlots, gains.HitDice.Values.Sum(),
        gains.Exhaustion, gains.TempHpLost, gains.Uses.Sum(u => u.Back),
        // The log is read by everyone at the table, so a secret item is not counted.
        gains.Items.Where(i => !i.Secret).Sum(i => i.Back ?? 0),
        gains.TempHp, gains.Boons.Count > 0 ? gains.Boons : null);
}

/// <summary>A hero of a rest's log entry; <see cref="Gains"/> is null until it finishes, and stays so when cancelled.</summary>
/// <param name="Cosmere">What a hero of a Cosmere campaign got; it has no <see cref="Gains"/>.</param>
public sealed record RestLogHero(
    long HeroId, string Name, RestLine? Gains,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] RestGain? Cosmere = null);

/// <summary>The payload of a <c>Rest</c> log entry. The database's <c>app_rest_log_add</c> knows its property names.</summary>
public sealed record RestLogPayload(
    [property: JsonConverter(typeof(JsonStringEnumConverter<RestKind>))] RestKind Kind,
    IReadOnlyList<RestLogHero> Heroes);

/// <summary>Reading, writing and the words of a rest's log entry.</summary>
public static class RestLog
{
    public static string Write(RestLogPayload payload) => JsonSerializer.Serialize(payload);

    public static string Write(RestLine line) => JsonSerializer.Serialize(line);

    /// <summary>Throws on JSON that is no payload, as the other log payloads do.</summary>
    public static RestLogPayload? Read(string json) => JsonSerializer.Deserialize<RestLogPayload>(json);

    public static string Title(RestKind kind) => kind == RestKind.Short ? "Short rest" : "Long rest";

    /// <summary>"Alda +9 HP, 2 warlock slots · Bren".</summary>
    public static string Detail(IReadOnlyList<RestLogHero> heroes) => string.Join(" · ", heroes.Select(Hero));

    /// <summary>"+4 health, −1 exhaustion"; empty when the rest gave a Cosmere hero nothing.</summary>
    public static string Gains(RestGain gain)
    {
        var parts = new List<string>();
        if (gain.Health > 0) parts.Add($"+{gain.Health} health");
        if (gain.Focus > 0) parts.Add($"+{gain.Focus} focus");
        if (gain.Exhausted > 0) parts.Add($"−{gain.Exhausted} exhaustion");
        if (gain.Injuries > 0) parts.Add(gain.Injuries == 1 ? "1 injury healed" : $"{gain.Injuries} injuries healed");
        return string.Join(", ", parts);
    }

    private static string Hero(RestLogHero hero)
    {
        var parts = new List<string>();
        if (hero.Cosmere is { } cosmere) return $"{hero.Name} {Gains(cosmere)}".TrimEnd();

        if (hero.Gains is not { } g) return hero.Name;
        if (g.Hp > 0) parts.Add($"+{g.Hp} HP");
        if (g.Slots > 0) parts.Add(CampaignLogTexts.Counted(g.Slots, "spell slot"));
        if (g.PactSlots > 0) parts.Add(CampaignLogTexts.Counted(g.PactSlots, "warlock slot"));
        if (g.HitDice > 0) parts.Add(g.HitDice == 1 ? "1 Hit Die" : $"{g.HitDice} Hit Dice");
        if (g.Exhaustion > 0) parts.Add($"{CampaignLogTexts.Counted(g.Exhaustion, "level")} of exhaustion");
        if (g.TempHp > 0) parts.Add($"{g.TempHp} temporary HP");
        else if (g.TempHpLost > 0) parts.Add("temporary HP ended");
        parts.AddRange(g.Boons ?? []);
        if (g.Uses > 0) parts.Add(CampaignLogTexts.Counted(g.Uses, "feature use"));
        if (g.Charges > 0) parts.Add(CampaignLogTexts.Counted(g.Charges, "item charge"));
        return parts.Count == 0 ? hero.Name : $"{hero.Name} {string.Join(", ", parts)}";
    }
}