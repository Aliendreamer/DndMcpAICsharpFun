# <a id="DndMcpAICsharpFun_Domain_Entities_Fields"></a> Namespace DndMcpAICsharpFun.Domain.Entities.Fields

### Classes

 [ArmorFields](DndMcpAICsharpFun.Domain.Entities.Fields.ArmorFields.md)

 [AttackRange](DndMcpAICsharpFun.Domain.Entities.Fields.AttackRange.md)

 [BackgroundFields](DndMcpAICsharpFun.Domain.Entities.Fields.BackgroundFields.md)

 [ClassFields](DndMcpAICsharpFun.Domain.Entities.Fields.ClassFields.md)

 [ConditionFields](DndMcpAICsharpFun.Domain.Entities.Fields.ConditionFields.md)

 [DamagePart](DndMcpAICsharpFun.Domain.Entities.Fields.DamagePart.md)

 [DiseasePoisonFields](DndMcpAICsharpFun.Domain.Entities.Fields.DiseasePoisonFields.md)

 [FactionFields](DndMcpAICsharpFun.Domain.Entities.Fields.FactionFields.md)

 [FeatFields](DndMcpAICsharpFun.Domain.Entities.Fields.FeatFields.md)

 [GodFields](DndMcpAICsharpFun.Domain.Entities.Fields.GodFields.md)

 [HitDice](DndMcpAICsharpFun.Domain.Entities.Fields.HitDice.md)

 [ItemFields](DndMcpAICsharpFun.Domain.Entities.Fields.ItemFields.md)

 [LocationFields](DndMcpAICsharpFun.Domain.Entities.Fields.LocationFields.md)

 [MagicItemFields](DndMcpAICsharpFun.Domain.Entities.Fields.MagicItemFields.md)

 [MonsterBlock](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterBlock.md)

 [MonsterFields](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterFields.md)

 [MonsterHp](DndMcpAICsharpFun.Domain.Entities.Fields.MonsterHp.md)

 [ObjectAttack](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectAttack.md)

A named attack action for an `Object` (mirrors MonsterBlock).

 [ObjectFields](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectFields.md)

Structured fields for a D&amp;D `Object` — a non-creature that has combat
statistics (siege weapons, suspended cauldrons, animated doors/statues). A deliberate subset of
`MonsterFields`: objects have Armor Class, Hit Points, immunities, and attack actions,
but none of the creature-only fields (ability scores, CR, senses, legendary/lair actions, etc.).
Uses its OWN `ObjectHp`/`ObjectAttack` sub-types (NOT the shared MonsterHp/
MonsterBlock) so the generated schema inlines them with no <code>$ref</code> — a <code>$ref</code> to a shared
definition dangles when this schema is embedded as a branch in the extraction discriminated union
(Ollama rejects the union with "definitions not in ...").

 [ObjectHp](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectHp.md)

Hit points for an `Object` (mirrors MonsterHp but is Object-owned).

 [PlaneFields](DndMcpAICsharpFun.Domain.Entities.Fields.PlaneFields.md)

 [RaceFields](DndMcpAICsharpFun.Domain.Entities.Fields.RaceFields.md)

 [SpellComponents](DndMcpAICsharpFun.Domain.Entities.Fields.SpellComponents.md)

 [SpellDistance](DndMcpAICsharpFun.Domain.Entities.Fields.SpellDistance.md)

 [SpellDurationItem](DndMcpAICsharpFun.Domain.Entities.Fields.SpellDurationItem.md)

 [SpellFields](DndMcpAICsharpFun.Domain.Entities.Fields.SpellFields.md)

 [SpellRange](DndMcpAICsharpFun.Domain.Entities.Fields.SpellRange.md)

 [SpellTime](DndMcpAICsharpFun.Domain.Entities.Fields.SpellTime.md)

 [SubclassFields](DndMcpAICsharpFun.Domain.Entities.Fields.SubclassFields.md)

 [SubraceFields](DndMcpAICsharpFun.Domain.Entities.Fields.SubraceFields.md)

 [TrapFields](DndMcpAICsharpFun.Domain.Entities.Fields.TrapFields.md)

 [VehicleMountFields](DndMcpAICsharpFun.Domain.Entities.Fields.VehicleMountFields.md)

 [WeaponFields](DndMcpAICsharpFun.Domain.Entities.Fields.WeaponFields.md)

