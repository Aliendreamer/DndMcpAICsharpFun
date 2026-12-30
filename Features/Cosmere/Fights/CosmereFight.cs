using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>A fight of a Cosmere campaign, running until it has an end; at most one runs. The database shows it to the
/// Owner and the Co-DMs only: players get what <see cref="PlayerFight"/> makes of it.</summary>
public sealed class CosmereFight
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    public string Name { get; set; } = "";
    public FightState State { get; set; } = FightState.Begin([], new(0, 0, 0));
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
}

/// <summary>The phases of a round in their order.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FightPhase>))]
public enum FightPhase { FastHeroes, FastEnemies, SlowHeroes, SlowEnemies }

/// <summary>An ally is someone the DM plays for the heroes: it acts in the enemies' phases.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FightSide>))]
public enum FightSide { Hero, Ally, Enemy }

/// <param name="Acting">The fighter whose turn it is.</param>
/// <param name="NextId">The id the next fighter or attack gets; none is given twice.</param>
/// <param name="Lines">What happened, for the log.</param>
/// <param name="Turns">The handbook's numbers when the fight began.</param>
/// <param name="Attacks">The last ones, the newest at the end.</param>
public sealed record FightState(
    int Round, FightPhase Phase, int? Acting, int NextId, IReadOnlyList<Fighter> Fighters, IReadOnlyList<FightNote> Lines, TurnNumbers Turns,
    IReadOnlyList<FightAttack>? Attacks = null, IReadOnlyList<TokenPlace>? Places = null, IReadOnlyList<TokenSize>? Sizes = null)
{
    public static FightState Begin(IEnumerable<Fighter> fighters, TurnNumbers turns)
    {
        var all = FightTurns.Numbered(fighters.Select((f, i) => FightTurns.Entering(f) with { Id = i + 1 }));
        return new(1, FightPhase.FastHeroes, null, all.Count + 1, all, [], turns);
    }
}

/// <param name="Secret">Only the DMs may read it: it names someone who was hidden.</param>
public sealed record FightNote(int Round, string Text, bool Secret = false);

/// <summary>Someone in a fight. A hero's health and focus are not here: they stay with the hero.</summary>
/// <param name="HeroId">Set for a hero, and then <paramref name="Foe"/> is null.</param>
/// <param name="Kind">Its plain name while the players have never seen it; <paramref name="Name"/> is then the DMs' own.</param>
/// <param name="Took">The turns taken in this round.</param>
/// <param name="Actions">What is left of the turn it is having.</param>
/// <param name="Reaction">It has a reaction to use.</param>
public sealed record Fighter(
    int Id, FightSide Side, string Name, long? HeroId = null, FoeNumbers? Foe = null, IReadOnlyList<TurnTaken>? Took = null,
    int Actions = 0, bool Reaction = true, bool Surprised = false, bool Hidden = false, bool Defeated = false,
    string? Kind = null, int? Slot = null)
{
    public bool HasTaken(bool fast) => Took?.Any(t => t.Fast == fast) == true;

    [JsonIgnore]
    public bool IsBoss => Foe?.Role == AdversaryRole.Boss;
}

public sealed record TurnTaken(bool Fast);

/// <summary>Where a fighter's token was put on one of the maps.</summary>
/// <param name="X">The token's middle, as a share of the map's width.</param>
/// <param name="Y">Its top, as a share of the height.</param>
public sealed record TokenPlace(long Map, int Fighter, double X, double Y);

/// <summary>A token's width on one of the maps, in percent of the map's.</summary>
public sealed record TokenSize(long Map, double Size);

/// <summary>The numbers of an adversary, copied when it joins: a later correction of the book doesn't change the fight.</summary>
/// <param name="Record">Its stat block in the books, whose text is read there by who may see it.</param>
public sealed record FoeNumbers(
    string Record, [property: JsonConverter(typeof(JsonStringEnumConverter<AdversaryRole>))] AdversaryRole? Role,
    int Health, int MostHealth, int Focus, int MostFocus, int Investiture, int MostInvestiture,
    int Deflect, string? DeflectNote, int Physical, int Cognitive, int Spiritual)
{
    public static FoeNumbers Of(Adversary a) => new(
        a.Id, a.Role, a.Health, a.Health, a.Focus, a.Focus, a.Investiture, a.Investiture, a.Deflect, a.DeflectNote,
        a.Physical, a.Cognitive, a.Spiritual);
}