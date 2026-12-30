"""Attributes, skills, expertises and the table of levels."""
from __future__ import annotations

import re
from enum import StrEnum

from .book import Book
from .model import ATTRIBUTES, Check, Kind, Record, camel, text_of
from .sections import Section


class Heading(StrEnum):
    ATTRIBUTES = "Attributes"
    EXPERTISE_CATEGORIES = "Expertise Categories"
    EXPERTISES = "Expertises"  # how a category's name ends


class Column(StrEnum):
    """Columns of the table of levels, in lower case."""
    TIER = "tier"
    LEVEL = "character level"


_SKILL = re.compile(rf"^(.+) \(({'|'.join(ATTRIBUTES)})\)$")
_LEVELS = tuple(str(n) for n in range(1, 21)) + ("21+",)
_OF_A_BLOCK = ("features", "actions")  # headings of a stat block's parts, in lower case


def _record(kind: Kind, name: str, blocks: list[dict], title: str, fields: dict | None = None) -> list[Record]:
    return [Record(kind, name, [], blocks, text=text_of(blocks, title), fields=fields or {})] if blocks else []


def attribute(section: Section, book: Book) -> list[Record]:
    path = section.path
    if len(path) < 2 or path[-2] != Heading.ATTRIBUTES or path[-1] not in ATTRIBUTES:
        return []
    return _record(Kind.ATTRIBUTE, path[-1], book.within(section), path[-1])


def module(section: Section, book: Book) -> list[Record]:
    """A part headed like a skill that has features or actions of its own gives them to a stat block: it is one
    rule with all under it."""
    if not _SKILL.match(section.name) or not any(c.name.casefold() in _OF_A_BLOCK for c in section.children):
        return []
    blocks = book.within(section)
    return [Record(Kind.RULE, section.name, list(section.path[:-1]), blocks,
                   text=text_of(blocks, section.name))] if blocks else []


def skill(section: Section, book: Book) -> list[Record]:
    """A table under a skill is its own record: the book sets examples of all skills there."""
    made = _SKILL.match(section.name)
    if not made:
        return []
    blocks = [b for b in book.within(section) if "table" not in b]
    return _record(Kind.SKILL, made[1], blocks, section.name, {"attribute": made[2]})


def expertise(section: Section, book: Book) -> list[Record]:
    path = section.path
    if len(path) < 2 or path[-2] != Heading.EXPERTISE_CATEGORIES or not path[-1].endswith(Heading.EXPERTISES):
        return []
    return _record(Kind.EXPERTISE, path[-1], book.within(section), path[-1])


def level_table(section: Section, book: Book) -> list[Record]:
    made = []
    for block in book.free(section.blocks):
        table = block.get("table")
        header = [c.casefold() for c in table["rows"][0]] if table else []
        if Column.LEVEL in header:
            made.append(_levels(block, header))
    return made


def _levels(block: dict, header: list[str]) -> Record:
    rows = [dict(zip(header, row)) for row in block["table"]["rows"][1:]]
    # a cell that stands once beside several rows belongs to no one of them
    merged = Column.TIER in header and any(not row.get(Column.TIER) for row in rows)
    levels = [{camel(c): v for c, v in row.items() if v and not (merged and c == Column.TIER)} for row in rows]
    name = block["table"]["title"] or block["headings"][-1]
    record = Record(Kind.LEVEL_TABLE, name, [], [block], text=text_of([block]), fields={"levels": levels})
    if merged:
        record.ask(Check.COMPLETE, "the tier is printed once for several levels and is in no row")
    for row in rows:
        for column, printed in zip(header, block["table"]["rows"][0]):
            if column and not row.get(column) and not (merged and column == Column.TIER):
                record.ask(Check.COMPLETE, f"level {row.get(Column.LEVEL)} has no value for {printed}")
    for level in _LEVELS:
        if level not in {row.get(Column.LEVEL) for row in rows}:
            record.ask(Check.COMPLETE, f"no row for level {level}")
    return record
