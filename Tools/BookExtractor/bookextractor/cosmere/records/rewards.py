"""Rewards: the examples of each category, and the tables of rewards by tier."""
from __future__ import annotations

import re
from enum import StrEnum

from .book import Book
from .model import EMPTY_CELL, Dropped, Kind, Record, camel, text_of
from .sections import Section


class Heading(StrEnum):
    CATEGORIES = "Reward Categories"
    BY_TIER = "by Tier"


class Column(StrEnum):
    TIER = "pc tier"


_EXAMPLE = re.compile(r"^Example [A-Z]\w+: (.+)$")


def reward(section: Section, book: Book) -> list[Record]:
    path = section.path
    if Heading.CATEGORIES not in path[:-1]:
        return []
    category = path[path.index(Heading.CATEGORIES) + 1]
    example = _EXAMPLE.match(path[-1])
    blocks = book.free(section.blocks)
    tables = [b for b in blocks if "table" in b and b["table"]["rows"][0][0].casefold() == Column.TIER]
    # a table by tier is the category's, wherever the page's layout puts it
    own = [b for b in tables if not example or b["table"]["title"].endswith(Heading.BY_TIER)]
    made = []
    for block in own:
        name = block["table"]["title"] or f"{category} by Tier"
        made.append(Record(Kind.REWARD, name, [category], [block], text=text_of([block]),
                           fields={"tiers": _tiers(block)}))
    if example:
        rest = [b for b in blocks if b not in own]
        theirs = [b for b in rest if b in tables]
        fields = {"tiers": [row for b in theirs for row in _tiers(b)]} if theirs else {}
        if rest:
            record = Record(Kind.REWARD, example[1], [category], rest, fields=fields, text=text_of(rest, path[-1]))
            record.drop(Dropped.PRINTED_LABEL, path[-1].removesuffix(example[1]))
            made.append(record)
    return made


def _tiers(block: dict) -> list[dict]:
    header, *rows = block["table"]["rows"]
    return [{camel(column): cell for column, cell in zip(header, row) if column and cell and cell != EMPTY_CELL}
            for row in rows]
