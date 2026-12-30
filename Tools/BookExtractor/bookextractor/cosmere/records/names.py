"""A name that looks cut off a longer word is asked about."""
from __future__ import annotations

import re

from .book import Book
from .model import Check, Kind, words

_WORD = re.compile(r"[^\W\d_]+(?:[’'-][^\W\d_]+)*")
_RUNNING = ("body", "flavour", "sidebar", "quote", "table")  # not the headings, which names are made of
_ENDINGS = ("s", "es", "d", "ed", "ing", "’s", "'s")  # one word in another form, not a part of one


def check(book: Book) -> None:
    said = {word for block in book.reading["blocks"] if block.get("style") in _RUNNING
            for word in _WORD.findall(words(block).casefold())}
    for record in book.records:
        found = _WORD.findall(record.name)
        if not found:
            continue
        first, last = found[0].casefold(), found[-1].casefold()
        if record.kind == Kind.RULE and record.name[0].islower():
            record.ask(Check.NAME, "the name starts in lower case")
        elif first not in said and any(_longer(word, first) and word.endswith(first) for word in said):
            record.ask(Check.NAME, "the name's first word is only the end of a longer word of the book")
        elif last not in said and not any(last + ending in said for ending in _ENDINGS) \
                and any(_longer(word, last) and word.startswith(last) for word in said):
            record.ask(Check.NAME, "the name's last word is only the beginning of a longer word of the book")


def _longer(word: str, part: str) -> bool:
    return len(word) > len(part) and word.removeprefix(part) not in _ENDINGS
