import json
from pathlib import Path

import jsonschema

from bookextractor import assemble  # noqa: F401  (registers every type's layout)
from bookextractor.entity_types import EntityType
from bookextractor.layout import reading_order
from bookextractor.layouts import layout_for, parse_with
from bookextractor.layouts.feat2024 import Feat2024Layout, _category, _prerequisite_text, category_code
from bookextractor.model import Line, load_ocr_page
from bookextractor.parsers import ParseContext
from bookextractor.parsers.feat import parse_prerequisite
from bookextractor.systems import GameSystem

FIX = Path(__file__).parent / "fixtures" / "ocr" / "phb24"
SCHEMAS = Path(__file__).parents[3] / "Schemas" / "canonical"
CTX = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)


def feats(*ns):
    lines = []
    for n in ns:
        lines += reading_order(load_ocr_page(FIX / f"{n:03d}.json", n))
    return parse_with(layout_for(EntityType.FEAT, GameSystem.DND5E_2024), lines, CTX)


def get(name, *ns):
    return next(p for p in feats(*ns) if p.name == name)


def test_feat_fields_validate_against_the_canonical_schema():
    schema = json.loads((SCHEMAS / "FeatFields.schema.json").read_text(encoding="utf-8"))
    got = feats(199, 200)
    assert {"Alert", "Lucky", "Skilled"} <= {p.name for p in got}
    for p in got:
        jsonschema.validate(p.fields, schema)


def test_layout_is_registered_for_2024():
    assert isinstance(layout_for(EntityType.FEAT, GameSystem.DND5E_2024), Feat2024Layout)
    assert Feat2024Layout.CATEGORIES == ("Origin Feat", "General Feat", "Fighting Style Feat", "Epic Boon Feat")


def test_alert():
    p = get("Alert", 199)
    assert "category" not in p.fields and p.text.splitlines()[1] == "Origin Feat"
    names = [e["name"] for e in p.fields["entries"]]
    assert names == ["Initiative Proficiency", "Initiative Swap"]
    assert "Proficiency Bonus to the roll" in p.fields["entries"][0]["entries"][0]
    assert "Initiative of one willing ally" in p.fields["entries"][1]["entries"][0]
    assert "prerequisite" not in p.fields
    assert "Tool Proficiency" not in p.text and "Artisan" not in p.text


def test_bounds_each_feat_and_stops_at_the_table():
    crafter = get("Crafter", 199, 200)
    assert "Fast Crafting" in crafter.text and "Rest, at which point the item falls apart" in crafter.text
    assert "Carpenter" not in crafter.text and "Battle Medic" not in crafter.text
    healer = get("Healer", 199, 200)
    assert "Battle Medic" in healer.text and "Luck Points" not in healer.text


def test_page_200_feats_of_both_columns():
    got = {p.name: p for p in feats(200)}
    assert list(got) == ["Healer", "Lucky", "Magic Initiate", "Musician", "Savage Attacker", "Skilled"]
    assert [e["name"] for e in got["Lucky"].fields["entries"]] == ["Luck Points", "Advantage", "Disadvantage"]
    assert "Level 1 Spell" in got["Magic Initiate"].text and "Instrument Training" not in got["Magic Initiate"].text
    assert "Instrument Training" in got["Musician"].text and "damaging" not in got["Musician"].text
    assert "damaging" in got["Savage Attacker"].text and "three skills" not in got["Savage Attacker"].text


def test_unnamed_benefit_is_plain_prose():
    assert get("Savage Attacker", 200).fields["entries"] == [
        "You've trained to deal particularly damaging strikes. Once per turn when you hit a target with a weapon, "
        "you can roll the weapon's damage dice twice and use either roll against the target."]


def test_feat_index_table_is_not_feats():
    names = [p.name for p in feats(199)]
    assert names == ["Alert", "Crafter"]
    assert "Lucky" not in names and "Tough" not in names


def test_general_feat_prerequisite():
    assert _category("General Feat (Prerequisite: Level 4+)") == ("General Feat", "Level 4+")
    assert _category("Origin Feat") == ("Origin Feat", None)
    assert _category("Fighting Style Feat (Prerequisite: Fighting Style Feature)") == \
        ("Fighting Style Feat", "Fighting Style Feature")
    assert _category("Lucky Origin") is None
    assert [category_code(c) for c in Feat2024Layout.CATEGORIES] == ["O", "G", "FS", "EB"]
    assert parse_prerequisite(_prerequisite_text("Level 4+"))[0] == [{"level": 4}]
    assert parse_prerequisite(_prerequisite_text("Level 4+, Strength or Dexterity 13+"))[0] == \
        [{"level": 4, "ability": [{"str": 13}, {"dex": 13}]}]


def test_category_line_without_parenthesis_and_name_ocr_noise():
    assert _category("General Feat Prerequisite: Level4+, Intelligenc)") == \
        ("General Feat", "Level4+, Intelligenc")
    assert _category("Origin Feats") is None
    assert Feat2024Layout.NAME_BANG.sub("I", "Boon of !rresistible Offense") == "Boon of Irresistible Offense"
