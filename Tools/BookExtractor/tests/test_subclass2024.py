import json
from pathlib import Path

import jsonschema

from bookextractor import assemble  # noqa: F401  (registers every type's layout)
from bookextractor.entity_types import EntityType
from bookextractor.layout import reading_order
from bookextractor.layouts import layout_for, parse_with
from bookextractor.layouts.subclass2024 import (Subclass2024Layout, Subclass2024Span, _headings, _listed, _named, _prose, _region_end,
                                                _starts, _title_like, _title_pair, read_subclass)
from bookextractor.model import Line, load_ocr_page
from bookextractor.parsers import ParseContext
from bookextractor.systems import GameSystem

FIX = Path(__file__).parent / "fixtures" / "ocr" / "phb24"
SCHEMAS = Path(__file__).parents[3] / "Schemas" / "canonical"
H = 20.0
WIZARD_PAGES = (163, 164, 165, 166, 167, 171, 172, 173, 174)  # the chapter, its spell list's start, the subclasses


def subclasses(pages=WIZARD_PAGES):
    lines = []
    for n in pages:
        lines += reading_order(load_ocr_page(FIX / f"{n:03d}.json", n))
    return parse_with(layout_for(EntityType.SUBCLASS, GameSystem.DND5E_2024), lines, ParseContext(
        slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024))


def by_name(ps, name):
    return next(p for p in ps if p.name == name)


def line(text, y, x=100.0, page=1, w=300.0, h=H):
    return Line(text=text, box=(x, y, x + w, y + h), height=h, page=page, frags=[])


def block(*rows, y0=0.0, x=100.0, page=1, step=30.0):
    """Lines of the texts one under the other."""
    return [line(t, y0 + k * step, x, page) for k, t in enumerate(rows)]


TITLE = ("Evoker", "Create Explosive Elemental Effects", "Your studies focus on magic that creates powerful")


def test_layout_is_registered_for_2024():
    assert isinstance(layout_for(EntityType.SUBCLASS, GameSystem.DND5E_2024), Subclass2024Layout)
    assert Subclass2024Layout.ART_LABEL == "subclass"
    assert Subclass2024Layout.SUBCLASS_LEVELS_2024["Wizard"] == [3, 6, 10, 14]
    assert Subclass2024Layout.PROSE_MIN_WORDS == 4


def test_evoker():
    ps = subclasses()
    assert [p.name for p in ps] == ["Abjurer", "Diviner", "Evoker", "Illusionist"]
    p = by_name(ps, "Evoker")
    f = p.fields
    assert f["className"] == "Wizard" and f["classSource"] == "XPHB" and f["shortName"] == "Evoker"
    # the first level's features are held by the subclass-named ref; the later ones have their own
    # (the OCR's "OVerchanNeL" is repaired from the book's vocabulary by the assembler, not here)
    assert f["subclassFeatures"] == ["Evoker|Wizard|XPHB|Evoker|XPHB|3", "Sculpt Spells|Wizard|XPHB|Evoker|XPHB|6",
                                     "Empowered Evocation|Wizard|XPHB|Evoker|XPHB|10",
                                     "Overchannel|Wizard|XPHB|Evoker|XPHB|14"]
    assert [e["name"] for e in f["entries"]][:2] == ["Evocation Savant", "Potent Cantrip"]
    assert all(c.passed for c in p.checks)


def test_evoker_text_is_its_own():
    ps = subclasses()
    p = by_name(ps, "Evoker")
    # its title, tagline, introduction and last feature are its text ...
    for own in ("Create Explosive Elemental Effects", "Your studies focus on magic", "Level 14", "increases by 1d12."):
        assert own in p.text, own
    # ... the subclass before and after are not, nor is the class's own text
    assert "Greater Portent" not in p.text and "Learn the Secrets of the Multiverse" not in p.text
    assert "ILLUSIOMIST" not in p.text and "Weave Subtle Spells" not in p.text
    assert "Arcane Recovery" not in p.text
    d = by_name(ps, "Diviner")  # the Diviner's first lines are under the Abjurer's last on the same page
    assert d.text.startswith("DIVINER") and "Level 14: Greater Portent" in d.text and "Evoker" not in d.text


def test_art_label_after_a_subclass_is_not_its_text():
    ps = subclasses()
    # "EVoKeR / SUBCLASS" is the art label at the foot of p173's left column, read just before the Evoker's title:
    # the Diviner (the subclass before it) does not hold it
    assert "EVoKeR" not in by_name(ps, "Diviner").text
    assert "Greater Portent" in by_name(ps, "Diviner").text  # its own text runs on to its last feature


def test_illusionist_name_is_the_one_the_introduction_lists():
    ps = subclasses()
    p = by_name(ps, "Illusionist")  # printed "ILLUSIOMIST" over its title
    assert p.fields["shortName"] == "Illusionist" and p.fields["subclassFeatures"][0].startswith("Illusionist|Wizard")
    assert p.lines[0].text.strip() == "ILLUSIOMIST"
    repair = next(c for c in p.checks if c.name == "name-repaired")
    assert repair.passed and "'ILLUSIOMIST' -> 'Illusionist'" in repair.reason
    assert not any(c.name == "name-repaired" for c in by_name(ps, "Evoker").checks)


def test_subclass_fields_validate_against_the_canonical_schema():
    schema = json.loads((SCHEMAS / "SubclassFields.schema.json").read_text(encoding="utf-8"))
    for p in subclasses():
        jsonschema.validate(p.fields, schema)
        assert set(p.fields) <= set(schema["properties"])


def test_level_heading_not_a_subclass():
    # "Level 3: ..." lines are feature headings, never a title: a feature heading over its text starts no subclass
    rows = block("Level 3: Evocation Savant", "Level 6: Sculpt Spells", "Your studies focus on magic that creates powerful")
    assert not _title_like("LEVEL")
    assert not _title_like("Level 3: Evocation Savant")
    assert not _title_pair(rows, 0, len(rows))
    assert _headings(rows, 0, len(rows))[0][:2] == (0, 3)
    # the same lines under a real title are a subclass
    real = block(*TITLE)
    assert not _title_pair(real, 0, 2)  # (the prose line must be inside the gap before the heading)
    assert _title_pair(real + block("Level 3: Evocation Savant", y0=200), 0, 3)


def test_title_pair_needs_a_tagline_that_is_not_the_art_label():
    rows = block("Evoker", "SUBCLASS", "Your studies focus on magic that creates powerful") + block("x", y0=300)
    assert not _title_pair(rows, 0, 4)  # the art's label
    rows = block("Great Old One", "PATRON SUBCLASS", "Your studies focus on magic that creates powerful") + block("x", y0=300)
    assert not _title_pair(rows, 0, 4)
    rows = block("Druid SubcLAsses", "Evoker", "Your studies focus on magic that creates powerful") + block("x", y0=300)
    assert not _title_pair(rows, 0, 4)  # the heading over a class's subclasses is no name
    rows = block(*TITLE) + block("x", y0=300)
    assert _title_pair(rows, 0, 4)  # the positive: a name, a tagline, prose


def test_title_pair_rejects_table_captions_and_rows():
    rows = block("Life Domain Spells", "Cleric Level Prepared Spells", "3 Aid, Bless, Cure Wounds,") + block("x", y0=300)
    assert not _title_pair(rows, 0, 4)  # the prose line is a table row
    rows = block("Life Domain Spells", "Cleric Level Prepared Spells", "Your studies focus on magic that creates powerful") \
        + block("x", y0=300)
    assert _title_pair(rows, 0, 4)  # the same title lines over prose are a title
    assert not _prose("3 Aid, Bless, Cure Wounds,")
    assert _prose("Your studies focus on magic that creates powerful")
    assert not _prose("Your studies") and not _prose("Level 3: Your studies focus on magic")


def test_title_pair_rejects_a_caption_set_beside_the_art():
    # a caption far right of the column it floats over: name and prose are not in one column
    cap = [line("ALLY AND THE ONSLAUGHT OF A", 0, x=1000.0), line("BLACK DRAGON", 30, x=1000.0),
           line("Maneuvers. You learn three maneuvers of your", 60, x=900.0), line("x", 300)]
    assert not _title_pair(cap, 0, 4)
    aligned = [line("ALLY AND THE ONSLAUGHT OF A", 0, x=905.0), cap[1], cap[2], cap[3]]
    cap[1] = line("BLACK DRAGON", 30, x=905.0)
    assert _title_pair([aligned[0], cap[1], cap[2], cap[3]], 0, 4)


def test_title_with_a_stray_dot_is_a_title_but_a_sentence_is_not():
    assert _title_like("PATH OF . WILD HEART")  # the OCR's stray dot
    assert not _title_like("Barbarians who follow the Path of the Wild Heart.")
    assert not _title_like("A title, with a comma")
    assert not _title_like("Level 3 Spells")  # a digit
    assert _title_like("Channel Rage into Violent Fury")
    assert not _title_like("Barbarians who walk the Path of the Berserker direct their Rage")  # too many words


def test_vertical_lines_are_no_title():
    rows = block(*TITLE) + block("x", y0=300)
    rows[0] = Line(text="Evoker", box=(100.0, 0.0, 120.0, 200.0), height=H, page=1, frags=[])  # taller than wide
    assert not _title_pair(rows, 0, 4)


def test_title_block_in_a_gap_needs_the_level_not_to_rise():
    # a subclass's title between a level 14 feature and the next level 3 feature opens a subclass ...
    rows = block("Level 14: Overchannel", "text goes on and on for a while", y0=0) + block(*TITLE, y0=100) \
        + block("Level 3: Evocation Savant", y0=300)
    heads = _headings(rows, 0, len(rows))
    assert _starts(rows, 0, heads) == [2]
    # ... but the same lines between a level 3 and a level 6 feature are two short lines in a feature's text
    rows = block("Level 3: Savant", "text goes on and on for a while", y0=0) + block(*TITLE, y0=100) \
        + block("Level 6: Sculpt Spells", y0=300)
    assert _starts(rows, 0, _headings(rows, 0, len(rows))) == []


def test_first_title_in_a_gap_is_the_subclass_not_its_introduction():
    # the introduction's own first line is short too ("Create ..." over "Your studies ..."): the first block is the title
    rows = block(*TITLE, "elemental effects such as bitter cold, searing flame,", y0=0) + block("Level 3: Savant", y0=200)
    assert _starts(rows, 0, _headings(rows, 0, len(rows))) == [0]


def test_heading_level_read_from_the_misread_name():
    rows = block("Leve: 7: Beguiling Twist", "Level 14: Overchannel", "Level s: Dragon Companion")
    got = _headings(rows, 0, len(rows))
    assert got[0] == (0, 7, "Beguiling Twist")  # "Leve: 7:" prints the level after the colon
    assert got[1][1] == 14


def test_listed_names_and_the_name_they_repair():
    lines = block("A Wizard subclass is a specialization that grants", "you features. This section presents the Abjurer,",
                  "Diviner, Evoker, and Illusion-", "ist subclasses.", y0=0)
    assert _listed(lines, 0, len(lines)) == ["Abjurer", "Diviner", "Evoker", "Illusionist"]
    # a spellcaster's spell list also "presents the" a list: it is not the subclasses'
    spell = block("This section presents the Wizard spell list. The spells", "are organized by spell level.", y0=0) + lines
    assert _listed(spell, 0, len(spell)) == ["Abjurer", "Diviner", "Evoker", "Illusionist"]
    taken: set[str] = set()
    name, check = _named("ILLUSIOMIST", ["Abjurer", "Illusionist"], taken)
    assert name == "Illusionist" and check and check.passed and taken == {"Illusionist"}
    name, check = _named("PATH OF . WILD HEART", ["Path of the Wild Heart", "Path of the Zealot"], set())
    assert name == "Path of the Wild Heart" and check
    name, check = _named("Evoker", ["Evoker"], set())
    assert name == "Evoker" and check is None  # read right: nothing repaired
    name, check = _named("Evoker", ["Abjurer"], set())
    assert name == "Evoker" and check is None  # no listed name close enough: the title stays
    # a listed name is used once
    taken = {"Evoker"}
    assert _named("Evoker", ["Evoker"], taken)[1] is None and taken == {"Evoker"}


def test_last_class_region_ends_with_its_last_feature_page():
    rows = block("Level 3: Savant", "text", page=5, y0=0) + block("art caption", "more", page=6, y0=0)
    assert _region_end(rows, 0, len(rows), last_class=True) == 2  # the page after the last heading's is not read
    assert _region_end(rows, 0, len(rows), last_class=False) == 4


def test_read_subclass_entries_skip_captions_and_sideways_text_but_keep_the_feature_text():
    ctx = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)
    L = [line("Evoker", 0), line("Create Explosive Elemental Effects", 30),
         line("Your studies focus on magic that creates powerful", 60),
         line("Level 3: Evocation Savant", 120), line("Choose two Wizard spells from the Evocation", 150),
         line("A WIZARD HURLS A FIREBALL AT THE ENEMY LINES", 180),
         Line(text="Art credit sideways", box=(900.0, 0.0, 920.0, 300.0), height=H, page=1, frags=[]),
         line("school and add them to your spellbook for free.", 210),
         line("Level 3: Potent Cantrip", 270), line("Your damaging cantrips affect even creatures.", 300),
         line("Level 6: Sculpt Spells", 360), line("You can create pockets of relative safety.", 390),
         line("Level 10: Empowered Evocation", 420), line("Whenever you cast a Wizard spell from the school.", 450),
         line("Level 14: Overchannel", 510), line("You can increase the power of your spells.", 540)]
    heads = _headings(L, 0, len(L))
    p = read_subclass(Subclass2024Span(L, 0, len(L), "Evoker", "Wizard", heads), ctx)
    savant = p.fields["entries"][0]["entries"][0]
    assert "Choose two Wizard spells" in savant and "school and add them to your spellbook" in savant
    assert "FIREBALL" not in savant and "Art credit" not in savant  # a caption in capitals, an art credit
    assert [r.split("|")[-1] for r in p.fields["subclassFeatures"]] == ["3", "6", "10", "14"]
    assert p.fields["subclassFeatures"][0] == "Evoker|Wizard|XPHB|Evoker|XPHB|3"
    assert all(c.passed for c in p.checks)


def test_a_later_feature_at_the_first_level_after_a_higher_one_is_its_own_ref():
    ctx = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)
    L = [line("Evoker", 0), line("Level 3: Evocation Savant", 60), line("text of the savant feature", 90),
         line("Level 6: Sculpt Spells", 150), line("text of the sculpt feature", 180),
         line("Level 3: Potent Cantrip", 240), line("text of the cantrip feature", 270)]
    p = read_subclass(Subclass2024Span(L, 0, len(L), "Evoker", "Wizard", _headings(L, 0, len(L))), ctx)
    assert p.fields["subclassFeatures"] == ["Evoker|Wizard|XPHB|Evoker|XPHB|3", "Sculpt Spells|Wizard|XPHB|Evoker|XPHB|6",
                                            "Potent Cantrip|Wizard|XPHB|Evoker|XPHB|3"]
    levels = [c for c in p.checks if c.name == "feature-levels-match-class"][0]
    assert not levels.passed  # (the levels go backwards: two subclasses read as one)


def test_a_feature_heading_with_a_lost_level_takes_the_one_before_it():
    ctx = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)
    L = [line("Gloom Stalker", 0), line("Level 3: Dread Ambusher", 60), line("text of the dread feature", 90),
         line("Level: Umbral Sight", 150), line("text of the umbral feature", 180),
         line("Level 7: Iron Mind", 240), line("text of the iron feature", 270)]
    heads = _headings(L, 0, len(L))
    assert heads[1][1] is None
    p = read_subclass(Subclass2024Span(L, 0, len(L), "Gloom Stalker", "Ranger", heads), ctx)
    assert [r.split("|")[-1] for r in p.fields["subclassFeatures"]] == ["3", "7"]  # (no "0" level, no guess)


def test_title_lines_with_punctuation_or_digits_are_not_titles():
    assert _title_like("Create Explosive Elemental Effects")
    assert not _title_like("Create Explosive, Elemental Effects")  # a comma
    assert not _title_like("Create Explosive Elemental Effects.")  # a sentence end
    assert not _title_like("Create Explosive: Elemental Effects")  # a colon
    assert not _title_like("Create Explosive Elemental 3 Effects")  # a digit


def test_title_pair_geometry():
    prose = "Your studies focus on magic that creates powerful"
    ok = [line("Evoker", 0), line("Create Explosive Elemental Effects", 30), line(prose, 60), line("x", 300)]
    assert _title_pair(ok, 0, 4)
    far_right = [ok[0], line("Create Explosive Elemental Effects", 30, x=300.0), ok[2], ok[3]]
    assert not _title_pair(far_right, 0, 4)  # the tagline is not under the name
    far_below = [ok[0], line("Create Explosive Elemental Effects", 200), line(prose, 230), ok[3]]
    assert not _title_pair(far_below, 0, 4)  # more than a few lines below it
    other_page = [ok[0], line("Create Explosive Elemental Effects", 30, page=2), line(prose, 60, page=2), ok[3]]
    assert not _title_pair(other_page, 0, 4)  # over the page break


def test_the_first_title_block_of_a_gap_wins_over_a_later_one_made_of_its_introduction():
    # an introduction whose first lines are themselves title-like ("Heart of the Wild and the Soul") would make a
    # second block; the subclass starts at the first
    rows = block("Evoker", "Create Explosive Elemental Effects", "Heart of the Wild and the Soul",
                 "wild thing that moves among the trees and the stones", y0=0) + block("Level 3: Savant", y0=200)
    assert _title_pair(rows, 0, 4) and _title_pair(rows, 1, 4)
    assert _starts(rows, 0, _headings(rows, 0, len(rows))) == [0]


def test_sideways_lines_are_not_read_as_headings_or_listed_names():
    rows = block("Level 3: Savant") + [Line(text="Level 6: Credit Line", box=(900.0, 0.0, 920.0, 300.0), height=H,
                                              page=1, frags=[])]
    assert [h[2] for h in _headings(rows, 0, len(rows))] == ["Savant"]
    lines = block("A Wizard subclass. This section presents the Abjurer,", "Diviner, Evoker, and Illusionist subclasses.")
    lines.insert(1, Line(text="Photo Credit Someone", box=(900.0, 0.0, 920.0, 300.0), height=H, page=1, frags=[]))
    assert _listed(lines, 0, len(lines)) == ["Abjurer", "Diviner", "Evoker", "Illusionist"]


def _read(heading_texts, cls="Ranger"):
    ctx = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)
    L = [line("Gloom Stalker", 0)]
    for k, t in enumerate(heading_texts):
        L += [line(t, 60 + k * 60), line(f"text of feature number {k} goes on", 90 + k * 60)]
    return read_subclass(Subclass2024Span(L, 0, len(L), "Gloom Stalker", cls, _headings(L, 0, len(L))), ctx)


def _level_check(p):
    return next(c for c in p.checks if c.name == "feature-level-read")


def test_a_level_read_through_the_digit_table_fails_the_level_check_and_names_the_feature():
    p = _read(["Level 3: Dread Ambusher", "Level s: Umbral Sight", "Level 7: Iron Mind"])
    assert [h[1] for h in _headings(p.lines, 0, len(p.lines))] == [3, 5, 7]  # "s" is read as 5, as the table says
    c = _level_check(p)
    assert not c.passed and "'Umbral Sight'" in c.reason and "OCR digit table" in c.reason
    assert "Dread Ambusher" not in c.reason and "Iron Mind" not in c.reason  # the cleanly read ones are not named
    assert "Umbral Sight|Ranger|XPHB|Gloom Stalker|XPHB|5" in p.fields["subclassFeatures"]  # the ref keeps the level


def test_cleanly_read_levels_pass_the_level_check():
    p = _read(["Level 3: Dread Ambusher", "Leve: 7: Iron Mind", "Level 11: Stalker's Flurry"])
    assert _level_check(p).passed and _level_check(p).reason == ""


def test_a_carried_level_that_repeats_an_existing_one_still_fails_the_level_check():
    p = _read(["Level 3: Dread Ambusher", "Level: Umbral Sight", "Level 7: Iron Mind"])
    # the lost level is carried as 3: it repeats the first level, so no ref and no levels check shows it ...
    assert [r.split("|")[-1] for r in p.fields["subclassFeatures"]] == ["3", "7"]
    # ... but the level check does
    c = _level_check(p)
    assert not c.passed and "'Umbral Sight'" in c.reason and "missing" in c.reason and "ref level 3" in c.reason


def test_a_lost_first_level_never_yields_a_zero_level():
    p = _read(["Level: Dread Ambusher", "Level 7: Iron Mind"])
    refs = p.fields["subclassFeatures"]
    assert not any(r.endswith("|0") for r in refs)
    assert refs == ["Gloom Stalker|Ranger|XPHB|Gloom Stalker|XPHB|7"]  # (the lost feature gets no ref of its own)
    c = _level_check(p)
    assert not c.passed and "'Dread Ambusher'" in c.reason and "ref level none" in c.reason
    p = _read(["Level: Dread Ambusher", "Level: Iron Mind"])  # no level read at all: no ref, still schema-valid
    assert p.fields["subclassFeatures"] == [] and not _level_check(p).passed
    jsonschema.validate(p.fields, json.loads((SCHEMAS / "SubclassFields.schema.json").read_text(encoding="utf-8")))


def test_name_repaired_check_records_the_printed_text():
    _, check = _named("ILLUSIOMIST", ["Illusionist"], set())
    assert "'ILLUSIOMIST' -> 'Illusionist'" in check.reason


def test_a_title_close_to_two_listed_names_takes_the_closer_then_the_first_listed():
    # the closer wins whatever the listed order
    assert _named("Oath of Glry", ["Oath of Gloom", "Oath of Glory"], set())[0] == "Oath of Glory"
    assert _named("Oath of Glry", ["Oath of Glory", "Oath of Gloom"], set())[0] == "Oath of Glory"
    # an exact tie goes to the first listed, and the name taken is not offered to the next title
    taken: set[str] = set()
    assert _named("Circle of the Se", ["Circle of the Sea", "Circle of the Sew"], taken)[0] == "Circle of the Sea"
    assert _named("Circle of the Se", ["Circle of the Sea", "Circle of the Sew"], taken)[0] == "Circle of the Sew"
