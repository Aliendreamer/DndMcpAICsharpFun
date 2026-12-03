"""The one place an extracted entity is assembled: layouts describe an entity through an `EntityBuilder`, and
`build()` turns it into a `Parsed` once every field its type always carries is present."""
from __future__ import annotations

from .checks import Check
from .entity_types import EntityType
from .model import Line
from .parsers import Parsed
from .systems import GameSystem

# the field keys every entity of the type carries in the 2014 books (`tests/fingerprint.py field-stats`, 16 books)
REQUIRED_FIELDS: dict[tuple[EntityType, GameSystem], frozenset[str]] = {
    (EntityType.MONSTER, GameSystem.DND5E_2014): frozenset({'ac', 'cr', 'size', 'speed', 'type'}),
    (EntityType.SPELL, GameSystem.DND5E_2014): frozenset({'components', 'concentration', 'duration', 'entries', 'entriesHigherLevel', 'level', 'range', 'ritual', 'school', 'time'}),
    (EntityType.MAGIC_ITEM, GameSystem.DND5E_2014): frozenset({'entries', 'rarity', 'reqAttune', 'type', 'wondrous'}),
    (EntityType.CLASS, GameSystem.DND5E_2014): frozenset({'classFeatures', 'entries', 'hd', 'multiclassing', 'proficiency', 'startingProficiencies', 'subclassTitle'}),
    (EntityType.SUBCLASS, GameSystem.DND5E_2014): frozenset({'className', 'classSource', 'entries', 'shortName', 'subclassFeatures'}),
    (EntityType.RACE, GameSystem.DND5E_2014): frozenset({'ability', 'darkvision', 'entries', 'size'}),
    (EntityType.SUBRACE, GameSystem.DND5E_2014): frozenset({'entries', 'raceName', 'raceSource'}),
    (EntityType.FEAT, GameSystem.DND5E_2014): frozenset({'entries'}),
    (EntityType.BACKGROUND, GameSystem.DND5E_2014): frozenset({'entries', 'skillProficiencies'}),
    (EntityType.WEAPON, GameSystem.DND5E_2014): frozenset({'weaponCategory'}),
    (EntityType.ARMOR, GameSystem.DND5E_2014): frozenset({'ac', 'type', 'value', 'weight'}),
    (EntityType.ITEM, GameSystem.DND5E_2014): frozenset(),
    (EntityType.VEHICLE_MOUNT, GameSystem.DND5E_2014): frozenset(),
    (EntityType.OBJECT, GameSystem.DND5E_2014): frozenset({'ac', 'description', 'hp', 'immune'}),
    (EntityType.TRAP, GameSystem.DND5E_2014): frozenset({'entries'}),
    (EntityType.DISEASE_POISON, GameSystem.DND5E_2014): frozenset({'entries'}),
    (EntityType.CONDITION, GameSystem.DND5E_2014): frozenset({'entries'}),
    (EntityType.GOD, GameSystem.DND5E_2014): frozenset({'alignment', 'domains', 'entries', 'pantheon'}),
    (EntityType.RULE, GameSystem.DND5E_2014): frozenset({'entries'}),
    (EntityType.PLANE, GameSystem.DND5E_2014): frozenset({'category', 'entries'}),
    (EntityType.FACTION, GameSystem.DND5E_2014): frozenset({'entries'}),
    (EntityType.LOCATION, GameSystem.DND5E_2014): frozenset({'category', 'entries', 'setting'}),
    (EntityType.LORE, GameSystem.DND5E_2014): frozenset({'entries'}),
    (EntityType.BASTION_FACILITY, GameSystem.DND5E_2024): frozenset({'level', 'orders'}),
}


def required_fields(t: EntityType, system: GameSystem) -> frozenset[str]:
    """The fields the type always carries in the system, else in 2014; none when the type has no entry."""
    found = REQUIRED_FIELDS.get((t, system))
    if found is None:
        found = REQUIRED_FIELDS.get((t, GameSystem.DND5E_2014), frozenset())
    return found


class IncompleteEntity(Exception):
    """A builder was built without a field its type always carries."""

    def __init__(self, t: EntityType, name: str, missing: frozenset[str]) -> None:
        self.entity_type, self.name, self.missing = t, name, missing
        super().__init__(f"{t} {name!r} is missing required fields: {', '.join(sorted(missing))}")


class EntityBuilder:
    def __init__(self, t: EntityType) -> None:
        self._type = t
        self._name = ""
        self._fields: dict = {}
        self._text = ""
        self._lines: list[Line] = []
        self._checks: list[Check] = []
        self._variant_of: str | None = None
        self._table_row = False
        self._category_raw = ""

    @classmethod
    def of(cls, p: Parsed) -> EntityBuilder:
        """A builder holding every attribute of an already parsed entity."""
        return (cls(p.type).named(p.name).fields(p.fields).text(p.text).lines(p.lines).checks(p.checks)
                .variant_of(p.variant_of).table_row(p.table_row).category_raw(p.category_raw))

    def named(self, name: str) -> EntityBuilder:
        self._name = name
        return self

    def field(self, key: str, value) -> EntityBuilder:
        self._fields[key] = value
        return self

    def fields(self, values: dict) -> EntityBuilder:
        self._fields = values  # kept by reference: the entity's fields dict is what the parser returned
        return self

    def text(self, text: str) -> EntityBuilder:
        self._text = text
        return self

    def lines(self, lines: list[Line]) -> EntityBuilder:
        self._lines = lines
        return self

    def check(self, check: Check) -> EntityBuilder:
        self._checks.append(check)
        return self

    def checks(self, checks: list[Check]) -> EntityBuilder:
        self._checks = checks
        return self

    def variant_of(self, name: str | None) -> EntityBuilder:
        self._variant_of = name
        return self

    def table_row(self, value: bool) -> EntityBuilder:
        self._table_row = value
        return self

    def category_raw(self, text: str) -> EntityBuilder:
        self._category_raw = text
        return self

    def build(self, system: GameSystem = GameSystem.DND5E_2014) -> Parsed:
        missing = required_fields(self._type, system) - self._fields.keys()
        if missing:
            raise IncompleteEntity(self._type, self._name, frozenset(missing))
        return Parsed(type=self._type, name=self._name, fields=self._fields, text=self._text, lines=self._lines,
                      checks=self._checks, variant_of=self._variant_of, table_row=self._table_row,
                      category_raw=self._category_raw)
