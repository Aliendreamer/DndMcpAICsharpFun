"""What stands beside a record's own words: a sidebar becomes a rule of its own, a quote or a caption an aside."""
from __future__ import annotations

import re

from .book import Book
from .model import ASIDES, Kind, Record, is_title, words
from .talents import is_box

_OF_SIDEBARS = (Kind.STAT_BLOCK, Kind.TERM)  # kinds whose sidebar is the record itself
_FIELD = "asides"


def set_apart(book: Book) -> None:
    for record in list(book.records):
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
