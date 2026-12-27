"""Sections that are no other kind of record: rules, with all they hold."""
from __future__ import annotations

from .book import Book
from .model import Kind, Record, text_of
from .sections import Section


def rule(section: Section, book: Book) -> list[Record]:
    blocks = book.free(section.blocks)
    if not blocks:
        return []
    return [Record(Kind.RULE, section.name, list(section.path[:-1]), blocks, text=text_of(blocks, section.name))]
