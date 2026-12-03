import json
from pathlib import Path

import jsonschema
import pytest

from bookextractor import assemble
from bookextractor.entity_types import EntityType
from bookextractor.layout import reading_order
from bookextractor.layouts import layout_for, parse_with
from bookextractor.layouts.bastion2024 import BastionFacility2024Layout, read_orders
from bookextractor.model import load_ocr_page
from bookextractor.parsers import ParseContext
from bookextractor.systems import GameSystem

FIX = Path(__file__).parent / "fixtures" / "ocr" / "dmg24"
SCHEMAS = Path(__file__).parents[3] / "Schemas" / "canonical"


def facilities(*ns):
    lines = []
    for n in ns:
        lines += reading_order(load_ocr_page(FIX / f"{n:03d}.json", n))
    ctx = ParseContext(slug="dmg24", source="XDMG", pages={}, system=GameSystem.DND5E_2024)
    return parse_with(layout_for(EntityType.BASTION_FACILITY, GameSystem.DND5E_2024), lines, ctx)


def get(name, *ns):
    return next(p for p in facilities(*ns) if p.name == name)


def test_layout_is_registered_for_2024():
    assert isinstance(layout_for(EntityType.BASTION_FACILITY, GameSystem.DND5E_2024), BastionFacility2024Layout)


def test_barrack():
    p = get("Barrack", 343)
    f = p.fields
    assert f["level"] == 5 and f["prerequisite"] == "None" and f["space"] == "Roomy"
    assert f["hirelings"] == "1" and f["orders"] == ["Recruit"]
    assert "Recruit: Bastion Defenders" in p.text
    assert "mannequins" not in p.text


def test_armory():
    p = get("Armory", 343)
    assert p.fields["orders"] == ["Trade"]
    assert "Stock Armory" in p.text
    assert "Bastion Defenders are recruited" not in p.text
    assert [e["name"] for e in p.fields["entries"] if isinstance(e, dict)] == ["Trade: Stock Armory"]


def test_facility_continues_into_next_column():
    p = get("Workshop", 353, 354)
    assert p.fields["hirelings"] == "3" and p.fields["orders"] == ["Craft"]
    assert "the list above)." in p.text and "Mason's Tools" in p.text
    assert "Craft: Magic Item (Implement)" in p.text
    assert "Immediately after a character issues the Maintain" not in p.text
    assert "Bastion Events" not in p.text


def test_label_lines_do_not_swallow_text_on_the_next_page():
    p = get("Sacristy", 348, 349)
    assert p.fields["orders"] == ["Craft"]
    assert p.fields["entries"][0].startswith("A Sacristy serves as a preparation")
    assert "Spell Refreshment" in p.text


def test_facility_stops_before_the_summary_table_page():
    p = get("Arcane Study", 340, 341)
    assert p.fields["orders"] == ["Craft"] and p.fields["prerequisite"].startswith("Ability to use an Arcane Focus")
    assert "crafting the item." in p.text
    assert "SPECIAL FACILITIES" not in p.text


def test_illustration_caption_is_not_part_of_the_entries():
    p = get("Laboratory", 346)
    assert "Craft: Poison" in p.text and "A CAULDRON IS STANDARO" in p.text
    assert not any("CAULDRON" in (e if isinstance(e, str) else e["entries"][0]) for e in p.fields["entries"])


def test_orders_split():
    assert read_orders("Craft, Trade") == ["Craft", "Trade"]
    assert read_orders("Craft or Trade") == ["Craft", "Trade"]
    assert read_orders("Craft (see below)") == ["Craft"]


def test_summary_table_is_not_a_facility():
    assert facilities(341) == []


def test_fields_validate_against_schema():
    schema = json.loads((SCHEMAS / "BastionFacilityFields.schema.json").read_text(encoding="utf-8"))
    found = facilities(343) + facilities(353, 354)
    assert len(found) == 5  # Armory, Barrack, Trophy Room, War Room, Workshop
    for p in found:
        jsonschema.validate(p.fields, schema)


def test_no_2014_layout():
    with pytest.raises(KeyError):
        layout_for(EntityType.BASTION_FACILITY, GameSystem.DND5E_2014)
    pages = [load_ocr_page(Path(__file__).parent / "fixtures" / "ocr" / "phb" / "022.json", 22)]
    result = assemble.extract_book(pages, "phb", {EntityType.BASTION_FACILITY})
    assert not [e for e in result.entities if e["type"] == "BastionFacility"]
