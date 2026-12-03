import json
from pathlib import Path

import jsonschema
import pytest

from bookextractor import assemble  # noqa: F401  (registers every type's layout)
from bookextractor.entity_types import EntityType
from bookextractor.layout import reading_order
from bookextractor.layouts import layout_for, parse_with
from bookextractor.layouts.monster2024 import (Monster2024Layout, _complete_abilities, _consistent_abilities, _is_row,
                                                  ability_table)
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


def all_text(p):
    return json.dumps(p.fields) + "\n" + p.text


def test_sections():
    b = get("Basilisk", 35).fields
    assert [x["name"] for x in b["action"]] and "Petrifying Gaze (Recharge 4-6)" not in [x["name"] for x in b["action"]]
    assert [x["name"] for x in b["bonus"]] == ["Petrifying Gaze (Recharge 4-6)"]
    a = get("Aboleth", 15).fields
    assert [x["name"] for x in a["trait"]][:2] == ["Amphibious", "Eldritch Restoration"]
    assert [x["name"] for x in a["action"]] == ["Multiattack", "Tentacle", "Consume Memories", "Dominate Mind (2/Day)"]
    assert [x["name"] for x in a["legendary"]] == ["Lash", "Psychic Drain"]
    assert "Legendary Action Uses: 3" in json.dumps(a["legendaryHeader"])


def test_several_blocks_on_one_page():
    got = {p.name: p for p in monsters(31)}
    deceiver, lord = got["Bandit Deceiver"], got["Bandit Crime Lord"]
    assert "AC 16" in deceiver.text and "AC 17" in lord.text
    assert "Crime Lord" not in deceiver.text and "Deceiver" not in lord.text
    assert deceiver.fields["ac"] == [16] and lord.fields["ac"] == [17]


def test_block_across_columns():
    p = get("Ancient Red Dragon", 259)
    f = p.fields
    assert [x["name"] for x in f["action"]] == ["Multiattack", "Rend", "Fire Breath (Recharge 5-6)", "Spellcasting"]
    assert [x["name"] for x in f["legendary"]] == ["Commanding Presence", "Fiery Rays", "Pounce"]
    assert "Pounce. The dragon moves up to half its Speed" in p.text
    assert "Burning Heat" not in all_text(p) and "Red Dragon Lairs" not in all_text(p)
    a = get("Adult Red Dragon", 258).fields
    assert [x["name"] for x in a["action"]] == ["Multiattack", "Rend", "Fire Breath (Recharge 5-6)", "Spellcasting"]
    assert [x["name"] for x in a["legendary"]] == ["Commanding Presence", "Fiery Rays", "Pounce"]


def test_lore_beside_block_not_in_sections():
    p = get("Aboleth", 15)
    assert "Dominate Mind" in p.text
    for lore in ("Psionic Projection", "Foul Water", "Aboleth Lairs"):
        assert lore not in all_text(p)
    air = get("Air Elemental", 16)
    assert "Habitat" not in all_text(air) and "Energetic spirits" not in all_text(air)
    assert [x["name"] for x in air.fields["action"]] == ["Multiattack", "Thunderous Slam", "Whirlwind (Recharge 4-6)"]


def test_artist_credit_is_page_furniture():
    for name, n in (("Adult Red Dragon", 258), ("Ancient Red Dragon", 259), ("Barbed Devil", 33)):
        p = get(name, n)
        assert "RAPHAEL" not in all_text(p) and "YONGJAE" not in all_text(p)
        assert "Rend" in all_text(p) or "Hurl Flame" in all_text(p)
    assert "Hurl Flame" in [x["name"] for x in get("Barbed Devil", 33).fields["action"]]


def book(*ns):
    from bookextractor.assemble import ALL_TYPES, extract_book
    return extract_book([load_ocr_page(FIX / f"{n:03d}.json", n) for n in ns], "mm24", set(ALL_TYPES))


def test_section_heads_are_not_lore_headings():
    heads = {"traits", "actions", "bonus actions", "reactions", "legendary actions"}
    got = book(15, 16).entities
    lore = [e for e in got if e["type"] == "Lore"]
    assert lore and not [e["name"] for e in lore if e["name"].strip().lower() in heads]
    # the lair traits that go on in the next column are the text of the lore under "Aboleth Lairs"
    lairs = next(e for e in lore if e["name"] == "Aboleth Lairs")
    assert "Foul Water" in lairs["canonicalText"] and "Psionic Projection" in lairs["canonicalText"]
    assert not any("Psionic Projection" in e["canonicalText"] for e in got if e is not lairs)
    assert any("Energetic spirits" in e["canonicalText"] for e in lore)  # the Air Elemental lore is kept
    assert "Psionic Projection" not in next(e for e in got if e["type"] == "Monster" and e["name"] == "Aboleth")[
        "canonicalText"]


def test_challenge_spelling_of_the_cr_line():
    import dataclasses
    from bookextractor.layouts.monster2024 import CR_LINE
    m = CR_LINE.match("Challenge 21 (XP 33,000, or 41,000 in lair; PB +7)")
    assert m and m.group(1) == "21"
    lines = reading_order(load_ocr_page(FIX / "033.json", 33))
    spelled = [dataclasses.replace(l, text=l.text.replace("CR 5", "Challenge 5")) if l.text.startswith("CR 5") else l
               for l in lines]
    assert any(l.text.startswith("Challenge 5") for l in spelled)
    ctx = ParseContext(slug="mm24", source="XMM", pages={}, system=GameSystem.DND5E_2024)
    p = next(p for p in parse_with(layout_for(EntityType.MONSTER, GameSystem.DND5E_2024), spelled, ctx)
             if p.name == "Barbed Devil")
    assert p.fields["cr"] == "5" and "Barbed Hide" in [t["name"] for t in p.fields["trait"]]
    assert "Hurl Flame" in [a["name"] for a in p.fields["action"]]


def test_last_block_does_not_swallow_what_follows():
    lore = [l for l in reading_order(load_ocr_page(FIX / "015.json", 15)) if l.box[1] < 650]  # Aboleth Lairs
    assert lore
    lines = reading_order(load_ocr_page(FIX / "259.json", 259)) + lore
    ctx = ParseContext(slug="mm24", source="XMM", pages={}, system=GameSystem.DND5E_2024)
    p = next(p for p in parse_with(layout_for(EntityType.MONSTER, GameSystem.DND5E_2024), lines, ctx)
             if p.name == "Ancient Red Dragon")
    assert p.text.rstrip().endswith("makes one Rend attack.")
    assert "Aboleth" not in p.text and "Foul Water" not in p.text
    assert all(l.page == 259 for l in p.lines)


PHB = Path(__file__).parent / "fixtures" / "ocr" / "phb24"


def phb_monsters(*ns):
    lines = []
    for n in ns:
        lines += reading_order(load_ocr_page(PHB / f"{n:03d}.json", n))
    ctx = ParseContext(slug="phb24", source="XPHB", pages={}, system=GameSystem.DND5E_2024)
    return parse_with(layout_for(EntityType.MONSTER, GameSystem.DND5E_2024), lines, ctx)


def test_phb24_summon_block():
    got = {p.name: p for p in phb_monsters(345)}
    assert {"Ape", "Badger", "Bat", "Black Bear"} <= set(got)
    bear = got["Black Bear"]
    assert bear.fields["ac"] == [11] and bear.fields["hp"]["average"] == 19 and bear.fields["cr"] == "1/2"
    assert [a["name"] for a in bear.fields["action"]] == ["Multiattack", "Rend"]
    schema = json.loads((SCHEMAS / "MonsterFields.schema.json").read_text())
    for p in got.values():
        jsonschema.validate(p.fields, schema)


def test_summon_spell_page_block():
    got = {p.name: p for p in phb_monsters(240)}
    obj = got["Animated Object"]
    assert obj.fields["ac"] == [15] and obj.fields["hp"]
    assert obj.fields["cr"] == "" and not [c.name for c in obj.checks if c.name.startswith(("cr", "xp"))
                                           and not c.passed]
    assert [a["name"] for a in obj.fields["action"]] == ["Slam"]
    assert "Antilife Shell" not in obj.text and "Each target animates" not in obj.text
    jsonschema.validate(obj.fields, json.loads((SCHEMAS / "MonsterFields.schema.json").read_text()))


SPELL_BEFORE = (Path(__file__).parent / "fixtures" / "animate_objects_spell_34b1326a.txt").read_text()
STAT_BLOCK_TAIL = "A Brazier Affected by the"  # the snapshot's lines from here on are the stat block's, not the spell's


def animate_objects_spell():
    from bookextractor.assemble import ALL_TYPES, extract_book
    ents = extract_book([load_ocr_page(PHB / f"{n}.json", n) for n in (239, 240)], "phb24",
                       set(ALL_TYPES)).entities
    return next(e for e in ents if e["type"] == "Spell" and e["name"] == "Animate Objects")


def test_summon_spell_keeps_the_text_it_held_before_the_stat_block_became_a_monster():
    """SPELL_BEFORE is the Spell's text as commit 34b1326a (before the 2025 monster layout) extracted it."""
    held = animate_objects_spell()["canonicalText"]
    own = SPELL_BEFORE.split(STAT_BLOCK_TAIL)[0].splitlines()
    assert "Range: 120 feet" in own and len(own) > 10
    missing = [line for line in own if line not in held.splitlines()]
    assert not missing, missing


@pytest.mark.xfail(strict=True, reason="known issue: the Spell's column ends inside the Animated Object stat block "
                   "(its tail sits in a Lore named after a stat-block fragment), so the real tail 'Each target "
                   "animates' is not in the Spell's text")
def test_summon_spell_holds_its_own_tail():
    assert "Each target animates" in animate_objects_spell()["canonicalText"]


def test_name_line_at_a_page_foot_with_its_size_line_on_the_next_page_aborts_nothing():
    import dataclasses
    lines = reading_order(load_ocr_page(FIX / "033.json", 33))
    k = next(i for i, l in enumerate(lines) if l.text == "Barbed Devil")  # the name line of the block
    split = [dataclasses.replace(l, page=32) if i <= k else l for i, l in enumerate(lines)]
    ctx = ParseContext(slug="mm24", source="XMM", pages={}, system=GameSystem.DND5E_2024)
    got = parse_with(layout_for(EntityType.MONSTER, GameSystem.DND5E_2024), split, ctx)  # no IndexError
    assert "Barbed Devil" not in [p.name for p in got]
    assert len(got) == len(monsters(33)) - 1  # the other blocks of the page are read as before


GIANT_ELK_TABLE = ["Str 19 +4 4+6 Dex 17 +3 +3 Con 14 +2 +2", "Int 7 -2 -2 Wis 14 +2 +2 Cha 5 -3 -3"]


def test_garbled_save_fails_a_named_check_and_is_not_guessed():
    t = ability_table(GIANT_ELK_TABLE)  # the Giant Elk row as the OCR gave it: the Str save reads "4+6"
    assert t["str"] == (19, 4, None)
    c = _complete_abilities(t)
    assert c.name == "saves-read" and not c.passed and "str" in c.reason and "dex" not in c.reason


def test_complete_table_and_missing_mod_checks():
    ok = ability_table(["Str 16 +3 +6 Dex 17 +3 +3 Con 18 +4 +7", "Int 12 +1 +1 Wis 14 +2 +5 Cha 14 +2 +5"])
    assert _complete_abilities(ok).passed
    nomod = ability_table(["Str 16 +x +6 Dex 17 +3 +3 Con 18 +4 +7", "Int 12 +1 +1 Wis 14 +2 +5 Cha 14 +2 +5"])
    c = _complete_abilities(nomod)
    assert not c.passed and "str" in c.reason


def test_a_block_with_an_unread_save_carries_the_check(monkeypatch):
    from bookextractor.layouts import monster2024
    real = monster2024.ability_table
    monkeypatch.setattr(monster2024, "ability_table",
                        lambda lines: {**real(lines), "str": (16, 3, None)})
    p = get("Barbed Devil", 33)
    assert not next(c for c in p.checks if c.name == "saves-read").passed


def test_ocr_section_heads_are_read_alike_by_the_layout_and_by_world():
    from bookextractor.parsers import monster as m
    from types import SimpleNamespace
    from bookextractor.parsers.world import _block_head, line_key
    ln = reading_order(load_ocr_page(FIX / "033.json", 33))[0]
    for title in ("TRAITS", "Traits", "Bonus Actlons", "Reactlons"):
        assert _block_head(SimpleNamespace(title=title, lines=[ln]), {line_key(ln)}), title
    assert not _block_head(SimpleNamespace(title="Foul Water", lines=[ln]), {line_key(ln)})
    assert m.section_key("TRAITS", m.SECTIONS_2024) == m.TRAIT_SECTION
    assert m.section_key("Reactlons", m.SECTIONS_2024) == "reaction"
    assert m.section_key("Bonus Actions", m.SECTIONS_2024) == "bonus"
    assert m.section_key("Traits") is None  # the 2014 vocabulary is unchanged
    assert m.section_key("Lair Actions") == m.LAIR_SECTION
    from bookextractor.parsers import world
    assert not hasattr(world, "TRAITS_HEAD") and not hasattr(world, "_section_key")
