"""Ancestries, singer forms and cultures."""
from __future__ import annotations

import re
from enum import StrEnum

from .book import Book
from .model import Check, Kind, Record, is_title, text_of
from .sections import Section


class Heading(StrEnum):
    ANCESTRY = "Ancestry"  # also how the name of one ancestry ends
    FORMS = "Forms of "
    EXPERTISE = "Expertise"
    NAMES = "Names"


_BENEFIT = re.compile(r"^(?P<name>[^.()]{2,60}) \(Level (?P<levels>[^)]*)\)\. (?P<text>.+)$", re.S)


def ancestry(section: Section, book: Book) -> list[Record]:
    path = section.path
    if len(path) < 2 or path[-2] != Heading.ANCESTRY or not path[-1].endswith(f" {Heading.ANCESTRY}"):
        return []
    blocks = book.within(section)
    if not blocks:
        return []
    name = path[-1].removesuffix(f" {Heading.ANCESTRY}")
    found = (_BENEFIT.match(b["text"]) for b in blocks)
    benefits = [{"name": m["name"], "levels": [int(n) for n in re.findall(r"\d+", m["levels"])], "text": m["text"]}
                for m in found if m]
    record = Record(Kind.ANCESTRY, name, [], blocks, text=text_of(blocks, path[-1]), fields={"benefits": benefits})
    if not benefits:
        record.ask(Check.COMPLETE, "no benefit with its level was found")
    return [record]


def singer_form(section: Section, book: Book) -> list[Record]:
    path = section.path
    if len(path) < 3 or not path[-2].startswith(Heading.FORMS):
        return []
    blocks = book.within(section)
    if not blocks:
        return []
    flavour = [b for b in blocks if b["style"] == "flavour"]
    body = [b for b in blocks if b not in flavour and b["style"] != "caption"]
    ancestry_name = path[-3].split()[0]  # "Singer forms"
    return [Record(Kind.SINGER_FORM, path[-1], [ancestry_name, path[-2]], blocks, text=text_of(body, path[-1]),
                   fields={"talent": path[-2], "flavour": "\n".join(b["text"] for b in flavour)})]


def culture(section: Section, book: Book) -> list[Record]:
    """A culture is what has an expertise of its own name."""
    name = section.name
    parts = {s.name: s for s in section.children}
    short = name.removeprefix("The ")  # "The Flats" has a "Flats Expertise"
    expertise = parts.get(f"{name} {Heading.EXPERTISE}") or parts.get(f"{short} {Heading.EXPERTISE}")
    if not expertise:
        return []
    blocks = book.within(section)
    if not blocks:
        return []
    record = Record(Kind.CULTURE, name, [], blocks, text=text_of(blocks, name))
    said = _body(expertise)
    if said:
        record.fields["expertise"] = said
    else:
        record.ask(Check.COMPLETE, "the culture's expertise has no words")
    listed = parts.get(f"{name} {Heading.NAMES}") or parts.get(f"{short} {Heading.NAMES}")
    if listed:
        record.fields["names"] = [n.strip(" .") for n in _body(listed).split(",") if n.strip(" .")]
    return [record]


def _body(section: Section) -> str:
    return "\n".join(b["text"] for b in section.blocks if not is_title(b) and b["style"] != "caption")
