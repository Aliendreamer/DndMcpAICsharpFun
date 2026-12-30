"""A chapter on one page, for the game master: the whole page is one record."""
from __future__ import annotations

from .model import Kind, Record, text_of


def summaries(blocks: list[dict]) -> list[Record]:
    """`blocks` are those of the summary pages, each marked with its page's title."""
    pages: dict[int, list[dict]] = {}
    for block in blocks:
        pages.setdefault(block["page"], []).append(block)
    made = []
    for _, own in sorted(pages.items()):
        name = own[0]["summary"]
        made.append(Record(Kind.SUMMARY, name, [], own, text=text_of(own, name)))
    return made
