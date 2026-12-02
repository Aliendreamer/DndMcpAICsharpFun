from pathlib import Path

from bookextractor import assemble  # noqa: F401  (registers every type's layout)
from bookextractor.entity_types import EntityType
from bookextractor.layout import reading_order
from bookextractor.layouts import layout_for, parse_with
from bookextractor.layouts.race2024 import Race2024Layout, Subrace2024Layout, read_species
from bookextractor.model import Line, load_ocr_page
from bookextractor.parsers import ParseContext
from bookextractor.systems import GameSystem

FIX = Path(__file__).parent / "fixtures" / "ocr" / "phb24"
CTX = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)
H = 20.0


def species(*ns):
    lines = []
    for n in ns:
        lines += reading_order(load_ocr_page(FIX / f"{n:03d}.json", n))
    return parse_with(layout_for(EntityType.RACE, GameSystem.DND5E_2024), lines, CTX)


def line(text, y, x=100.0, page=1):
    return Line(text=text, box=(x, y, x + 400.0, y + H), height=H, page=page, frags=[])


def test_layout_is_registered_for_2024():
    assert isinstance(layout_for(EntityType.RACE, GameSystem.DND5E_2024), Race2024Layout)
    assert isinstance(layout_for(EntityType.SUBRACE, GameSystem.DND5E_2024), Subrace2024Layout)
    assert Race2024Layout.CREATURE_TYPE.match("Creature Type: Humanoid")


def test_dwarf():
    (p,) = species(187)
    assert p.name == "Dwarf" and p.type == EntityType.RACE
    f = p.fields
    assert f["creatureTypes"] == ["humanoid"] and f["size"] == ["M"] and f["speed"] == 30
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
    p = read_species(body, 0, len(body))
    assert p.fields["size"] == ["S", "M"] and p.fields["speed"] == 30 and p.fields["darkvision"] == 60
    assert p.fields["creatureTypes"] == ["humanoid"]
    assert [e["name"] for e in p.fields["entries"]] == ["Darkvision"]
    assert "original dwarves" not in str(p.fields["entries"])  # the description is no trait text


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
