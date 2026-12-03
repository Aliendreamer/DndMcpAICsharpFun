"""2024 layout of bastion facilities (the 2024 Dungeon Master's Guide, chapter 8).

A special facility opens with its NAME line (printed in capitals with small-caps OCR noise, or in title case), then the
line "Level 5 Bastion Facility" and four labelled lines: "Prerequisite: None" (a long prerequisite wraps onto the next
line), "Space: Roomy", "Hirelings: 1" (or "2+ (see below)") and "Order: Trade" (or "Craft, Trade", "Craft or Trade"). Its
text follows: a description, then named paragraphs ("Trade: Stock Armory. When you ...", "Enlarging the Facility. You
can ..."). A facility runs to the next facility's name line or to a section heading set larger than the body ("Bastion
Events"); the page's reading order already runs one column after the other, so a facility cut by a column or page
break goes on at the top of the next column. The Special Facilities summary table has no "Bastion Facility" line and
yields nothing."""
from __future__ import annotations

import re
import statistics

from ..builder import EntityBuilder
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, Parsed
from ..parsers.charcommon import SENTENCE_END, indented
from ..parsers.race import tidy_case
from ..parsers.text import join_text
from ..systems import GameSystem
from . import Block, register

FACILITY_LINE = re.compile(r"^Level\s+(\d+)\s+Bastion\s+Facility$", re.I)
PREREQUISITE_LABEL = re.compile(r"^prerequisites?\s*[:;.]\s*", re.I)
SPACE_LABEL = re.compile(r"^space\s*[:;.]\s*", re.I)
HIRELINGS_LABEL = re.compile(r"^hirelings?\s*[:;.]\s*", re.I)
ORDER_LABEL = re.compile(r"^orders?\s*[:;.]\s*", re.I)
LABELS = (("prerequisite", PREREQUISITE_LABEL), ("space", SPACE_LABEL), ("hirelings", HIRELINGS_LABEL),
          ("orders", ORDER_LABEL))
PREREQUISITE_NONE = "None"  # the text of a facility without a prerequisite
ORDER_SEPARATOR = re.compile(r"\s*(?:,|;|\bor\b|\band\b|/)\s*", re.I)  # "Craft, Trade", "Craft or Trade"
PARENTHETICAL = re.compile(r"\s*\([^)]*\)")  # "Craft (see below)"
HEADING_FACTOR = 1.25  # a section heading is set this much taller than the page's body lines
HEADING_MAX_WORDS = 4
SUMMARY_TABLE_HEADER = re.compile(r"^Level\s+Special\s+Facility\s+Prerequisite\b", re.I)  # the summary table's header row
CAPS_RATIO = 0.7  # share of capital letters in a line set in (small) capitals
CAPTION_MIN_WORDS = 3  # an illustration caption set in small capitals runs over several words
CASE_NOISE = re.compile(r"\b\w*[a-z]\w*[A-Z]\w*\b")  # a capital inside a word: "BooKS", "LibrarY"
LABEL_GAP = 0.25  # a wrapped label line starts less than this many line heights below the one above; the text's first line starts further down
NAMED = re.compile(r"^([A-Z][A-Za-z0-9'’:() -]{1,50}?)\.\s+(\S.*)$")  # "Enlarging the Facility. You can ..."
NAMED_MAX_WORDS = 7


def read_orders(printed: str) -> list[str]:
    """The orders of an Order line's text: 'Craft, Trade' and 'Craft or Trade' give ['Craft', 'Trade']."""
    parts = ORDER_SEPARATOR.split(PARENTHETICAL.sub("", printed))
    return [tidy_case(p.strip()) for p in parts if p.strip()]


def _gap(above: Line, line: Line) -> float:
    return line.box[1] - above.box[3]


def _caps_ratio(t: str) -> float:
    letters = [c for c in t if c.isalpha()]
    return sum(c.isupper() for c in letters) / len(letters) if letters else 0.0


def _heading(l: Line, prev: Line, median: float, nxt: Line | None = None) -> bool:
    """A line that ends a facility's text. Two print conventions: a short title below a line ending a sentence set
    larger than the page's body ("Bastion Events", the next section); and the title of the Special Facilities summary
    table, a capitals line directly followed by the table's column-header row "Level Special Facility Prerequisite"
    (the table is printed between the facility descriptions' introduction and the descriptions). A capitals line
    anywhere else inside a facility ("SAMPLE GUILDS", an illustration caption, a page-top table heading) is a sidebar
    the facility's text goes on past."""
    t = l.text.strip()
    if nxt is not None and SUMMARY_TABLE_HEADER.match(nxt.text.strip()):
        return True
    return (len(t.split()) <= HEADING_MAX_WORDS and t[:1].isupper() and not t.endswith(SENTENCE_END)
            and prev.text.strip().endswith(SENTENCE_END) and l.height >= HEADING_FACTOR * median)


def _trim_caption(body: list[Line], head: int, end: int) -> int:
    """`end`, moved up over an illustration caption that closes the block: trailing lines mostly in capitals (a
    caption is set in small capitals), plus the mixed-case OCR line that opens it ("The BooKS in your LibrarY Hold A")."""
    while end - 1 > head + 1 and _caps_ratio(body[end - 1].text) >= CAPS_RATIO:
        end -= 1
        if CASE_NOISE.search(body[end - 1].text) and not body[end - 1].text.strip().endswith(SENTENCE_END):
            end -= 1
            break
    return end


def _entries(body: list[Line], start: int, end: int) -> list:
    """The paragraphs of the facility's text: a named paragraph is an `entries` object, any other a string."""
    out: list = []
    para: list[str] = []
    name: str | None = None

    def flush() -> None:
        nonlocal name
        if para:
            text = join_text(para)
            out.append({"type": "entries", "name": name, "entries": [text]} if name else text)
        para.clear()
        name = None

    prev = ""
    for j in range(start, end):
        raw = body[j].text.strip()
        if not raw or len(raw.split()) >= CAPTION_MIN_WORDS and _caps_ratio(raw) >= CAPS_RATIO:  # an illustration caption
            continue
        m = NAMED.match(raw)
        opens = indented(body, j) and bool(para) and prev.endswith(SENTENCE_END)
        if opens or (m and indented(body, j) and len(m.group(1).split()) <= NAMED_MAX_WORDS):
            flush()
            if m and len(m.group(1).split()) <= NAMED_MAX_WORDS:
                name, raw = m.group(1), m.group(2)
        para.append(raw)
        prev = raw
    flush()
    return out


def read_facility(body: list[Line], head: int, end: int, level: int) -> Parsed:
    """The facility whose name line is `body[head - 1]` and 'Level N Bastion Facility' line `body[head]`, ending before `end`."""
    fields: dict = {"level": level}
    values: dict[str, list[str]] = {}
    j = head + 1
    current: str | None = None
    while j < end:
        raw = body[j].text.strip()
        label = next(((k, rx) for k, rx in LABELS if rx.match(raw)), None)
        if label:
            current = label[0]
            values[current] = [label[1].sub("", raw)]
        elif current and body[j - 1].page == body[j].page and _gap(body[j - 1], body[j]) <= LABEL_GAP * body[j].height:
            values[current].append(raw)
        else:
            break
        j += 1
    printed = {k: join_text(v).strip() for k, v in values.items()}
    if "prerequisite" in printed:
        fields["prerequisite"] = printed["prerequisite"] or PREREQUISITE_NONE
    for key in ("space", "hirelings"):
        if key in printed:
            fields[key] = printed[key]
    if "orders" in printed:
        fields["orders"] = read_orders(printed["orders"]) or None
    fields["entries"] = _entries(body, j, end) or None
    lines = body[head - 1:end]
    return Parsed(type=EntityType.BASTION_FACILITY, name=tidy_case(body[head - 1].text.strip()), fields=fields,
                  text="\n".join(l.text for l in lines), lines=lines)


class BastionFacility2024Layout:
    entity_type = EntityType.BASTION_FACILITY
    system = GameSystem.DND5E_2024
    FACILITY_LINE = FACILITY_LINE
    PREREQUISITE_LABEL = PREREQUISITE_LABEL
    SPACE_LABEL = SPACE_LABEL
    HIRELINGS_LABEL = HIRELINGS_LABEL
    ORDER_LABEL = ORDER_LABEL
    ORDER_SEPARATOR = ORDER_SEPARATOR
    PARENTHETICAL = PARENTHETICAL
    HEADING_FACTOR = HEADING_FACTOR
    HEADING_MAX_WORDS = HEADING_MAX_WORDS
    SUMMARY_TABLE_HEADER = SUMMARY_TABLE_HEADER
    CAPS_RATIO = CAPS_RATIO
    CAPTION_MIN_WORDS = CAPTION_MIN_WORDS
    CASE_NOISE = CASE_NOISE
    LABEL_GAP = LABEL_GAP
    NAMED = NAMED
    NAMED_MAX_WORDS = NAMED_MAX_WORDS

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        """Each facility from its name line to the next facility's name line or a larger section heading."""
        heads = [i for i in range(1, len(body)) if FACILITY_LINE.match(body[i].text.strip())]
        by_page: dict[int, list[float]] = {}
        for l in body:
            by_page.setdefault(l.page, []).append(l.height)
        median = {p: statistics.median(h) for p, h in by_page.items()}
        blocks: list[Block] = []
        for k, h in enumerate(heads):
            stop = heads[k + 1] - 1 if k + 1 < len(heads) else len(body)
            end = next((j for j in range(h + 1, stop)
                        if _heading(body[j], body[j - 1], median[body[j].page],
                                    body[j + 1] if j + 1 < len(body) else None)), stop)
            end = _trim_caption(body, h, end)
            blocks.append(Block(h - 1, end, body[h - 1:end],
                                {"L": body, "head": h, "level": int(FACILITY_LINE.match(body[h].text.strip()).group(1))}))
        return blocks

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        m = block.meta
        return [EntityBuilder.of(read_facility(m["L"], m["head"], block.end, m["level"]))]


register(BastionFacility2024Layout())
