import json
from pathlib import Path

import jsonschema

from bookextractor import assemble  # noqa: F401  (registers every type's layout)
from bookextractor.entity_types import EntityType
from bookextractor.layout import reading_order
from bookextractor.layouts import layout_for, parse_with
from bookextractor.layouts.monster2024 import Monster2024Layout, _consistent_abilities, _is_row, ability_table
from bookextractor.model import load_ocr_page
from bookextractor.parsers import ParseContext
from bookextractor.systems import GameSystem

FIX = Path(__file__).parent / "fixtures" / "ocr" / "mm24"
SCHEMAS = Path(__file__).parents[3] / "Schemas" / "canonical"


def monsters(*ns):
    lines = []
    for n in ns:
        lines += reading_order(load_ocr_page(FIX / f"{n:03d}.json", n))
    ctx = ParseContext(slug="mm24", source="XMM", pages={}, system=GameSystem.DND5E_2024)
    return parse_with(layout_for(EntityType.MONSTER, GameSystem.DND5E_2024), lines, ctx)


def get(name, *ns):
    return next(p for p in monsters(*ns) if p.name == name)


def test_layout_is_registered_for_2024():
    assert isinstance(layout_for(EntityType.MONSTER, GameSystem.DND5E_2024), Monster2024Layout)


def test_barbed_devil():
    p = get("Barbed Devil", 33)
    f = p.fields
    assert f["size"] == ["M"]
    assert f["type"] == {"type": "fiend", "tags": ["Devil"]}
    assert f["alignment"] == ["L", "E"]
    assert f["ac"] == [15]
    assert f["hp"] == {"average": 110, "formula": "13d8 + 52"}
    assert f["speed"] == {"walk": 30, "climb": 30}
    assert f["str"] == 16 and f["save"]["str"] == "+6"
    assert f["cr"] == "5"
    assert "Barbed Hide" in [t["name"] for t in f["trait"]]
    assert [a["name"] for a in f["action"]][:3] == ["Multiattack", "Claws", "Tail"]


def test_properties_and_sections():
    f = get("Barbed Devil", 33).fields
    assert f["skill"] == {"deception": "+5", "insight": "+5", "perception": "+8"}
    assert f["resist"] == ["Cold"]
    assert f["immune"] == ["Fire", "Poison"] and f["conditionImmune"] == ["Poisoned"]
    assert f["passive"] == 18 and f["languages"] == ["Infernal", "telepathy 120 ft."]
    b = get("Basilisk", 35).fields
    assert [x["name"] for x in b["bonus"]] == ["Petrifying Gaze (Recharge 4-6)"]
    assert "languages" not in b
    a = get("Aboleth", 15).fields
    assert [x["name"] for x in a["legendary"]] == ["Lash", "Psychic Drain"]


def test_ability_table_reads_ocr_noise():
    t = ability_table(["Srn '16 +3 +6 Dex 17 +3 +3 Con 18 +4 +7", "lrr '12 +l +l Wis 14 +2 +5 CHA 14 +2 +5"])
    assert [t[k][0] for k in ("str", "dex", "con", "int", "wis", "cha")] == [16, 17, 18, 12, 14, 14]
    assert t["int"] == (12, 1, 1) and t["str"] == (16, 3, 6)


def test_ability_table_of_the_p33_lines():
    lines = [l for l in reading_order(load_ocr_page(FIX / "033.json", 33)) if l.text[:3].lower() in
             ("str", "int")]
    t = ability_table(lines)
    assert [t[k][0] for k in ("str", "dex", "con", "int", "wis", "cha")] == [16, 17, 18, 12, 14, 14]


def test_speed_continuation_does_not_shift_the_table():
    cont = "Climb 30 ft., Fly 60 ft., Swim 40 ft."
    rows = ["Str 16 +3 +6 Dex 17 +3 +3 Con 18 +4 +7", "Int 12 +1 +1 Wis 14 +2 +5 Cha 14 +2 +5"]
    assert not _is_row(cont) and _is_row(rows[0])
    t = ability_table([cont, *rows])
    assert [t[k][0] for k in ("str", "dex", "con", "int", "wis", "cha")] == [16, 17, 18, 12, 14, 14]


def test_barbed_devil_flags_the_misread_int_save():
    c = next(c for c in get("Barbed Devil", 33).checks if c.name == "abilities-consistent")
    assert not c.passed and "int" in c.reason


def test_consistent_table_passes_the_consistency_check():
    t = ability_table(["Str 16 +3 +6 Dex 17 +3 +3 Con 18 +4 +7", "Int 12 +1 +1 Wis 14 +2 +5 Cha 14 +2 +5"])
    assert _consistent_abilities(t, "CR 5 (XP 1,800; PB +3)").passed
    bad = ability_table(["Str 16 +4 +6 Dex 17 +3 +3 Con 18 +4 +7", "Int 12 +1 +1 Wis 14 +2 +5 Cha 14 +2 +5"])
    assert not _consistent_abilities(bad, "CR 5 (XP 1,800; PB +3)").passed


def test_unreadable_score_fails_a_check():
    t = ability_table(["Str 16 +3 +6 Dex x7 +3 +3 Con 18 +4 +7", "Int 12 +1 +1 Wis 14 +2 +5 Cha 14 +2 +5"])
    assert t["dex"][0] is None and t["str"][0] == 16 and t["con"][0] == 18


def test_unreadable_score_check_fails_in_a_block(monkeypatch):
    from bookextractor.layouts import monster2024
    real = monster2024.ability_table
    monkeypatch.setattr(monster2024, "ability_table",
                        lambda lines: {**real(lines), "dex": (None, None, None)})
    p = get("Barbed Devil", 33)
    check = next(c for c in p.checks if c.name == "abilities-read")
    assert not check.passed and "dex" in check.reason


def test_initiative_and_habitat_stay_in_text():
    p = get("Barbed Devil", 33)
    assert "Initiative +3" in p.text
    assert not any("Initiative" in json.dumps(v) or "Habitat" in json.dumps(v) for v in p.fields.values())
    assert "environment" not in p.fields


def test_monster_fields_validate():
    schema = json.loads((SCHEMAS / "MonsterFields.schema.json").read_text(encoding="utf-8"))
    got = monsters(15, 33, 35)
    assert {"Barbed Devil", "Basilisk", "Aboleth"} <= {p.name for p in got}
    for p in got:
        jsonschema.validate(p.fields, schema)
