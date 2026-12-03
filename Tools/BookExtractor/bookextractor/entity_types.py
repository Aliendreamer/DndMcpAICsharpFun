"""The entity type names the extractor emits. Every type is spelled through this enum, never as a loose string."""
from __future__ import annotations

from enum import StrEnum


class EntityType(StrEnum):
    # values are the canonical JSON type strings
    MONSTER = "Monster"
    SPELL = "Spell"
    MAGIC_ITEM = "MagicItem"
    CLASS = "Class"
    SUBCLASS = "Subclass"
    RACE = "Race"
    SUBRACE = "Subrace"
    FEAT = "Feat"
    BACKGROUND = "Background"
    WEAPON = "Weapon"
    ARMOR = "Armor"
    ITEM = "Item"
    VEHICLE_MOUNT = "VehicleMount"
    OBJECT = "Object"
    TRAP = "Trap"
    DISEASE_POISON = "DiseasePoison"
    CONDITION = "Condition"
    GOD = "God"
    RULE = "Rule"
    PLANE = "Plane"
    FACTION = "Faction"
    LOCATION = "Location"
    LORE = "Lore"
    BASTION_FACILITY = "BastionFacility"
