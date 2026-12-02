"""2024 layout of subclasses (the 2024 Player's Handbook).

Each class chapter prints its subclasses after the class's own text (and, for a spellcaster, after its spell list).
A subclass opens with its name, a tagline under it ("Evoker" / "Create Explosive Elemental Effects"), an introduction
paragraph, then a "Level N: <Feature>" heading over each feature's text. The name and tagline are short title-case
lines with no sentence end, set one above the other and over prose; the art's own label ("EVoKeR" over "SUBCLASS")
is printed beside them and is not a title. The title block sits between two feature headings (or before the first),
and a subclass's first feature is gained at a level no higher than the last feature of the subclass before it, which
tells a title block from two short lines inside a feature (a table). The class is the chapter the subclass is printed
in (`Class2024Layout` finds the chapters; a subclass region runs from the end of the class's own text to the next
chapter's art page). Feature refs follow the 5etools convention the 2014 layout uses (the first level's features are
held by one ref named after the subclass), with the book's source in both source slots."""
from __future__ import annotations

import re
from dataclasses import dataclass

from rapidfuzz import fuzz

from ..builder import EntityBuilder
from ..checks import Check
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, Parsed, subclass
from ..parsers.charcommon import SMALL_WORDS, squash, tidy_case, vertical
from ..parsers.monster import _join_text
from ..parsers.spell import _paragraphs
from ..systems import GameSystem
from . import Block, register
from .class2024 import HEADING, HEADING_JUNK, HEADING_MIN_LETTERS, _caption, _cut_labels, _level, find_classes

# ---------- the title block ----------
ART_LABEL = "subclass"  # the art's label holds this word ("EVoKeR" / "SUBCLASS", "GREAt OLD ONE" / "PATRON SUBCLASS"),
# as does the heading over a class's subclasses ("DruId SubcLAsses")
TITLE_MAX_WORDS = 8  # the name and the tagline are each at most this many words ...
TITLE_FORBIDDEN = re.compile(r"[,;:!?\d]|\.$")  # ... with no sentence end, comma, colon or digit (a stray "." is OCR)
TITLE_REACH = 3.0  # the tagline sits no more than this many line heights below the name ...
TITLE_ALIGN = 2.0  # ... and starts within this many line heights of its left edge
LEVEL_CLEAN, LEVEL_NOISY, LEVEL_MISSING = "read", "read through the OCR digit table", "missing"  # a level's reading
LEVEL_CHECK = "feature-level-read"  # fails, naming each feature, when a level is noisy, carried or missing
LEVEL_WORD = "level"  # a line opening with it ("LEVEL", a table's header) is no title, however it is set
TITLE_SMALL_WORDS = SMALL_WORDS | {"into", "as", "or", "but", "over", "under", "through"}  # lower case in a title
PROSE_MIN_WORDS = 4  # the introduction's first line is at least this many words ...
PROSE_LOWER_SHARE = 0.5  # ... and at least this share of them start in lower case
# the introduction's list of names (not the spell list's "This section presents the Bard spell list.")
INTRO_NAMES = re.compile(r"\bpresents\s+the\s+((?:(?!\bspell\b).)+?)\s+subclasses?\b", re.I | re.S)
NAME_LIST_SPLIT = re.compile(r",\s*(?:and\s+)?")  # "Abjurer, Diviner, Evoker, and Illusionist"
LISTED_MATCH = 75  # fuzz ratio of a printed title to the listed name it is

# ---------- the features ----------
# the levels each class gains subclass features at in the 2024 rules (the 2014 table is `charcommon.SUBCLASS_LEVELS`)
SUBCLASS_LEVELS_2024 = {
    "Barbarian": [3, 6, 10, 14], "Bard": [3, 6, 14], "Cleric": [3, 6, 17], "Druid": [3, 6, 10, 14],
    "Fighter": [3, 7, 10, 15, 18], "Monk": [3, 6, 11, 17], "Paladin": [3, 7, 15, 20],
    "Ranger": [3, 7, 11, 15], "Rogue": [3, 9, 13, 17], "Sorcerer": [3, 6, 14, 18],
    "Warlock": [3, 6, 10, 14], "Wizard": [3, 6, 10, 14],
}


@dataclass
class Subclass2024Span:
    """One subclass: its lines `L[start:end]` (from its name), its feature headings (index, level, name) and class."""
    L: list[Line]
    start: int
    end: int
    name: str
    cls: str
    heads: list[tuple[int, int | None, str]]
    repaired: Check | None = None


def _title_like(t: str) -> bool:
    """A short title-case line with no sentence end: the name or the tagline."""
    t = t.strip()
    return bool(t) and len(t.split()) <= TITLE_MAX_WORDS and t[:1].isalpha() and t[:1].isupper() \
        and not TITLE_FORBIDDEN.search(t) and not HEADING.match(t) and not t.lower().startswith(LEVEL_WORD) \
        and _title_case(t)


def _title_case(t: str) -> bool:
    """Every word but the small ones ("of", "the", and the connectives a tagline adds) starts in capitals."""
    words = re.findall(r"[A-Za-z][A-Za-z'-]*", t)
    return bool(words) and all(w[:1].isupper() for k, w in enumerate(words)
                               if not (k and w.lower() in TITLE_SMALL_WORDS))


def _art_label(t: str) -> bool:
    return ART_LABEL in squash(t)


def _title_pair(L: list[Line], i: int, stop: int) -> bool:
    """`L[i]` is a subclass's name: the tagline under it, then a line of prose."""
    a, b = L[i], L[i + 1]
    return i + 2 < stop and _title_like(a.text) and _title_like(b.text) and not _art_label(b.text) \
        and not _art_label(a.text) and a.page == b.page == L[i + 2].page and not vertical(a.box) and not vertical(b.box) \
        and 0 < b.box[1] - a.box[1] <= TITLE_REACH * a.height and abs(a.box[0] - b.box[0]) <= TITLE_ALIGN * a.height \
        and abs(a.box[0] - L[i + 2].box[0]) <= TITLE_ALIGN * a.height and _prose(L[i + 2].text)


def _prose(t: str) -> bool:
    """A line of running text: several words, most of them in lower case (a table row, a caption or a title is not)."""
    words = t.split()
    return len(words) >= PROSE_MIN_WORDS and not HEADING.match(t) \
        and sum(w[:1].islower() for w in words) >= PROSE_LOWER_SHARE * len(words)


def _headings(L: list[Line], lo: int, hi: int) -> list[tuple[int, int | None, str]]:
    """(index, level, name) of each "Level N: Name" heading of the region."""
    out = []
    for i in range(lo, hi):
        m = HEADING.match(L[i].text)
        if m and not vertical(L[i].box):
            junk = HEADING_JUNK.match(m.group(2))  # "Leve: 7: Beguiling Twist": the level is read as part of the name
            name = HEADING_JUNK.sub("", m.group(2)).strip()
            if sum(c.isalpha() for c in name) >= HEADING_MIN_LETTERS:
                out.append((i, _level(m.group(1)) or (_level(re.sub(r"\D", "", junk.group(0))) if junk else None), name))
    return out


def _listed(L: list[Line], lo: int, hi: int) -> list[str]:
    """The subclass names the chapter's introduction lists ("This section presents the Abjurer, Diviner, Evoker, and
    Illusionist subclasses."), as it prints them."""
    text = _join_text([l.text.strip() for l in L[lo:hi] if not vertical(l.box)])
    m = INTRO_NAMES.search(text)
    return [n.strip() for n in NAME_LIST_SPLIT.split(m.group(1)) if n.strip()] if m else []


def _named(printed: str, listed: list[str], taken: set[str]) -> tuple[str, Check | None]:
    """The subclass's name: the introduction's spelling of the listed name its printed title is closest to (the title
    over the art is the one the OCR misreads: "Oath of Glry"), with a passing `name-repaired` check when they differ."""
    printed = printed.strip()
    title = tidy_case(printed)
    best = max((n for n in listed if n not in taken), key=lambda n: fuzz.ratio(squash(n), squash(title)), default=None)
    if best is None or fuzz.ratio(squash(best), squash(title)) < LISTED_MATCH:
        return title, None
    taken.add(best)
    if squash(best) == squash(title):
        return best, None
    return best, Check("name-repaired", True, f"{printed!r} -> {best!r} (named in the chapter's introduction)")


def _region_end(L: list[Line], lo: int, stop: int, last_class: bool) -> int:
    """Where the subclasses of a chapter end: the chapter's stop, or, for the book's last class (whose stop is the
    book's end), the end of the page of its last feature heading."""
    if not last_class:
        return stop
    heads = _headings(L, lo, stop)
    if not heads:
        return lo
    page = L[heads[-1][0]].page
    return max(i for i in range(lo, stop) if L[i].page == page) + 1


def _starts(L: list[Line], lo: int, heads: list[tuple[int, int | None, str]]) -> list[int]:
    """The index of each subclass's name in the region. In the gap before a feature heading, the first title block
    (name, tagline, prose) is a subclass's, when the heading's level does not rise above the heading before it."""
    out = []
    for g, (at, lvl, _) in enumerate(heads):
        prev = heads[g - 1][1] if g else None
        if lvl is not None and prev is not None and lvl > prev:
            continue
        hit = [i for i in range(heads[g - 1][0] + 1 if g else lo, at) if _title_pair(L, i, at)]
        if hit:
            out.append(hit[0])
    return out


def find_subclasses(body: list[Line], ctx: ParseContext) -> list[Subclass2024Span]:
    """Every subclass of the book, in print order, with the class chapter that prints it."""
    spans = find_classes(body, ctx)
    out: list[Subclass2024Span] = []
    for k, c in enumerate(spans):
        L = c.L
        hi = _region_end(L, c.end, c.stop, k + 1 == len(spans))
        heads = _headings(L, c.end, hi)
        starts = _starts(L, c.end, heads)
        listed = _listed(L, c.end, heads[0][0]) if starts else []
        taken: set[str] = set()
        for n, s in enumerate(starts):
            nxt = starts[n + 1] if n + 1 < len(starts) else hi
            end = _cut_labels(L, nxt, s) if n + 1 < len(starts) else nxt
            own = [h for h in heads if s < h[0] < end]
            if own:
                name, repaired = _named(L[s].text, listed, taken)
                out.append(Subclass2024Span(L, s, end, name, c.cls, own, repaired))
    return out


def _entries(span: Subclass2024Span) -> list[dict]:
    L = span.L
    out = []
    for k, (i, _, name) in enumerate(span.heads):
        stop = span.heads[k + 1][0] if k + 1 < len(span.heads) else span.end
        body = [l for l in L[i + 1:stop] if not vertical(l.box) and not _caption(l.text)]
        out.append({"type": "entries", "name": subclass._tidy_case(name), "entries": _paragraphs(body) if body else []})
    return out


def _ref(feature: str, cls: str, src: str, short: str, level: int) -> str:
    return f"{feature}|{cls}|{src}|{short}|{src}|{level}"


def _level_state(text: str) -> str:
    """How a feature heading's level was read: as printed digits, through the OCR digit-noise table ("Level s" is 5,
    "Level 1o" is 10), or not at all ("Level: Name")."""
    m = HEADING.match(text)
    if not m:
        return LEVEL_MISSING
    junk = HEADING_JUNK.match(m.group(2))
    for token in (m.group(1), re.sub(r"\D", "", junk.group(0)) if junk else ""):
        if token.isdigit() and _level(token) is not None:
            return LEVEL_CLEAN
    return LEVEL_NOISY if _level(m.group(1)) is not None else LEVEL_MISSING


def read_subclass(span: Subclass2024Span, ctx: ParseContext) -> Parsed:
    src = ctx.source  # a 2024 ref names the book it is printed in, in both source slots
    cls, name = span.cls, span.name
    short = subclass._short_name(name, cls)
    levels: list[int] = []  # a level the OCR lost is the one of the heading before it (the check names it)
    for _, lv, _ in span.heads:
        levels.append(lv or (levels[-1] if levels else 0))
    first = min(lv for lv in levels if lv) if any(levels) else 0
    refs = [_ref(name, cls, src, short, first)] if first else []  # (no level read at all: no ref, never "|0")
    top = first  # the first level's features are held by the subclass-named ref; a later heading at the first
    for (_, _, feature), lv in zip(span.heads, levels):  # level (printed after a higher one) is its own ref
        if lv and (lv != first or top > first):
            refs.append(_ref(subclass._tidy_case(feature), cls, src, short, lv))
        top = max(top, lv)
    doubtful = []
    for (i, _, feature), lv in zip(span.heads, levels):
        state = _level_state(span.L[i].text)
        if state != LEVEL_CLEAN:
            doubtful.append(f"{feature!r} ({state}: {span.L[i].text.strip()!r}, ref level {lv or 'none'})")
    lines = span.L[span.start:span.end]
    fields = {
        "className": cls, "classSource": src, "shortName": short,
        "subclassFeatures": refs,
        "entries": _entries(span) or None,
    }
    p = Parsed(type=EntityType.SUBCLASS, name=name, fields=fields, text="\n".join(l.text for l in lines), lines=lines)
    p.checks = [subclass._parent_known(fields), subclass._levels_match(fields, SUBCLASS_LEVELS_2024)] \
        + [Check(LEVEL_CHECK, not doubtful, "feature levels not read cleanly: " + "; ".join(doubtful) if doubtful else "")] \
        + ([span.repaired] if span.repaired else [])
    return p


class Subclass2024Layout:
    entity_type = EntityType.SUBCLASS
    system = GameSystem.DND5E_2024
    ART_LABEL = ART_LABEL
    TITLE_MAX_WORDS = TITLE_MAX_WORDS
    TITLE_FORBIDDEN = TITLE_FORBIDDEN
    TITLE_REACH = TITLE_REACH
    LEVEL_WORD = LEVEL_WORD
    LEVEL_CHECK = LEVEL_CHECK
    LEVEL_CLEAN = LEVEL_CLEAN
    LEVEL_NOISY = LEVEL_NOISY
    LEVEL_MISSING = LEVEL_MISSING
    TITLE_SMALL_WORDS = TITLE_SMALL_WORDS
    TITLE_ALIGN = TITLE_ALIGN
    PROSE_MIN_WORDS = PROSE_MIN_WORDS
    PROSE_LOWER_SHARE = PROSE_LOWER_SHARE
    INTRO_NAMES = INTRO_NAMES
    NAME_LIST_SPLIT = NAME_LIST_SPLIT
    LISTED_MATCH = LISTED_MATCH
    SUBCLASS_LEVELS_2024 = SUBCLASS_LEVELS_2024
    HEADING = HEADING
    HEADING_JUNK = HEADING_JUNK
    HEADING_MIN_LETTERS = HEADING_MIN_LETTERS

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return [Block(s.start, s.end, s.L[s.start:s.end], {"span": s}) for s in find_subclasses(body, ctx)]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(read_subclass(block.meta["span"], ctx))]


register(Subclass2024Layout())
