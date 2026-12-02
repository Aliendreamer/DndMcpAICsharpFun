import json
from pathlib import Path

import jsonschema

from bookextractor import assemble  # noqa: F401  (registers every type's layout)
from bookextractor.entity_types import EntityType
from bookextractor.layout import reading_order
from bookextractor.layouts import layout_for, parse_with
from bookextractor.layouts.race2024 import Race2024Layout, Subrace2024Layout, _box, read_species
from bookextractor.model import Line, load_ocr_page
from bookextractor.parsers import ParseContext
from bookextractor.systems import GameSystem

FIX = Path(__file__).parent / "fixtures" / "ocr" / "phb24"
SCHEMAS = Path(__file__).parents[3] / "Schemas" / "canonical"
CTX = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)
H = 20.0


def species(*ns):
    lines = []
    for n in ns:
        lines += reading_order(load_ocr_page(FIX / f"{n:03d}.json", n))
    return parse_with(layout_for(EntityType.RACE, GameSystem.DND5E_2024), lines, CTX)


def line(text, y, x=100.0, page=1):
    return Line(text=text, box=(x, y, x + 400.0, y + H), height=H, page=page, frags=[])


def test_species_fields_validate_against_the_canonical_schema():
    schema = json.loads((SCHEMAS / "RaceFields.schema.json").read_text(encoding="utf-8"))
    got = species(187)
    assert [p.name for p in got] == ["Dwarf"]
    for p in got:
        jsonschema.validate(p.fields, schema)


def test_layout_is_registered_for_2024():
    assert isinstance(layout_for(EntityType.RACE, GameSystem.DND5E_2024), Race2024Layout)
    assert isinstance(layout_for(EntityType.SUBRACE, GameSystem.DND5E_2024), Subrace2024Layout)
    assert Race2024Layout.CREATURE_TYPE.match("Creature Type: Humanoid")


def test_dwarf():
    (p,) = species(187)
    assert p.name == "Dwarf" and p.type == EntityType.RACE
    f = p.fields
    assert "creatureTypes" not in f and f["size"] == ["M"] and f["speed"] == 30
    assert f["darkvision"] == 120 and f["ability"] is None
    names = [e["name"] for e in f["entries"]]
    assert names == ["Darkvision", "Dwarven Resilience", "Dwarven Toughness", "Stonecunning"]
    assert "Resistance to Poison damage" in f["entries"][1]["entries"][0]
    assert all(c.passed for c in p.checks)


def test_extra_paragraph_joins_its_trait_and_description_is_excluded():
    (p,) = species(187)
    stone = p.fields["entries"][3]["entries"]
    assert len(stone) == 2 and stone[1].startswith("You can use this Bonus Action")
    assert "Dwarves were raised" not in p.text and "Dwarf Traits" in p.text


def test_whole_page_of_the_next_species_is_excluded():
    (p,) = species(187, 188)
    assert "Stonecunning" in p.text
    assert "Created by the god Corellon" not in p.text


def test_two_column_box_text_order():
    """The reading order puts the other column's description between the box's labels."""
    body = [
        line("Dwarf Traits", 0),
        line("Creature Type: Humanoid", 30),
        line("Size: Medium (about 4-7 feet tall) or Small (about 2-4", 60),
        line("The original dwarves carved cities", 90, x=900.0),
        line("feet tall), chosen when you select this species", 120, x=130.0),
        line("and strongholds into mountainsides", 150, x=900.0),
        line("Speed: 30 feet", 180),
        line("As a Dwarf, you have these special traits.", 210),
        line("Darkvision. You have Darkvision with a range of", 240, x=130.0),
        line("60 feet.", 270),
    ]
    box, _ = _box(body, 0, len(body))
    assert box["size"] == "Medium (about 4-7 feet tall) or Small (about 2-4 feet tall), chosen when you select this species"
    assert box["speed"] == "30 feet" and box["type"] == "Humanoid"
    p = read_species(body, 0, len(body))
    assert p.fields["size"] == ["S", "M"] and p.fields["speed"] == 30 and p.fields["darkvision"] == 60
    assert "creatureTypes" not in p.fields and "Creature Type: Humanoid" in p.text
    assert [e["name"] for e in p.fields["entries"]] == ["Darkvision"]
    assert "original dwarves" not in str(p.fields["entries"])  # the description is no trait text


def test_interleaved_description_with_size_and_speed_words_is_not_the_box():
    body = [
        line("Gnome Traits", 0),
        line("Creature Type: Humanoid", 30),
        line("Size: Small (about 3-4", 60),
        line("Gnomes are Large of heart, with a Speed of 90 feet", 90, x=900.0),
        line("feet tall)", 120, x=130.0),
        line("Speed: 30 feet", 150),
        line("As a Gnome, you have these special traits.", 180),
        line("Darkvision. You have Darkvision with a range of", 210, x=130.0),
        line("60 feet.", 240),
    ]
    box, _ = _box(body, 0, len(body))
    assert box["size"] == "Small (about 3-4 feet tall)"
    assert box["speed"] == "30 feet"
    p = read_species(body, 0, len(body))
    assert p.fields["size"] == ["S"] and p.fields["speed"] == 30


def test_multi_type_creature_value():
    body = [
        line("Sprite Traits", 0),
        line("Creature Type: Fey or Humanoid", 30),
        line("Size: Small (about 1-2 feet tall)", 60),
        line("Speed: 30 feet", 90),
        line("As a Sprite, you have these special traits.", 120),
        line("Flutter. You can fly briefly.", 150, x=130.0),
    ]
    assert _box(body, 0, len(body))[0]["type"] == "Fey or Humanoid"
    assert "Creature Type: Fey or Humanoid" in read_species(body, 0, len(body)).text


def test_aasimar_style_small_or_medium_size():
    body = [
        line("Aasimar Traits", 0),
        line("Creature Type: Humanoid", 30),
        line("Size: Medium (about 4-7 feet tall) or Small (about 2-4", 60),
        line("feet tall), chosen when you select this species", 90, x=130.0),
        line("Speed: 30 feet", 120),
        line("As an Aasimar, you have these special traits.", 150),
        line("Celestial Resistance. You have Resistance to Necrotic damage.", 180, x=130.0),
    ]
    p = read_species(body, 0, len(body))
    assert p.fields["size"] == ["S", "M"] and p.name == "Aasimar"


def test_species_ending_in_a_lineage_table_keeps_the_table_and_not_the_next_species():
    body = [
        line("Elf Traits", 0),
        line("Creature Type: Humanoid", 30),
        line("Size: Medium (about 5-6 feet tall)", 60),
        line("Speed: 30 feet", 90),
        line("As an Elf, you have these special traits.", 120),
        line("Trance. You don't need to sleep.", 150, x=130.0),
        line("Elven Lineages", 180),
        line("Drow The range of your Darkvision increases to 120 feet.", 210),
        line("Level 3 Level 5", 240),
        line("GNOME", 0, page=2),
        line("Gnome Traits", 30, page=2),
        line("Creature Type: Humanoid", 60, page=2),
        line("Size: Small (about 3-4 feet tall)", 90, page=2),
        line("Speed: 30 feet", 120, page=2),
        line("As a Gnome, you have these special traits.", 150, page=2),
        line("Gnomish Cunning. You have Advantage on saves.", 180, x=130.0, page=2),
    ]
    blocks = Race2024Layout().find(body, CTX)
    assert [b.start for b in blocks] == [0, 10]
    text = "\n".join(l.text for l in blocks[0].lines)
    assert "Level 3 Level 5" in text and "Drow The range" in text  # pinned: the table stays in the last trait
    assert "GNOME" not in text and "Gnomish Cunning" not in text
    p = read_species(body, blocks[0].start, blocks[0].end)
    assert [e["name"] for e in p.fields["entries"]] == ["Trance"]
    assert "Level 3 Level 5" in p.fields["entries"][0]["entries"][0]


def test_box_without_darkvision_or_speed_still_reads():
    body = [
        line("Human Traits", 0),
        line("Creature Type: Humanoid", 30),
        line("Size: Medium (about 4-7 feet tall)", 60),
        line("As a Human, you have these special traits.", 90),
        line("Resourceful. You gain Heroic Inspiration whenever", 120, x=130.0),
        line("you finish a Long Rest.", 150),
    ]
    p = read_species(body, 0, len(body))
    assert p.fields["darkvision"] is None and "speed" not in p.fields
    assert p.fields["entries"][0]["entries"] == ["You gain Heroic Inspiration whenever you finish a Long Rest."]
    assert not all(c.passed for c in p.checks)  # the missing speed is flagged


def test_last_species_stops_at_its_page_not_the_rest_of_the_book():
    body = [
        line("Orc Traits", 0),
        line("Creature Type: Humanoid", 30),
        line("Size: Medium (about 6-7 feet tall)", 60),
        line("Speed: 30 feet", 90),
        line("As an Orc, you have these special traits.", 120),
        line("Darkvision. You have Darkvision with a range of", 150, x=130.0),
        line("120 feet.", 180),
        line("Alert. You add your Proficiency Bonus to Initiative.", 0, x=130.0, page=5),
    ]
    (blk,) = Race2024Layout().find(body, CTX)
    text = "\n".join(l.text for l in blk.lines)
    assert blk.end == 7 and "Darkvision" in text
    assert "Alert" not in text


def test_the_book_has_no_subraces():
    lines = reading_order(load_ocr_page(FIX / "187.json", 187))
    assert parse_with(layout_for(EntityType.SUBRACE, GameSystem.DND5E_2024), lines, CTX) == []


def test_2014_layout_untouched():
    from bookextractor.layouts.race import Race2014Layout
    assert isinstance(layout_for(EntityType.RACE, GameSystem.DND5E_2014), Race2014Layout)
