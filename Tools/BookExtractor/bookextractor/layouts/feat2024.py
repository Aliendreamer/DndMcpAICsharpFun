"""2024 layout of feats (the 2024 Player's Handbook).

A feat opens with its NAME line, then a category line: "Origin Feat", "General Feat (Prerequisite: Level 4+)",
"Fighting Style Feat (Prerequisite: Fighting Style Feature)" or "Epic Boon Feat (Prerequisite: Level 19+)". Its text
is "You gain the following benefits." and named benefit paragraphs ("Initiative Proficiency. When you ..."), or one
plain paragraph. A feat runs to the next feat's name line, or to an all-capitals table title. The category stays in the
text (FeatFields has no key for it), a printed prerequisite goes through the 2014 prerequisite reader, and `entries` and
`ability` have the shape of the 2014 feats. The index table of the feats chapter ("Lucky   Origin") has no category
line of its own and yields nothing."""
from __future__ import annotations

import re

from ..builder import EntityBuilder
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, Parsed, feat
from ..parsers.charcommon import SENTENCE_END, indented, vertical
from ..parsers.text import join_text
from ..parsers.race import tidy_case
from ..systems import GameSystem
from . import Block, register

CATEGORIES = ("Origin Feat", "General Feat", "Fighting Style Feat", "Epic Boon Feat")
CATEGORY_CODES = {"origin": "O", "general": "G", "fightingstyle": "FS", "epicboon": "EB"}  # squashed label -> code
# the category line, with the prerequisite printed in its parentheses
CATEGORY_LINE = re.compile(r"^(" + "|".join(re.escape(c) for c in CATEGORIES) + r")\s*(?:\(?\s*(prerequisites?\b.*?)\)?)?\s*$", re.I)
NAME_BANG = re.compile(r"(?<=\s)!(?=[a-z])")  # OCR reads the capital I of "Irresistible" as "!"
PREREQ_LABEL = re.compile(r"^prerequisites?\s*[:;.]?\s*", re.I)  # "Prerequisite: " inside the parentheses
PREREQ_LEVEL = re.compile(r"\blevel\s*(\d+)\s*\+", re.I)  # "Level 4+"
PREREQ_SCORE = re.compile(r"(\d+)\s*\+")  # "Strength 13+"
INTRO = re.compile(r"^you gain the following benefits?\.?$", re.I)  # the line before the named benefits
BENEFIT = re.compile(r"^([A-Z][A-Za-z0-9'’-]*(?:\s+[A-Za-z0-9'’-]+){0,3})\.\s+(\S.*)$")  # "Initiative Swap. Imm..."
TITLE_MIN_WORDS = 2  # an all-capitals table title ("FAST CRAFTING") has at least this many words
PREREQ_OPEN_LINES = 1  # lines after the category line a parenthesis left open may be closed in


def _category(t: str) -> tuple[str, str | None] | None:
    """(the CATEGORIES entry, the printed prerequisite or None) of a category line, None when it is not one."""
    m = CATEGORY_LINE.match(t.strip())
    if not m:
        return None
    label = next(c for c in CATEGORIES if c.lower() == m.group(1).lower())
    return label, (PREREQ_LABEL.sub("", m.group(2)).strip() or None) if m.group(2) is not None else None


def category_code(label: str) -> str:
    return CATEGORY_CODES[re.sub(r"[^a-z]", "", label.lower().removesuffix("feat"))]


def _prerequisite_text(printed: str) -> str:
    """The printed 2024 prerequisite ("Level 4+, Strength 13+") in the words the 2014 reader understands."""
    t = PREREQ_LEVEL.sub(lambda m: f"{m.group(1)}th level", printed)
    return PREREQ_SCORE.sub(lambda m: f"{m.group(1)} or higher", t)


def _is_title(l: Line) -> bool:
    """An all-capitals table title ("FAST CRAFTING") ends the feat above it."""
    t = l.text.strip()
    return len(t.split()) >= TITLE_MIN_WORDS and t.isupper() and not vertical(l.box)


def _entries_2024(body: list[Line], start: int, end: int) -> list:
    """The feat's paragraphs: a named benefit is an `entries` object, any other paragraph a string."""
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
        if not raw or vertical(body[j].box):
            continue
        if INTRO.match(raw):
            prev = raw
            continue
        m = BENEFIT.match(raw)
        if m and indented(body, j):
            flush()
            name, raw = m.group(1), m.group(2)
        elif para and prev.endswith(SENTENCE_END) and indented(body, j):
            flush()
        para.append(raw)
        prev = raw
    flush()
    return out


def _flat(entries: list) -> str:
    return " ".join(x if isinstance(x, str) else " ".join(x["entries"]) for x in entries)


def read_feat_2024(body: list[Line], head: int, end: int) -> Parsed:
    """The feat whose name line is `body[head]` (its category line `body[head + 1]`), ending before `end`."""
    label, printed = _category(body[head + 1].text) or (CATEGORIES[0], None)
    start = head + 2
    if printed is None and body[head + 1].text.count("(") > body[head + 1].text.count(")") \
            and start < end:  # a prerequisite wrapped onto the next line
        printed = PREREQ_LABEL.sub("", (body[head + 1].text.split("(", 1)[1] + " " + body[start].text).strip(" )"))
        start += PREREQ_OPEN_LINES
    fields: dict = {}  # the category stays in the text: FeatFields has no key for it
    if printed:
        fields["prerequisite"] = feat.parse_prerequisite(_prerequisite_text(printed))[0] or None
    entries = _entries_2024(body, start, end)
    ability = feat.ability_grant(_flat(entries))
    if ability:
        fields["ability"] = ability
    fields["entries"] = entries or None
    lines = body[head:end]
    p = Parsed(type=EntityType.FEAT, name=tidy_case(NAME_BANG.sub("I", body[head].text.strip())), fields=fields,
               text="\n".join(l.text for l in lines), lines=lines)
    p.checks = feat.feat_checks(fields, None if not printed else "Prerequisite: " + _prerequisite_text(printed))
    return p


class Feat2024Layout:
    entity_type = EntityType.FEAT
    system = GameSystem.DND5E_2024
    CATEGORIES = CATEGORIES
    CATEGORY_CODES = CATEGORY_CODES
    CATEGORY_LINE = CATEGORY_LINE
    NAME_BANG = NAME_BANG
    PREREQ_LABEL = PREREQ_LABEL
    PREREQ_LEVEL = PREREQ_LEVEL
    PREREQ_SCORE = PREREQ_SCORE
    INTRO = INTRO
    BENEFIT = BENEFIT
    TITLE_MIN_WORDS = TITLE_MIN_WORDS
    PREREQ_OPEN_LINES = PREREQ_OPEN_LINES

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        """Each feat from its name line to the next feat's name line (or an all-capitals title)."""
        heads = [i - 1 for i in range(1, len(body))
                 if _category(body[i].text) and not _category(body[i - 1].text) and not vertical(body[i].box)]
        blocks: list[Block] = []
        for k, h in enumerate(heads):
            stop = heads[k + 1] if k + 1 < len(heads) else len(body)
            end = next((j for j in range(h + 2, stop) if _is_title(body[j])), stop)
            blocks.append(Block(h, end, body[h:end], {"L": body}))
        return blocks

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(read_feat_2024(block.meta["L"], block.start, block.end))]


register(Feat2024Layout())
