"""What stands beside a record's own words: a sidebar becomes a rule of its own, a quote or a caption an aside."""
from __future__ import annotations

import re

from .book import Book
from .model import ASIDES, Kind, Record, is_title, words
from .talents import is_box

_OF_SIDEBARS = (Kind.STAT_BLOCK, Kind.TERM)  # kinds whose sidebar is the record itself
_FIELD = "asides"
_SENTENCE = 40  # characters of a line of running words
_END_MARKS = (".", "!", "?", ":", "”", ")", "]")


def set_apart(book: Book) -> list[dict]:
    """Returns the words of diagrams, which are taken from their records."""
    labels = []
    for record in list(book.records):
        if record.kind not in _OF_SIDEBARS:
            found = [b for b in record.owned if _is_label(b)]
            for block in found:
                _take(book, record, block)
            labels += found
            if found and not (record.owned or record.shown):
                book.records.remove(record)
                continue
        if not any(map(_is_body, record.owned)):
            continue  # nothing to stand beside: these words are the record
        if record.kind not in _OF_SIDEBARS:
            for block in [b for b in record.owned if _is_sidebar(b)]:
                _own_rule(book, record, block)
        beside = [b for b in record.owned if _is_aside(b)]
        if beside:
            record.fields[_FIELD] = [words(b) for b in beside]
            for block in beside:
                record.text = _without(record.text, words(block))
    return labels


def _is_label(block: dict) -> bool:
    """A word of a diagram, a column's title or the like: short lines that end nothing, no talent's box, and set
    in the type of boxes. A line in the book's or a hand's type is a banner's title, a greeting or a signature."""
    return block["kind"] == "sidebar" and not is_box(block) and not block.get("prose") and not any(
        len(line) >= _SENTENCE or line.endswith(_END_MARKS) for line in map(str.strip, block["text"].split("\n")))


def _take(book: Book, record: Record, block: dict) -> None:
    record.owned.remove(block)
    del book.holder[block["id"]]
    record.text = _without(record.text, words(block))
    said = [b["page"] for b in record.owned if not is_title(b)] or [b["page"] for b in [*record.owned, *record.shown]]
    if said and record.page not in said:
        record.page = said[0]


def _is_aside(block: dict) -> bool:
    return block["kind"] == "caption" or block["style"] in ASIDES


def _is_body(block: dict) -> bool:
    return block["kind"] != "sidebar" and not is_title(block) and not _is_aside(block)


def _is_sidebar(block: dict) -> bool:
    """A sidebar with a title and words; one line alone is a column's title, and a tree's box is its talent."""
    return block["kind"] == "sidebar" and not is_box(block) and "\n" in block["text"].strip()


def _own_rule(book: Book, record: Record, block: dict) -> None:
    title, _, said = block["text"].strip().partition("\n")
    # a talent's sidebar is its group's, not the talent's
    place = list(record.place) if record.kind == Kind.TALENT else [*record.place, record.name]
    record.owned.remove(block)
    record.text = _without(record.text, words(block))
    record.page = record.owned[0]["page"]
    book.add(Record(Kind.RULE, title, place, [block], text=said))


def _without(text: str, said: str) -> str:
    """The text without these whole lines."""
    return re.sub(rf"(?<![^\n]){re.escape(said)}(?![^\n])\n?", "", text, count=1).strip("\n")
