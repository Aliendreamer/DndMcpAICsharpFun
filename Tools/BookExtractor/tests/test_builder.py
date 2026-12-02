import pytest

from bookextractor.builder import REQUIRED_FIELDS, EntityBuilder, IncompleteEntity, required_fields
from bookextractor.checks import Check
from bookextractor.entity_types import EntityType
from bookextractor.parsers import Parsed
from bookextractor.systems import GameSystem


def test_required_fields_fall_back_to_2014():
    assert (required_fields(EntityType.SPELL, GameSystem.DND5E_2024)
            == required_fields(EntityType.SPELL, GameSystem.DND5E_2014))


def test_a_2024_requirement_overrides(monkeypatch):
    monkeypatch.setitem(REQUIRED_FIELDS, (EntityType.FEAT, GameSystem.DND5E_2024), frozenset({"category"}))
    # `entries` is the 2014 requirement only; a 2024 feat with `category` alone builds
    assert EntityBuilder(EntityType.FEAT).named("F").field("category", "G").build(GameSystem.DND5E_2024)
    with pytest.raises(IncompleteEntity):
        EntityBuilder(EntityType.FEAT).named("F").field("category", "G").build(GameSystem.DND5E_2014)


def test_build_missing_required_field(monkeypatch):
    monkeypatch.setitem(REQUIRED_FIELDS, (EntityType.SPELL, GameSystem.DND5E_2014), frozenset({"level", "school"}))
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
    assert {t for t, _ in REQUIRED_FIELDS} <= set(EntityType)
