namespace DndMcpAICsharpFun.Features.Dice;

/// <summary><c>DeathSave</c> is a saving throw without an ability; only <see cref="RollService.RollDeathSaveAsync"/> makes one.</summary>
public enum RollPurposeKind { Free, Skill, Save, Ability, Initiative, SpellAttack, WeaponAttack, WeaponDamage, Dm, DeathSave }

public enum Ability { Strength, Dexterity, Constitution, Intelligence, Wisdom, Charisma }

/// <summary>What a roll is for. <paramref name="Name"/> is the skill, ability, weapon or DM text.</summary>
public sealed record RollPurpose(RollPurposeKind Kind, string? Name);

/// <summary><paramref name="Ranged"/> means a ranged weapon (bows, crossbows, slings, darts…), not a thrown melee
/// weapon: a Handaxe or Javelin is Ranged = false and uses Strength. <paramref name="MagicBonus"/> is the +1 to +3 of a
/// magic variant, whose <paramref name="Name"/> then reads "Longsword +1".</summary>
public sealed record WeaponInfo(string Name, string Category, string DamageDice, bool Finesse, bool Ranged, int MagicBonus = 0, bool TwoHanded = false);

/// <summary>A bonus with the parts it is made of; <paramref name="Value"/> null means "bonus unknown".</summary>
public sealed record RollBonus(int? Value, IReadOnlyList<string> Parts);

/// <summary>A magic item of the hero's that adds to rolls: <paramref name="Save"/> to every saving throw (Cloak of Protection: 1),
/// <paramref name="Check"/> to every ability check, skills included (Luckstone: 1 and 1).</summary>
public sealed record ItemBonus(string Name, int Save, int Check);