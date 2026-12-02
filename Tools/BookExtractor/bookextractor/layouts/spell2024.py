"""2024 layout of spells (the 2024 Player's Handbook).

A spell opens with its NAME line, then `Level N <School> (<Classes>)` or `<School> Cantrip (<Classes>)`, then the four
labelled lines (casting time without a count: "Action", "Bonus Action", "10 minutes or Ritual"). Its closing
paragraphs are "Using a Higher-Level Spell Slot." and "Cantrip Upgrade.". The 2014 helpers read every field value;
this layout only recognises the level line, reads the casting time, and finds the higher-level paragraphs.
Entries have the shape of the 2014 spells, plus `classes`."""
from __future__ import annotations

import re
import statistics

from rapidfuzz import fuzz, process

from ..builder import EntityBuilder
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, Parsed, spell
from ..parsers.monster import has_label
from ..parsers.text import join_text
from ..systems import GameSystem
from . import Block, register

# `Level 3 Evocation (Sorcerer, Wizard)`, tolerant of OCR noise in the digit, the school and the class names
LEVEL_LINE = re.compile(r"^level\s*([0-9IlOSZB]{1,2})\s*([A-Za-z]{6,})\s*(?:\((.*?)\)?)?\s*$", re.I)
# `Evocation Cantrip (Sorcerer, Wizard)`
CANTRIP_LINE = re.compile(r"^([A-Za-z]{6,})\s+cantrip\s*(?:\((.*?)\)?)?\s*$", re.I)
HIGHER_LEVEL = "Using a Higher-Level Spell Slot."
CANTRIP_UPGRADE = "Cantrip Upgrade."
HIGHER_LABELS = (HIGHER_LEVEL, CANTRIP_UPGRADE)
HIGHER_CUTOFF = 85  # fuzz ratio a paragraph's first sentence needs to be one of the HIGHER_LABELS
HIGHER_START = re.compile(r"^\s*(?:using a higher|cantrip upgrade)", re.I)  # opens a higher-level paragraph
CLASS_NAMES = ("Barbarian", "Bard", "Cleric", "Druid", "Fighter", "Monk", "Paladin", "Ranger", "Rogue", "Sorcerer",
               "Warlock", "Wizard")
CLASS_CUTOFF = 75  # fuzz score a printed class name needs to be repaired to a CLASS_NAMES entry
RITUAL_TAIL = re.compile(r"\s+or\s+rit\w*\s*$", re.I)  # "10 minutes or Ritual"
BARE_TIME = re.compile(r"^(?:bonus action|action|reaction)\b", re.I)  # a casting time printed without its count
# a word set in garbled small capitals ("WizARd"): a lower-case letter followed by a capital inside the word
INTERIOR_CAP = re.compile(r"[a-z][A-Z]")
CAPTION_WORDS = 3  # a line with this many such words is a caption set in small capitals, not spell text
HIGHER_SENTENCE_SPAN = 6  # a higher-level label's first sentence ends within its length plus this many characters


def _classes(raw: str | None) -> list[str]:
    """The printed class names, repaired to the canonical ones where the OCR garbled them."""
    out: list[str] = []
    for tok in (raw or "").split(","):
        word = re.sub(r"[^A-Za-z]", "", tok)
        if not word:
            continue
        hit = process.extractOne(word.lower(), [c.lower() for c in CLASS_NAMES], score_cutoff=CLASS_CUTOFF)
        out.append(CLASS_NAMES[[c.lower() for c in CLASS_NAMES].index(hit[0])] if hit else word.title())
    return out


def _level_line_2024(t: str) -> tuple[int, str | None, list[str]] | None:
    """(level, school letter, classes) of a printed level line, None when the line is not one."""
    m = LEVEL_LINE.match(t.strip())
    if m:
        return spell.num(m.group(1)), spell.school(m.group(2)), _classes(m.group(3))
    m = CANTRIP_LINE.match(t.strip())
    if m:
        return 0, spell.school(m.group(1)), _classes(m.group(2))
    return None


def _time_field_2024(raw: str | None) -> tuple[list[dict] | None, bool]:
    """(casting time, ritual): the count is 1 when none is printed, and a trailing "or Ritual" sets the flag."""
    if not raw:
        return None, False
    t = raw.strip()
    ritual = bool(RITUAL_TAIL.search(t))
    t = RITUAL_TAIL.sub("", t)
    if BARE_TIME.match(t):
        t = "1 " + t
    return spell.time_field(t), ritual


def _is_caption(line: Line) -> bool:
    return sum(1 for w in line.text.split() if INTERIOR_CAP.search(w)) >= CAPTION_WORDS


def _higher_label(para: str) -> str | None:
    """The HIGHER_LABELS entry a paragraph opens with, None when it opens with none of them."""
    if not HIGHER_START.match(para):
        return None
    stop = para.find(".", 0, len(HIGHER_LEVEL) + HIGHER_SENTENCE_SPAN)
    head = para[:stop + 1] if stop >= 0 else para[:len(HIGHER_LEVEL)]
    for label in HIGHER_LABELS:
        if fuzz.ratio(head.lower(), label.lower()) >= HIGHER_CUTOFF:
            return label
    return None


def _entries_2024(body: list[Line]) -> tuple[list[str], list[dict]]:
    entries: list[str] = []
    higher: list[dict] = []
    for para in spell.paragraphs(body):
        para = spell.ORD.sub("1", para)
        label = _higher_label(para)
        if label and all(h["name"] != label.rstrip(".") for h in higher):
            stop = para.find(".") + 1
            higher.append({"type": "entries", "name": label.rstrip("."), "entries": [para[stop:].strip()]})
        else:
            entries.append(para)
    return entries, higher


def spell_checks_2024(p: Parsed) -> list:
    """The 2014 spell checks, with the level-school check read against the 2024 level line."""
    checks = spell.spell_checks(p)
    printed = _level_line_2024(p.lines[1].text) if len(p.lines) > 1 else None
    f = p.fields
    ok = (printed is not None and isinstance(f.get("level"), int) and 0 <= f["level"] <= 9
          and f.get("school") in spell.SCHOOLS.values() and (f["level"], f["school"]) == printed[:2])
    first = checks[0]
    first.passed = ok
    first.reason = "" if ok else (f"level {f.get('level')!r} / school {f.get('school')!r} not recognised "
                                  "or disagree with the printed level line")
    return checks


def read_spell_2024(L: list[Line], med: float, i: int, end: int) -> Parsed:
    """The spell whose level line is `L[i]` (its name line `L[i - 1]`), its block ending before `end`."""
    level, school, classes = _level_line_2024(L[i].text) or (0, None, [])
    vals, nxt = spell.header(L, i, end)
    body = spell.collect_body(L, med, nxt, end, higher=HIGHER_START, decor=_is_caption)
    duration = spell.duration_field(vals["Duration"])
    time, ritual = _time_field_2024(vals["Casting Time"])
    entries, higher = _entries_2024(body)
    fields: dict = {
        "level": level, "school": school, "time": time,
        "range": spell.range_field(vals["Range"]), "components": spell.components_field(vals["Components"]),
        "duration": duration, "ritual": ritual,
        "concentration": bool(duration and any(d.get("concentration") for d in duration)),
        "entries": entries, "entriesHigherLevel": higher, "classes": classes,
    }
    block = [L[i - 1]] + L[i:nxt] + [l for l in body if not _is_caption(l)]
    text = "\n".join(l.text for l in block)
    if vals["Duration"] is not None and re.search(r"(?m)^Duration", text):
        text = re.sub(r"(?m)^Duration.*$", "Duration: " + vals["Duration"], text, count=1)
    p = Parsed(type=EntityType.SPELL, name=spell.printed_name(L[i - 1].text), fields=fields, text=text, lines=block)
    p.checks = spell_checks_2024(p)
    return p


class Spell2024Layout:
    entity_type = EntityType.SPELL
    system = GameSystem.DND5E_2024
    LEVEL_LINE = LEVEL_LINE
    CANTRIP_LINE = CANTRIP_LINE
    HIGHER_LEVEL = HIGHER_LEVEL
    CANTRIP_UPGRADE = CANTRIP_UPGRADE
    HIGHER_CUTOFF = HIGHER_CUTOFF
    HIGHER_START = HIGHER_START
    CLASS_NAMES = CLASS_NAMES
    CLASS_CUTOFF = CLASS_CUTOFF
    RITUAL_TAIL = RITUAL_TAIL
    BARE_TIME = BARE_TIME
    INTERIOR_CAP = INTERIOR_CAP
    CAPTION_WORDS = CAPTION_WORDS
    HIGHER_SENTENCE_SPAN = HIGHER_SENTENCE_SPAN
    CASTING_TIME = spell.CASTING_TIME  # anchors a level line as a spell's
    START_LABEL_WINDOW = spell.START_LABEL_WINDOW
    MAX_BLOCK_LINES = spell.MAX_BLOCK_LINES
    PAGE_FURNITURE = spell.PAGE_FURNITURE

    def _starts(self, L: list[Line]) -> list[int]:
        """Index of each level line whose name line precedes it and whose Casting Time label follows it."""
        st: list[int] = []
        for i, l in enumerate(L):
            if i == 0 or _level_line_2024(l.text) is None or _level_line_2024(L[i - 1].text) is not None:
                continue
            if any(has_label(L[j].text, self.CASTING_TIME) for j in range(i + 1, min(i + self.START_LABEL_WINDOW, len(L)))):
                st.append(i)
        return st

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        L = [l for l in body if not self.PAGE_FURNITURE.match(l.text)]
        if not L:
            return []
        med = statistics.median(l.height for l in L) or 1.0
        st = self._starts(L)
        blocks: list[Block] = []
        for k, i in enumerate(st):
            end = st[k + 1] - 1 if k + 1 < len(st) else min(len(L), i + self.MAX_BLOCK_LINES)
            blocks.append(Block(i, end, L[i:end], {"L": L, "med": med}))
        return blocks

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        m = block.meta
        return [EntityBuilder.of(read_spell_2024(m["L"], m["med"], block.start, block.end))]


register(Spell2024Layout())
