"""Heroic paths, their specialties, Radiant orders and surges: a chapter's or a part's words, and their talents."""
from __future__ import annotations

import re
from enum import StrEnum

from .book import Book
from .model import ATTRIBUTES, Chapter, Check, Dropped, Kind, Record, is_title, plain, text_of, unstarred
from .sections import Section


class Heading(StrEnum):
    HEROIC_PATH = "Heroic Path"
    RADIANT_PATH = "Radiant Path"
    RADIANT_ORDER = "Radiant Order"
    IDEAL = "Ideal"


class Column(StrEnum):
    """Columns of the tables that sum up the paths and the orders, in lower case."""
    PATH = "path"
    SPECIALTIES = "specialties"
    STARTING_SKILL = "starting skill"
    ORDER = "order"
    SPREN = "spren"
    SURGES = "surges"
    PHILOSOPHY = "philosophy"


_SPECIALTY = re.compile(r"^(.+?) (Specialty|Talents)$")
_NOT_A_SPECIALTY = (" Key Talents", " Bond Talents")


def _row(book: Book, first: Column, needed: Column, name: str) -> dict:
    """The row about a name in the table that has these columns; empty when there is none."""
    for _, block in book.tables():
        rows = block["table"]["rows"]
        header = [c.casefold() for c in rows[0]]
        if header[0] == first and needed in header:
            for row in rows[1:]:
                if plain(row[0]) in (plain(name), f"{plain(name)}s"):
                    return dict(zip(header, map(unstarred, row)))
    return {}


def _chapters(book: Book, *titles: Heading) -> set[str]:
    """The chapters that open with one of these lines under their title."""
    return {s.path[0] for s in book.sections if len(s.path) == 2 and s.name in titles}


def _talents(book: Book, *place: str) -> list[Record]:
    wanted = [plain(p) for p in place]
    return [t for t in book.of(Kind.TALENT) if [plain(p) for p in t.place[:len(wanted)]] == wanted]


def _named(talents: list[Record]) -> list[str]:
    return [t.name for t in talents]


def specialty(section: Section, book: Book) -> list[Record]:
    path = section.path
    made = _SPECIALTY.match(path[-1])
    if len(path) != 2 or not made or path[-1].endswith(_NOT_A_SPECIALTY) \
            or path[0] not in _chapters(book, Heading.HEROIC_PATH):
        return []
    name = made[1]
    trees = [s for s in book.sections if len(s.path) == 2 and s.path[0] == path[0] and plain(s.name) == plain(name)]
    blocks = [b for s in [section, *trees] for b in book.within(s)]
    if not blocks:
        return []
    return [Record(Kind.SPECIALTY, name, [path[0]], blocks, text=text_of(blocks, name),
                   fields={"talents": _named(_talents(book, path[0], name))})]


def surge(section: Section, book: Book) -> list[Record]:
    name = section.path[-1]
    if len(section.path) != 2 or plain(section.path[0]) != Chapter.SURGES \
            or not any(s.name == f"{name} Surge" for s in section.walk()):
        return []
    blocks = book.within(section)
    if not blocks:
        return []
    found = (re.search("|".join(ATTRIBUTES), s.name, re.I) for s in section.children)
    attribute = next((m[0].capitalize() for m in found if m), None)
    said = next((b["page"] for b in blocks if not is_title(b)), 0)  # not the list on the chapter's first page
    # each tree's page prints the surge's attribute under its title: a field, no part of the words
    labels = [b for b in blocks if is_title(b) and b["text"].capitalize() in ATTRIBUTES]
    record = Record(Kind.SURGE, name, [section.path[0]], blocks,
                    text=text_of([b for b in blocks if b not in labels], name),
                    fields={"talents": _named(_talents(book, name))}, page=said)
    for label in labels:
        record.drop(Dropped.PRINTED_LABEL, label["text"])
    if attribute:
        record.fields["attribute"] = attribute
    else:
        record.ask(Check.COMPLETE, "the surge's attribute was not found")
    return [record]


def order(section: Section, book: Book) -> list[Record]:
    name = section.path[0]
    if len(section.path) != 1 or name not in _chapters(book, Heading.RADIANT_PATH, Heading.RADIANT_ORDER):
        return []
    ideals = []
    for part in section.walk():
        free = book.free(part.blocks)  # a talent named after an ideal has taken its words
        if Heading.IDEAL in part.name and any(b["style"] in ("body", "flavour") for b in free):
            # not every ideal has words that are the same for all who speak it
            ideals.append({"ideal": part.name,
                           "words": "\n".join(b["text"] for b in free if b["style"] == "flavour")})
    blocks = book.within(section)
    if not blocks:
        return []
    record = Record(Kind.ORDER, name, [], blocks, text=text_of(blocks, name))
    row = _row(book, Column.ORDER, Column.SURGES, name)
    if row.get(Column.SPREN) and row.get(Column.SURGES):
        record.fields = {"spren": row[Column.SPREN],
                         "surges": [s for s in re.split(r"\s+and\s+|,\s*", row[Column.SURGES]) if s],
                         "philosophy": row.get(Column.PHILOSOPHY, "")}
    else:
        record.ask(Check.COMPLETE, "the order's spren and surges were not found in the table of orders")
    record.fields |= {"ideals": ideals, "talents": _named(_talents(book, name))}
    return [record]


def heroic(section: Section, book: Book) -> list[Record]:
    name = section.path[0]
    if len(section.path) != 1 or name not in _chapters(book, Heading.HEROIC_PATH):
        return []
    blocks = book.within(section)
    if not blocks:
        return []
    record = Record(Kind.PATH, name, [], blocks, text=text_of(blocks, name))
    row = _row(book, Column.PATH, Column.STARTING_SKILL, name)
    if row.get(Column.STARTING_SKILL):
        record.fields["startingSkill"] = row[Column.STARTING_SKILL]
        record.fields["specialties"] = row.get(Column.SPECIALTIES, "").split()
    else:
        record.ask(Check.COMPLETE, "the path's starting skill was not found in the table of paths")
    talents = _talents(book, name)
    keys = [t for t in talents if t.fields["keyTalent"] == "yes"]
    if len(keys) == 1:
        record.fields["keyTalent"] = keys[0].name
    else:
        record.ask(Check.NAME, f"{len(keys)} records of the path's key talent")
    record.fields["talents"] = _named(talents)
    return [record]


def check_specialties(book: Book) -> None:
    """Each specialty that the table of paths names has a record."""
    known = {(plain(r.place[0]), plain(r.name)) for r in book.of(Kind.SPECIALTY)}
    for path in book.of(Kind.PATH):
        for name in path.fields.get("specialties", []):
            if (plain(path.name), plain(name)) not in known:
                path.ask(Check.NAME, f"no record of the specialty {name}")

