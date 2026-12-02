import json
from pathlib import Path

import jsonschema

from bookextractor import assemble  # noqa: F401  (registers every type's layout)
from bookextractor.layout import reading_order
from bookextractor.layouts import layout_for, parse_with
from bookextractor.layouts.spell2024 import Spell2024Layout, _level_line_2024, _time_field_2024
from bookextractor.entity_types import EntityType
from bookextractor.model import load_ocr_page
from bookextractor.parsers import ParseContext
from bookextractor.systems import GameSystem

FIX = Path(__file__).parent / "fixtures" / "ocr" / "phb24"
SCHEMAS = Path(__file__).parents[3] / "Schemas" / "canonical"


def spells(*ns):
    lines = []
    for n in ns:
        lines += reading_order(load_ocr_page(FIX / f"{n:03d}.json", n))
    ctx = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)
    return parse_with(layout_for(EntityType.SPELL, GameSystem.DND5E_2024), lines, ctx)


def get(name, *ns):
    return next(p for p in spells(*ns) if p.name == name)


def test_spell_fields_validate_against_the_canonical_schema():
    schema = json.loads((SCHEMAS / "SpellFields.schema.json").read_text(encoding="utf-8"))
    got = spells(273, 274)
    assert {"Fireball", "Fire Bolt"} <= {p.name for p in got}
    for p in got:
        jsonschema.validate(p.fields, schema)


def test_layout_is_registered_for_2024():
    assert isinstance(layout_for(EntityType.SPELL, GameSystem.DND5E_2024), Spell2024Layout)


def test_fireball():
    f = get("Fireball", 273).fields
    assert f["level"] == 3 and f["school"] == "V"
    assert f["classes"] == ["Sorcerer", "Wizard"]
    assert f["time"] == [{"number": 1, "unit": "action"}]
    assert f["range"] == {"type": "point", "distance": {"type": "feet", "amount": 150}}
    assert f["components"] == {"v": True, "s": True, "m": "a ball of bat guano and sulfur"}
    assert f["duration"] == [{"type": "instant"}]
    assert f["ritual"] is False and f["concentration"] is False
    assert [p.name for p in spells(273)][:2] == ["Fireball", "Fire Bolt"]


def test_cantrip():
    p = get("Fire Bolt", 273)
    assert p.fields["level"] == 0 and p.fields["school"] == "V"
    assert [c.name for c in p.checks][0] == "level-school" and p.checks[0].passed


def test_noisy_level_line():
    assert _level_line_2024("Level 3 Evocatlon (Sorcerer, WizARd)")[:2] == (3, "V")
    assert _level_line_2024("Level 3 Evocatlon (Sorcerer, WizARd)")[2] == ["Sorcerer", "Wizard"]
    assert _level_line_2024("Evocation Cantrip (Sorcerer, Wizard)") == (0, "V", ["Sorcerer", "Wizard"])
    assert _level_line_2024("Casting Time: Action") is None


def test_fireball_text_excludes_neighbour():
    assert "Cantrip Upgrade" not in get("Fireball", 273).text


def test_higher_level_paragraph_is_an_entry():
    f = get("Fireball", 273).fields
    (h,) = f["entriesHigherLevel"]
    assert h["type"] == "entries" and h["name"] == "Using a Higher-Level Spell Slot"
    assert h["entries"][0].startswith("The damage increases by") and h["entries"][0].endswith("level above 3.")
    assert all("Higher-Level" not in e for e in f["entries"])


def test_cantrip_upgrade_is_an_entry():
    f = get("Fire Bolt", 273).fields
    assert [h["name"] for h in f["entriesHigherLevel"]] == ["Cantrip Upgrade"]


def test_casting_times_have_no_count():
    assert _time_field_2024("Action") == ([{"number": 1, "unit": "action"}], False)
    assert _time_field_2024("Bonus Action") == ([{"number": 1, "unit": "bonus"}], False)
    assert _time_field_2024("1 minute") == ([{"number": 1, "unit": "minute"}], False)
    assert _time_field_2024("Action or Ritual") == ([{"number": 1, "unit": "action"}], True)
    assert _time_field_2024("10 minutes or Ritual") == ([{"number": 10, "unit": "minute"}], True)
    t, _ = _time_field_2024("Reaction, which you take when you are hit")
    assert t == [{"number": 1, "unit": "reaction", "condition": "which you take when you are hit"}]


def test_spells_across_two_columns_and_pages():
    names = [p.name for p in spells(273, 274)]
    assert {"Fireball", "Fire Bolt", "Fire Shield", "Fire Storm", "Flame Blade", "Flame Strike", "Flaming Sphere",
            "Flesh to Stone"} <= set(names)
    assert get("Flame Blade", 273, 274).fields["time"] == [{"number": 1, "unit": "bonus"}]
    assert get("Fire Shield", 273).fields["classes"] == ["Druid", "Sorcerer", "Wizard"]
