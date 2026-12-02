"""2024 layout of species (the 2024 Player's Handbook).

A species opens with its description, then a "<Name> Traits" heading over a box of three labelled lines
("Creature Type: Humanoid", "Size: Medium (about 4-5 feet tall)", "Speed: 30 feet"), then "As a Dwarf, you have these
special traits." and the traits, each a "Trait Name. text" paragraph. The 2014 helpers read the size and the
trait text; `creatureTypes`, `size` and `speed` take the 2014 Race shapes. The 2024 book prints no ability score
increases (the backgrounds carry them), so `ability` is null, as the 2014 parser sets it for a race without one.
Lineages ("Elven Lineages") stay inside their species' traits, so the 2024 Subrace layout yields nothing. The
box lines are read by label and by column: the description lines that the reading order interleaves with a two-column
box are not part of it."""
from __future__ import annotations

import re

from ..builder import EntityBuilder
from ..entity_types import EntityType
from ..layout import fix_digits
from ..model import Line
from ..parsers import ParseContext, Parsed, race
from ..parsers.charcommon import SENTENCE_END, indented, like, squash, vertical
from ..parsers.monster import _join_text
from ..systems import GameSystem
from . import Block, register

TRAITS_BOX = race._TRAITS_HEADING  # "<Name> Traits"
TRAITS_MAX_WORDS = race._TRAITS_MAX_WORDS
RACIAL_WORD = race._RACIAL_WORD
LABEL_MAX_WORDS = race._LABEL_MAX_WORDS  # a trait label is at most this many words
CREATURE_TYPE = re.compile(r"^creature\s*type\s*[:;.]\s*(.*)$", re.I)
SIZE = re.compile(r"^size\s*[:;.]\s*(.*)$", re.I)
SPEED = re.compile(r"^speed\s*[:;.]\s*(.*)$", re.I)
INTRO = re.compile(r"^as an? .{1,40}?, you have (?:these|the following) special traits", re.I)
TRAIT = race._TRAIT  # "Darkvision. You have ..."
SPEED_VALUE = re.compile(r"(\d+)\s*(?:feet|ft)", re.I)
DARKVISION_LABEL = race._DARKVISION_LABEL  # a squashed trait label containing it
DARKVISION_RANGE = re.compile(r"range of (\S+) feet", re.I)  # "Darkvision with a range of 60 feet"
CREATURE_SPLIT = re.compile(r"\s*(?:,|\bor\b|\band\b)\s*", re.I)  # "Humanoid" / "Fey or Humanoid"
PARENTHETICAL = re.compile(r"\([^)]*\)")  # "(about 4-5 feet tall)" holds no size word
BOX_REACH = 4  # lines after the Traits heading the "Creature Type" line follows this closely
NAME_MATCH = 85  # fuzz ratio a species-name line needs to be the next species' printed name
NAME_MAX_WORDS = 2  # a species-name line is at most this many words
PAGE_REACH = 1  # a species' traits run at most this many pages past its Traits heading
COLUMN_REACH = 2.0  # a box line's continuation starts within this many line heights of its label's left edge


def _intro_bound(body: list[Line], i: int, end: int) -> int:
    """The end of the lines a box value at `body[i]` can wrap onto: the intro line or `end`."""
    return next((j for j in range(i + 1, end) if INTRO.match(body[j].text.strip())), end)


def _label_value(body: list[Line], i: int, end: int, pattern: re.Pattern) -> str | None:
    """The text of the box line `body[i]` (matching `pattern`) with the wrapped lines of its own column under it."""
    m = pattern.match(body[i].text.strip())
    if not m:
        return None
    parts = [m.group(1)]
    left = body[i].box[0]
    for j in range(i + 1, end):
        l = body[j]
        t = l.text.strip()
        if l.page != body[i].page:
            break
        if abs(l.box[0] - left) > COLUMN_REACH * body[i].height or vertical(l.box):
            continue  # a line of another column (the description around the box) sits between the wrapped lines
        if any(p.match(t) for p in (CREATURE_TYPE, SIZE, SPEED, INTRO)):
            break
        parts.append(t)
        if t.endswith(SENTENCE_END) or len(parts) > 2:
            break
    return " ".join(p for p in parts if p).strip()


def _box(body: list[Line], head: int, end: int) -> tuple[dict[str, str], int]:
    """The box's three values by label, and the index of the "As a ..., you have these special traits." line
    (`end` when it is not there)."""
    found: dict[str, str] = {}
    intro = end
    for i in range(head + 1, end):
        t = body[i].text.strip()
        if INTRO.match(t):
            intro = i
            break
        for key, pattern in (("type", CREATURE_TYPE), ("size", SIZE), ("speed", SPEED)):
            if key not in found and pattern.match(t):
                found[key] = _label_value(body, i, _intro_bound(body, i, end), pattern) or ""
    return found, intro


def _traits(body: list[Line], start: int, end: int) -> list[tuple[str, list[str]]]:
    """Each `Trait Name. text` paragraph as (name, [paragraphs]); a later indented paragraph under no new label joins
    the trait above it."""
    out: list[tuple[str, list[str]]] = []
    para: list[str] = []
    label: str | None = None
    paras: list[str] = []

    def close() -> None:
        if para:
            paras.append(_join_text(para))
        para.clear()

    def flush() -> None:
        nonlocal label, paras
        close()
        if label is not None and paras:
            out.append((label, paras))
        label, paras = None, []

    prev = ""
    for j in range(start, end):
        raw = body[j].text.strip()
        if not raw or vertical(body[j].box):
            continue
        m = TRAIT.match(raw)
        if m and len(m.group(1).split()) <= LABEL_MAX_WORDS and indented(body, j):
            flush()
            label, raw = m.group(1).strip(), m.group(2)
        elif label is not None and para and prev.endswith(SENTENCE_END) and indented(body, j):
            close()
        if label is not None:
            para.append(raw)
        prev = raw
    flush()
    return out


def _darkvision(traits: list[tuple[str, list[str]]]) -> int | None:
    for lab, paras in traits:
        if DARKVISION_LABEL in squash(lab):
            m = DARKVISION_RANGE.search(paras[0])
            return race._num(m.group(1)) if m else None
    return None


def _speed(text: str) -> int | None:
    m = SPEED_VALUE.search(fix_digits(text))
    return int(m.group(1)) if m else None


def read_species(body: list[Line], head: int, end: int) -> Parsed:
    """The species whose `<Name> Traits` heading is `body[head]`, ending before `end`."""
    name = race._traits_name(body[head].text) or ""
    box, intro = _box(body, head, end)
    traits = _traits(body, min(intro + 1, end), end)
    types = [c.lower() for c in CREATURE_SPLIT.split(box.get("type", "")) if c]
    fields: dict = {"creatureTypes": types or None,
                    "size": race._size(PARENTHETICAL.sub(" ", box.get("size", ""))),
                    "ability": None,
                    "darkvision": _darkvision(traits),
                    "entries": [{"type": "entries", "name": lab, "entries": paras} for lab, paras in traits] or None}
    speed = _speed(box.get("speed", ""))
    if speed is not None:
        fields["speed"] = speed
    lines = body[head:end]
    p = Parsed(type=EntityType.RACE, name=name, fields=fields, text="\n".join(l.text for l in lines), lines=lines)
    p.checks = [race._size_check(fields), race._speed_check(fields)]
    return p


class Race2024Layout:
    entity_type = EntityType.RACE
    system = GameSystem.DND5E_2024
    TRAITS_BOX = TRAITS_BOX
    TRAITS_MAX_WORDS = TRAITS_MAX_WORDS
    RACIAL_WORD = RACIAL_WORD
    LABEL_MAX_WORDS = LABEL_MAX_WORDS
    CREATURE_TYPE = CREATURE_TYPE
    SIZE = SIZE
    SPEED = SPEED
    INTRO = INTRO
    TRAIT = TRAIT
    SPEED_VALUE = SPEED_VALUE
    DARKVISION_LABEL = DARKVISION_LABEL
    DARKVISION_RANGE = DARKVISION_RANGE
    CREATURE_SPLIT = CREATURE_SPLIT
    PARENTHETICAL = PARENTHETICAL
    BOX_REACH = BOX_REACH
    NAME_MATCH = NAME_MATCH
    NAME_MAX_WORDS = NAME_MAX_WORDS
    PAGE_REACH = PAGE_REACH
    COLUMN_REACH = COLUMN_REACH

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        """Each species from its Traits heading to the next species' name line, or to the end of the page of its
        last trait."""
        heads = [i for i, l in enumerate(body)
                 if race._traits_name(l.text) and not vertical(l.box)
                 and any(CREATURE_TYPE.match(body[j].text.strip())
                         for j in range(i + 1, min(len(body), i + 1 + BOX_REACH)))]
        blocks: list[Block] = []
        for k, h in enumerate(heads):
            stop = heads[k + 1] if k + 1 < len(heads) else len(body)
            if k + 1 < len(heads):
                nxt = squash(race._traits_name(body[stop].text))
                stop = next((j for j in range(h + 1, stop)
                             if len(body[j].text.split()) <= NAME_MAX_WORDS and like(body[j].text, nxt, NAME_MATCH)),
                            stop)
            labels = [j for j in range(h, stop) if body[j].page <= body[h].page + PAGE_REACH
                      and TRAIT.match(body[j].text.strip()) and indented(body, j)]
            if labels:
                page = body[labels[-1]].page
                last = labels[-1]
                while last + 1 < stop and body[last + 1].page == page:
                    last += 1
                stop = last + 1
            blocks.append(Block(h, stop, body[h:stop], {"L": body}))
        return blocks

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(read_species(block.meta["L"], block.start, block.end))]


class Subrace2024Layout:
    """The 2024 book prints no subraces: a lineage is a trait of its species. Registered so that the 2014 subrace
    layout (and its shared scan of the book) is not used for a 2024 book."""
    entity_type = EntityType.SUBRACE
    system = GameSystem.DND5E_2024

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return []

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return []


register(Race2024Layout())
register(Subrace2024Layout())
