import dataclasses
import json
import os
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


def test_capitals_caption_at_a_page_top_inside_a_facility_does_not_end_it():
    """Constructed: a capitals caption set as the first line of the Workshop's continuation page, below a line ending a
    sentence. No real page prints one there, so the lines of pages 353-354 are edited; the facility must go on."""
    lines = []
    for n in (353, 354):
        lines += reading_order(load_ocr_page(FIX / f"{n:03d}.json", n))
    first = next(i for i, l in enumerate(lines) if l.page == 354)
    lines[first - 1] = dataclasses.replace(lines[first - 1], text="Mason's Tools.")
    lines.insert(first, dataclasses.replace(lines[first], text="THE WORKSHOP AT WORK"))
    ctx = ParseContext(slug="dmg24", source="XDMG", pages={}, system=GameSystem.DND5E_2024)
    p = next(p for p in parse_with(layout_for(EntityType.BASTION_FACILITY, GameSystem.DND5E_2024), lines, ctx)
             if p.name == "Workshop")
    assert "THE WORKSHOP AT WORK" in p.text and "the list above)." in p.text
    assert "Immediately after a character issues the Maintain" not in p.text


SPECIAL_FACILITIES = (  # the XDMG facilities of 5etools bastions.json with facilityType "special"
    "Arcane Study", "Archive", "Armory", "Barrack", "Demiplane", "Gaming Hall", "Garden", "Greenhouse", "Guildhall",
    "Laboratory", "Library", "Meditation Chamber", "Menagerie", "Observatory", "Pub", "Reliquary", "Sacristy",
    "Sanctuary", "Sanctum", "Scriptorium", "Smithy", "Stable", "Storehouse", "Teleportation Circle", "Theater",
    "Training Area", "Trophy Room", "War Room", "Workshop")
DMG24_OCR = (Path(os.environ.get("BOOKEXTRACTOR_OCR_CACHE", Path.home() / ".cache" / "bookextractor-ocr"))
             / "f2f3ede1ffca8aa33383f3e96063cfe9fc0ed607d7ac73fd40a43422c909cb53" / "ocr")


@pytest.mark.skipif(not DMG24_OCR.is_dir(), reason="the dmg24 OCR cache is missing")
def test_whole_book_finds_every_facility_and_each_ends_on_its_own_text():
    lines = []
    for f in sorted(DMG24_OCR.glob("*.json")):
        lines += reading_order(load_ocr_page(f, int(f.stem)))
    ctx = ParseContext(slug="dmg24", source="XDMG", pages={}, system=GameSystem.DND5E_2024)
    found = parse_with(layout_for(EntityType.BASTION_FACILITY, GameSystem.DND5E_2024), lines, ctx)
    assert sorted(p.name for p in found) == sorted(SPECIAL_FACILITIES)


@pytest.mark.skipif(not DMG24_OCR.is_dir(), reason="the dmg24 OCR cache is missing")
def test_whole_book_no_other_entity_shares_a_printed_line_with_a_facility():
    """The facility type is read before the world types, so the world reader never turns a facility page into a
    Faction or Lore section: no non-facility entity fails text-not-shared against a facility."""
    pages = [load_ocr_page(f, int(f.stem)) for f in sorted(DMG24_OCR.glob("*.json"))]
    result = assemble.extract_book(pages, "dmg24", set(assemble.ALL_TYPES))
    assert len([e for e in result.entities if e["type"] == "BastionFacility"]) == len(SPECIAL_FACILITIES)
    sharing = [(e["id"], c["reason"]) for e in result.entities if e["type"] != "BastionFacility"
               for c in e["checks"] if c["name"] == "text-not-shared" and not c["passed"] and ".bastionfacility." in c["reason"]]
    assert not sharing
