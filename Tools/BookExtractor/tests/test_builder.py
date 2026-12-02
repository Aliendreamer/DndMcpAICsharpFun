import pytest

from bookextractor.builder import REQUIRED_FIELDS, EntityBuilder, IncompleteEntity
from bookextractor.checks import Check
from bookextractor.entity_types import EntityType
from bookextractor.parsers import Parsed


def test_build_missing_required_field(monkeypatch):
    monkeypatch.setitem(REQUIRED_FIELDS, EntityType.SPELL, frozenset({"level", "school"}))
    with pytest.raises(IncompleteEntity) as e:
        EntityBuilder(EntityType.SPELL).named("X").fields({"school": "V"}).build()
    assert "level" in e.value.missing and "X" in str(e.value)


def test_build_round_trips_parsed():
    p = Parsed(EntityType.ITEM, "Elf", {"speed": 30}, "text", [], checks=[Check("c", True, "")],
               variant_of="Dwarf", table_row=True, category_raw="Races")
    assert EntityBuilder.of(p).build() == p


def test_fluent_setters():
    p = (EntityBuilder(EntityType.ITEM).named("Odin").field("a", 1).text("t").check(Check("c", True, ""))
         .variant_of(None).table_row(True).category_raw("x").build())
    assert (p.name, p.fields, p.text, p.table_row, p.category_raw) == ("Odin", {"a": 1}, "t", True, "x")
    assert len(p.checks) == 1


def test_required_fields_cover_known_types_only():
    assert set(REQUIRED_FIELDS) <= set(EntityType)
