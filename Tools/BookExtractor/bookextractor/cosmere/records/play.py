"""What happens in play: conditions, actions, damage types and injuries; and the tables of no other kind."""
from __future__ import annotations

import re
from collections import Counter
from enum import StrEnum

from .book import Book
from .model import SYMBOL, Kind, Record, is_title, text_of, words
from .sections import Section


class Heading(StrEnum):
    CONDITIONS = "Conditions"
    DAMAGE_TYPES = "Damage Types"


class Column(StrEnum):
    INJURY_ROLL = "injury roll"


_ACTION = re.compile(rf"^(.+?) \({SYMBOL}(?: *\*)?\)$")
_RUN_IN = re.compile(r"^([A-Z][a-z]+)\. +(.+)$", re.S)


def condition(section: Section, book: Book) -> list[Record]:
    if len(section.path) < 2 or section.path[-2] != Heading.CONDITIONS:
        return []
    blocks = book.within(section)
    return [Record(Kind.CONDITION, section.name, [], blocks, text=text_of(blocks, section.name))] if blocks else []


def action(section: Section, book: Book) -> list[Record]:
    made = _ACTION.match(section.name)
    blocks = book.within(section) if made else []
    if not blocks:
        return []
    return [Record(Kind.ACTION, made[1], [], blocks, text=text_of(blocks, section.name), fields={"cost": made[2]})]


def damage_type(section: Section, book: Book) -> list[Record]:
    """Each type is a paragraph that opens with its name."""
    if section.name != Heading.DAMAGE_TYPES:
        return []
    found = ((b, _RUN_IN.match(b["text"])) for b in book.free(section.blocks) if not is_title(b))
    return [Record(Kind.DAMAGE_TYPE, m[1], [], [b], text=m[2]) for b, m in found if m]


def injury(section: Section, book: Book) -> list[Record]:
    """A row of the table of injury rolls; what it says opens with the injury's name."""
    made = []
    for block in book.free(section.blocks):
        table = block.get("table")
        if not table or table["rows"][0][0].casefold() != Column.INJURY_ROLL:
            continue
        book.row_tables.add(block["id"])
        for row in table["rows"][1:]:
            name, _, said = row[-1].partition(". ")
            # the books have more than one such table, and a place tells their rows apart
            made.append(Record(Kind.INJURY, name.rstrip("."), [table["title"] or section.name], [], shown=[block],
                               text=said, fields={"injuryRoll": row[0]}))
    return made


def table(section: Section, book: Book) -> list[Record]:
    """A table no other kind has taken. Words around it keep it in their rule too; alone, it is this record's."""
    free = book.free(section.blocks)
    tables = [b for b in free if "table" in b and b["id"] not in book.row_tables]
    alone = all("table" in b or is_title(b) for b in free)
    made = []
    heads = Counter(b["table"]["rows"][0][0] for b in tables if not b["table"]["title"])
    for block in tables:
        rows = block["table"]["rows"]
        untitled = f"{section.name}: {rows[0][0]}" if len(tables) > 1 else section.name
        if heads[rows[0][0]] > 1:  # the parts of one long list: named by where each starts and ends
            untitled = f"{section.name}: {rows[1][0]} to {rows[-1][0]}"
        owned, shown = ([block], []) if alone else ([], [block])
        notes = [b for b in free if _is_footnote(b, block)]
        (owned if alone else shown).extend(notes)
        made.append(Record(Kind.TABLE, block["table"]["title"] or untitled, list(section.path), owned, shown=shown,
                           text="\n".join([words(block), *(words(n) for n in notes)]), fields={"rows": rows}))
    return made


def _is_footnote(note: dict, table: dict) -> bool:
    """A note with a star right under a table is the table's too."""
    x0, top, x1, _ = note["box"]
    return note["text"].startswith("*") and note["page"] == table["page"] \
        and -2 <= top - table["box"][3] <= 12 and table["box"][0] < x1 and x0 < table["box"][2]
