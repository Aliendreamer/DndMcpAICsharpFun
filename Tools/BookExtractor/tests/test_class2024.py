import json
from pathlib import Path

import jsonschema

from bookextractor import assemble  # noqa: F401  (registers every type's layout)
from bookextractor.entity_types import EntityType
from bookextractor.layout import reading_order
from bookextractor.layouts import layout_for, parse_with
from bookextractor.layouts.class2024 import (Class2024Layout, _caption, _label_of, _names, _numeric,
                                             _repeats, _skills, _subheading, _weapons, features_table, read_traits)
from bookextractor.model import Line, load_ocr_page
from bookextractor.parsers import ParseContext
from bookextractor.systems import GameSystem

FIX = Path(__file__).parent / "fixtures" / "ocr" / "phb24"
SCHEMAS = Path(__file__).parents[3] / "Schemas" / "canonical"
CTX = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)
H = 20.0
VALUE_X = 400.0  # the traits table's value column, well right of its labels


def classes(*ns):
    lines = []
    for n in ns:
        lines += reading_order(load_ocr_page(FIX / f"{n:03d}.json", n))
    return parse_with(layout_for(EntityType.CLASS, GameSystem.DND5E_2024), lines, ParseContext(
        slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024))


def wizard():
    (p,) = classes(163, 164, 165, 166)
    return p


def line(text, y, x=100.0, page=1):
    return Line(text=text, box=(x, y, x + 300.0, y + H), height=H, page=page, frags=[])


def entry(p, name):
    return next(e for e in p.fields["entries"] if e["name"] == name)


def test_layout_is_registered_for_2024():
    assert isinstance(layout_for(EntityType.CLASS, GameSystem.DND5E_2024), Class2024Layout)
    assert Class2024Layout.HIT_POINT_DIE == "Hit Point Die"
    assert Class2024Layout.HIT_DIE_LINE.match("Hit Point Die D6 per Wizard level")
    assert Class2024Layout.SUBCLASS_FEATURE == "Subclass Feature"


def test_wizard_core_traits():
    p = wizard()
    f = p.fields
    assert p.name == "Wizard" and p.type == EntityType.CLASS
    assert f["hd"] == {"number": 1, "faces": 6}
    assert f["proficiency"] == ["int", "wis"]
    assert "primaryAbility" not in f  # the printed line stays in the text: ClassFields has no key for it
    assert "Primary Ability" in p.text and "Intelligence" in p.text
    sp = f["startingProficiencies"]
    assert sp["weapons"] == ["simple"] and "armor" not in sp and "tools" not in sp
    # the wrapped "Insight, Investigation, Medi-" / "cine, Nature, or Religion" lines are in the skill list
    assert sp["skills"] == [{"choose": {"count": 2, "from": ["arcana", "history", "insight", "investigation",
                                                            "medicine", "nature", "religion"]}}]
    eq = f["startingEquipment"][0]["entries"][0]
    assert eq.endswith("Scholar's Pack, and 5 GP; or (B) 55 GP") and eq.startswith("Choose A or B")
    # the description beside the table is not part of any value
    assert "DEFINED" not in eq and "exhaustive" not in eq
    assert f["multiclassing"] is None and f["subclassTitle"] == "Wizard Subclass"


def test_class_fields_validate_against_the_canonical_schema():
    schema = json.loads((SCHEMAS / "ClassFields.schema.json").read_text(encoding="utf-8"))
    p = wizard()
    jsonschema.validate(p.fields, schema)
    assert p.fields["startingEquipment"] and isinstance(p.fields["startingEquipment"][0], dict)  # an array of objects
    assert set(p.fields) <= set(schema["properties"])


def test_wizard_features_have_levels():
    refs = wizard().fields["classFeatures"]
    plain = [r for r in refs if isinstance(r, str)]
    assert "Spellcasting|Wizard|XPHB|1" in plain and "Ritual Adept|Wizard|XPHB|1" in plain
    assert "Arcane Recovery|Wizard|XPHB|1" in plain  # the wrapped second line of the level 1 cell
    assert "Scholar|Wizard|XPHB|2" in plain and "Memorize Spell|Wizard|XPHB|5" in plain
    assert "Spell Mastery|Wizard|XPHB|18" in plain and "Signature Spells|Wizard|XPHB|20" in plain
    assert {"classFeature": "Wizard Subclass|Wizard|XPHB|3", "gainSubclassFeature": True} in refs
    assert [r for r in plain if r.startswith("Ability Score Improvement")] == \
        [f"Ability Score Improvement|Wizard|XPHB|{n}" for n in (4, 8, 12, 16)]
    assert [r["classFeature"] for r in refs if isinstance(r, dict)][1:] == \
        [f"Subclass Feature|Wizard|XPHB|{n}" for n in (6, 10, 14)]


def test_wizard_entries_skip_the_tables_and_stay_in_their_feature():
    p = wizard()
    names = [e["name"] for e in p.fields["entries"]]
    assert names == ["Spellcasting", "Ritual Adept", "Arcane Recovery", "Scholar", "Wizard Subclass",
                     "Ability Score Improvement", "Memorize Spell", "Spell Mastery", "Epic Boon", "Signature Spells"]
    spell = " ".join(entry(p, "Spellcasting")["entries"])
    assert "Spellcasting Focus" in spell and "Prepared Spells of Level 1+" in spell  # the page 165 continuation
    assert "Prepared Spell Slots" not in spell and "5 25 4 3" not in spell and "Level Bonus" not in spell
    assert entry(p, "Ritual Adept")["entries"][0].startswith("You can cast any spell as a Ritual")
    scholar = " ".join(entry(p, "Scholar")["entries"])
    assert "You have Expertise in the chosen skill." in scholar
    assert "Expanding" not in scholar and "Copying" not in scholar  # the spellbook sidebar is no feature text
    assert all(e["entries"] for e in p.fields["entries"])


def test_read_traits_skips_the_other_columns_lines():
    L = [line("Hit Point Die D6 per Wizard level", 0),
         line("Skill Proficiencies Choose 2: Arcana, History,", 30),
         line("WIZARDS ARE DEFINED BY THEIR", 50, x=130.0),  # the description column, between the wrapped lines
         line("Insight, Investigation, Medi-", 60, x=VALUE_X),
         line("exhaustive study of magic's inner work-", 80, x=130.0),
         line("cine, Nature, or Religion", 100, x=VALUE_X),
         line("Weapon Proficiencies Simple weapons", 130),
         line("This is a paragraph in the other column", 600, x=VALUE_X)]
    traits = read_traits(L, 0, len(L))
    assert traits["Skill Proficiencies"] == "Choose 2: Arcana, History, Insight, Investigation, Medicine, Nature, or Religion"
    assert traits["Weapon Proficiencies"] == "Simple weapons"
    assert "paragraph" not in " ".join(traits.values()) and "WIZARDS" not in " ".join(traits.values())


def test_read_traits_labels_start_at_the_tables_left_edge():
    L = [line("Hit Point Die D6 per Wizard level", 0),
         line("Armor Training None", 30),
         line("Starting Equipment of the order, as the label reads", 60, x=700.0)]  # a wrapped value, not a label
    traits = read_traits(L, 0, len(L))
    assert traits["Armor Training"].startswith("None Starting Equipment of the order")
    assert "Starting Equipment" not in traits


def test_label_of_needs_the_label_and_a_word_boundary():
    assert _label_of("Tool Proficiencies Herbalism Kit") == ("Tool Proficiencies", "Herbalism Kit")
    assert _label_of("Proficiencies") is None  # the table's sub-header is not the tool label
    assert _label_of("Hit Point Die D8 per Druid level") == ("Hit Point Die", "D8 per Druid level")
    assert _label_of("Saving Throws are rolled") is None


def test_value_readers():
    assert _weapons("Simple weapons and Martial weapons that have the Light property") == \
        ["simple", "martial weapons that have the light property"]
    assert _weapons("Simple and Martial weapons") == ["simple", "martial"]
    assert _weapons("Simple weapons (see chapter 6)") == ["simple"]
    assert _skills("Choose any 3 skills (see chapter 1)") == [{"any": 3}]
    assert _skills("Choose 3: Arcana, Nature, or Religion") == [{"choose": {"from": ["arcana", "nature", "religion"],
                                                                         "count": 3}}]


def test_names_drop_the_values_of_the_columns_beside_the_features():
    assert _names("Bardic Inspiration, D6 Spellcasting") == ["Bardic Inspiration", "Spellcasting"]
    assert _names("Ability Score 4 Improvement") == ["Ability Score Improvement"]
    assert _names("Mystic Arcanum (level 6 spell)") == ["Mystic Arcanum (level 6 spell)"]
    assert _names("-") == [] and _names("Subclass feature 3") == ["Subclass feature"]


def test_features_table_joins_wrapped_features_and_repairs_levels():
    L = [line("Wizard Features", 0),
         line("Level Bonus Class Features", 20),
         line("1 +2 Spellcasting, Ritual Adept,", 40),
         line("Arcane Recovery", 60, x=400.0),
         line("+2 Scholar", 80),  # the level lost
         line("1 +3 Subclass feature", 100),  # a garbled ordinal that does not follow the row above (level 3)
         line("5 E+ Extra Attack", 120),  # the bonus read as "E+"
         line("Plain prose that ends the table, in the column.", 140, x=100.0)]
    rows, table = features_table(L, 0, len(L), "Wizard")
    assert rows == [(1, ["Spellcasting", "Ritual Adept", "Arcane Recovery"]), (2, ["Scholar"]),
                    (3, ["Subclass feature"]), (5, ["Extra Attack"])]
    assert table == set(range(0, 7))  # the prose line is not a table line
    # a wrapped line right of its row joins the row; one at the row's own left edge is prose and ends the table
    rows, _ = features_table([line("Level Bonus Class Features", 0), line("1 +2 Rage", 20),
                              line("Danger Sense", 40, x=100.0)], 0, 3, "Wizard")
    assert rows == [(1, ["Rage"])]


def test_numeric_tables_are_recognised():
    assert _numeric("5 17 4 3 3 2") and _numeric("1d6 2 +10 ft.") and _numeric("5 23 4 3 3 3 3 ] 1 1")
    assert not _numeric("You regain all expended slots when you finish a") and not _numeric("Level 2: Scholar")
    assert not _numeric("3 4")  # two tokens are no row


def test_subheading_and_caption():
    L = [line("You can regain some energy by studying.", 0), line("Eldritch Invocation Options", 60),
         line("Prepared Spells of Level 1+", 80), line("Expanding and Replacing", 20, page=2)]
    assert _subheading(L, 1)  # a gap above it
    assert not _subheading(L, 2)  # no gap
    assert _subheading(L, 3)  # the top of a page
    assert not _subheading([line("Sentence ends here.", 0), line("A Short Title.", 60)], 1)
    assert _caption("A BARD SHAPES INSPIRATION AND IMAGINATION INTO MAGIC.")
    assert not _caption("You can cast Mage Armor on yourself.") and not _caption("THE END")


def test_repeats_come_from_the_improvement_text():
    refs = ["Ability Score Improvement|Wizard|XPHB|4"]
    entries = [{"name": "Ability Score Improvement",
                "entries": ["You gain this feature again at Wizard levels 8, 12, and 16."]}]
    got = _repeats(refs, entries, "Wizard", "XPHB")
    assert [r.rsplit("|", 1)[1] for r in got] == ["4", "8", "12", "16"]
    assert _repeats(got, entries, "Wizard", "XPHB") == got  # the levels a table row listed are not added twice


def synthetic_chapter(end_lines):
    """A one-page chapter: the traits table, the features table, one feature, then `end_lines`."""
    L = [line("Core Cleric Traits", 0, page=5), line("Primary Ability Wisdom", 30, page=5),
         line("Hit Point Die D8 per Cleric level", 60, page=5),
         line("Saving Throw Wisdom and Charisma", 90, page=5),
         line("Cleric Features", 140, page=6), line("Level Bonus Class Features", 160, page=6),
         line("1 +2 Spellcasting, Divine Order", 180, page=6), line("2 +2 Channel Divinity", 200, page=6),
         line("Level 1: Spellcasting", 240, page=6), line("You cast spells by prayer.", 260, page=6),
         line("Level 2: Channel Divinity", 300, page=6), line("You channel divine energy here.", 320, page=6)]
    return L + end_lines


def cleric(end_lines):
    return parse_with(layout_for(EntityType.CLASS, GameSystem.DND5E_2024), synthetic_chapter(end_lines),
                      ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024))[0]


def test_the_chapter_ends_at_the_spell_list_or_the_subclasses():
    for marker in ("CLERIC SPELL LIST", "Cleric Subclasses"):
        p = cleric([line(marker, 360, page=6), line("Bless Enchantment", 380, page=6)])
        text = " ".join(entry(p, "Channel Divinity")["entries"])
        assert text == "You channel divine energy here."  # its own text
        assert "Bless" not in p.text and marker not in p.text
    p = cleric([line("Path of Life", 360, page=7), line("SUBCLASS", 380, page=7),
                line("A Cleric subclass is a specialization that grants", 400, page=7),
                line("you features at certain levels.", 420, page=7)])
    assert "Path of Life" not in p.text and "specialization" not in p.text  # the art labels above the intro go too
    assert "You channel divine energy here." in p.text


def test_a_column_the_ocr_read_as_one_line_is_not_feature_text():
    p = cleric([line("2d6 3d6 3d6 4d6 4d6 5d6 5d6 6d6", 340, x=200.0)])
    assert entry(p, "Channel Divinity")["entries"] == ["You channel divine energy here."]


def test_a_sub_section_heading_ends_the_feature_above_it():
    p = cleric([line("Eldritch Invocation Options", 360, page=6), line("Agonizing Blast adds your modifier.", 380, page=6)])
    assert entry(p, "Channel Divinity")["entries"] == ["You channel divine energy here."]
    assert "Eldritch Invocation Options" in p.text  # still the chapter's own text, just no feature's


def test_each_chapter_ends_before_the_next_chapters_art_page():
    rogue = [line("ROGUE", 0, page=8), line("A Dexterous Expert", 40, page=8),
             line("Primary Ability Dexterity", 0, page=9), line("Hit Point Die D8 per Rogue level", 30, page=9),
             line("Saving Throw Dexterity and Intelligence", 60, page=9)]
    first, second = parse_with(layout_for(EntityType.CLASS, GameSystem.DND5E_2024), synthetic_chapter(rogue),
                               ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024))
    assert (first.name, second.name) == ("Cleric", "Rogue")
    assert "You channel divine energy here." in first.text and "ROGUE" not in first.text
    assert second.fields["proficiency"] == ["dex", "int"] and "Dexterous" not in second.text  # the art page is no part


def test_a_heading_with_a_lost_level_still_opens_its_feature():
    p = cleric([line("L. aL3: CHANNEL DIVINITY", 340, page=6), line("Turn Undead is part of it.", 360, page=6)])
    assert [e["name"] for e in p.fields["entries"]] == ["Spellcasting", "Channel Divinity", "Channel Divinity"]
    assert p.fields["entries"][2]["entries"] == ["Turn Undead is part of it."]
    assert "L. aL3" not in " ".join(p.fields["entries"][1]["entries"])


def test_a_heading_the_table_does_not_list_adds_its_own_feature():
    p = cleric([line("Level 3: Wild Magic", 340, page=6), line("Surges happen.", 360, page=6)])
    assert "Wild Magic|Cleric|XPHB|3" in p.fields["classFeatures"]
    assert entry(p, "Wild Magic")["entries"] == ["Surges happen."]


def test_checks_report_a_class_without_its_tables():
    p = cleric([])
    assert [c.passed for c in p.checks] == [True, False]  # two rows of the features table are no twenty
    assert "2 rows" in p.checks[1].reason
