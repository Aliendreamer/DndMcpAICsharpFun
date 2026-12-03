"""2024 print sets every heading below a chapter or section at body height, so a heading's size says nothing about
its level among its siblings: `placement_doubts` compares a sub-section with its parent only, and `_doubt` takes a
line for a possible heading only when it is read as one or stands taller than the book's body line."""
from functools import lru_cache
from pathlib import Path

import pytest

from bookextractor.assemble import ALL_TYPES, extract_book
from bookextractor.model import Line, load_ocr_page
from bookextractor.parsers.sections import Section
from bookextractor.parsers.world import (HEADING_TALL_2024, LEVEL_RANGE_SUBTITLE, PARENT_STEP_2024, _doubt,
                                         placement_doubts)
from bookextractor.systems import GameSystem

FIX = Path(__file__).parent / "fixtures" / "ocr" / "dmg24"


@lru_cache(maxsize=None)
def book(*ns):
    pages = [load_ocr_page(FIX / f"{n:03d}.json", n) for n in ns]
    return {e["id"]: e for e in extract_book(pages, "dmg24", set(ALL_TYPES)).entities}


def failed(e, name):
    return [c["reason"] for c in e["checks"] if c["name"] == name and not c["passed"]]


def holding(ents, text):
    return [e for e in ents.values() if text in e["canonicalText"]]


@pytest.mark.parametrize("name,own_text", [
    ("guard-posts", "Sapient, social denizens of the dungeon generally guard the entrances"),
    ("living-quarters", "Most creatures have a lair where they can rest, eat, and store their treasure."),
    ("shrines", "Any sapient creature might have some place dedicated to worship."),
    ("vaults", "A vault contains treasure and is usually sealed behind a locked or secret door."),
])
def test_dungeon_rooms_not_entry_level(name, own_text):
    # pp69-71: four sub-sections clearly smaller than "Designing Dungeon Rooms", set like "Dungeon Quirks" (0.53)
    e = book(69, 70, 71)[f"dmg24.lore.{name}"]
    assert own_text in e["canonicalText"]
    assert not failed(e, "entry-level")


def test_child_at_parent_size_still_doubted():
    # p57: "Mapping the Chase" is set 0.89x "Ending a Chase" (the parent-relative test's case: not clearly nested)
    e = book(57)["dmg24.lore.mapping-the-chase"]
    assert "When you plan a chase, draw a rough map" in e["canonicalText"]
    reasons = failed(e, "entry-level")
    assert reasons and f"set at least {PARENT_STEP_2024}x as large as its parent heading" in reasons[0]


def _sec(title, parents, lines, level, size):
    return Section(title=title, level=level, parents=parents, lines=lines, page=lines[0].page, complete=True,
                   end_reason="", size=size)


def _ln(text, page, y, height=5.0):
    return Line(text, (0.0, float(y), 10.0, float(y) + 5), height, page)


def _scag_clerics():
    text = lambda p: _ln("Bards travel the realms and sing of old deeds.", p, 50)  # noqa: E731
    barb = _sec("Barbarians", ["Chapter 5: Classes"], [_ln("Barbarians", 120, 0), text(120)], 1, 1.54)
    bl, sub, cl = [_ln("Bards", 123, 0), text(123)], [_ln("College of Lore", 124, 0), text(124)], \
        [_ln("Clerics", 126, 0), text(126)]
    bards = _sec("Bards", ["Chapter 5: Classes"], bl + sub + cl, 1, 1.94)
    lore = _sec("College of Lore", ["Chapter 5: Classes", "Bards"], sub, 2, 0.9)
    clerics = _sec("Clerics", ["Chapter 5: Classes", "Bards"], cl, 2, 1.48)
    return [barb, bards, lore, clerics], clerics


def test_2014_sib_min_unchanged():
    # SCAG "Clerics" (1.48) under "Bards" (1.94) after "Barbarians" (1.54): set like its parent's siblings in 2014 print
    secs, clerics = _scag_clerics()
    for system in (None, GameSystem.DND5E_2014):
        out = placement_doubts(secs, {}, system=system)
        assert "set like the siblings" in out[id(clerics)] and "'Barbarians'" in out[id(clerics)]
    # the same sizes in 2024 print: 0.76x its parent is clearly nested, whatever the siblings' sizes
    assert placement_doubts(secs, {}, system=GameSystem.DND5E_2024)[id(clerics)] == ""


def test_table_headers_and_titles_are_no_possible_heading():
    # p62 "Rarity Max. Spell Level Max. Bonus" and its row "Legendary 9 +4", set over 1.1x the line, inside "Power Level"
    e = book(62)["dmg24.lore.power-level"]
    assert "Rarity" in e["canonicalText"] and "Max. Spell Level" in e["canonicalText"]
    assert not failed(e, "text-complete")
    # p68 "Lock Complexity Lock Quality" (a table title over its cells) inside "Locked Door"
    e = book(68)["dmg24.lore.locked-door"]
    assert "Lock Complexity" in e["canonicalText"] and "Lock Quality" in e["canonicalText"]
    assert not failed(e, "text-complete")


def test_level_range_subtitle_is_no_possible_heading():
    # p81 "Nuisance Hazard (Levels 1-4)" inside "Poisonous Gas"
    e = book(81)["dmg24.lore.poisonous-gas"]
    assert "Nuisance Hazard (Levels 1-4)" in e["canonicalText"]
    assert not failed(e, "text-complete")
    for t in ("Nuisance Hazard (Levels 1-4)", "Deadly Hazard (Levels 510)", "Deadly Trap (Levels 1–4)", "Hazard (Level 3)"):
        assert LEVEL_RANGE_SUBTITLE.search(t), t
    assert not LEVEL_RANGE_SUBTITLE.search("Levels of Fear")


def test_sidebar_title_is_no_possible_heading():
    # p74 "Sample Fear DCs", a box title printed at body height, inside "Fear Effects"
    e = book(74)["dmg24.lore.fear-effects"]
    assert "Fear DCs" in e["canonicalText"] and "Whenever the characters encounter something" in e["canonicalText"]
    assert not failed(e, "text-complete")


def test_box_title_that_is_no_table_is_no_possible_heading():
    # pp66-67 "Defeated, Not Dead": a box title at body height, unread, over prose, no table rows near it. The height
    # rule keeps `_doubt` from taking it for a heading (on HEAD "doubtful heading" named it); the structural net
    # (`foreign_lines`) still names it, as a sidebar or box title.
    e = book(66, 67)["dmg24.lore.scaling-lethality"]
    assert "You can adjust the lethality of your campaign" in e["canonicalText"]
    assert "Defeated, Not Dead" in e["canonicalText"]
    reasons = failed(e, "text-complete")
    assert not any("doubtful heading" in r for r in reasons)
    assert any("'Defeated, Not Dead'" in r and "a sidebar or box title" in r for r in reasons)


def _run_on(height, system_line=5.0):
    # a section "Ethereal Plane" (heading 9, body 5) over prose, a title-case line, more prose. Constructed: in the
    # cached DMG pages the reader reads "Deep Ethereal" and "Border Ethereal" as sub-sections of their own.
    prose = lambda y: _ln("Mist rolls over the quiet village every night.", 196, y)  # noqa: E731
    own = [_ln("Ethereal Plane", 196, 0, 9.0), prose(1), prose(2), _ln("Deep Ethereal", 196, 3, height), prose(4),
           prose(5)]
    s = _sec("Ethereal Plane", ["Chapter 2: Planes"], own, 1, 1.0)
    return _doubt(s, own, 1, {}, {}, set(), system_line)


def test_a_tall_unread_heading_still_fails_on_2024_print():
    out = _run_on(5.0 * (HEADING_TALL_2024 + 0.2))
    assert len(out) == 1 and "'Deep Ethereal'" in out[0] and "not read as a heading" in out[0]


def test_a_body_height_unread_line_is_no_heading_on_2024_print():
    assert _run_on(5.0 * HEADING_TALL_2024) == []
    assert _run_on(5.0 * HEADING_TALL_2024, None)  # 2014 print: the same line is a possible heading
