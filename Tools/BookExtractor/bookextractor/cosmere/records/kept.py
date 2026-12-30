"""A block a record owns keeps its words: each stands in a record that holds the block, or a rule drops it."""
from __future__ import annotations

import re
from collections import Counter

from .book import Book
from .model import Check, Kind, Record, is_title, plain, words
from .talents import is_box


def empty(book: Book) -> None:
    """A part with a title and nothing under it lost what the page shows there, a picture's chart say: it asks."""
    bare = [r for r in book.records if r.kind == Kind.RULE and not r.text and not r.fields and r.owned]
    for record in bare:
        path = record.owned[0]["headings"]
        if any(b["headings"][:len(path)] == path for r in book.records if r is not record
               for b in (*r.owned, *r.shown)):
            continue
        over = next((r for r in book.records if r.kind == Kind.RULE and record.place
                     and r.name == record.name == record.place[-1] and [*r.place, r.name] == record.place), None)
        if over:  # a diagram's title says its part's name once more: one record holds both
            book.records.remove(record)
            book.give(over, record.owned)
        else:
            record.ask(Check.COMPLETE, "the part has no words, fields or anything under it")


def unsaid(book: Book) -> list[dict]:
    """The owned blocks with words that no record says. A tree's box is its talent's second print."""
    holders: dict[str, list[Record]] = {}
    for record in book.records:
        for block in (*record.owned, *record.shown):
            holders.setdefault(block["id"], []).append(record)
    left = {id(r): _counted([r.name, *r.place, r.text, *_strings(r.fields), *(said for _, said in r.dropped)])
            for r in book.records}
    missed = []
    for block in book.blocks:
        owner = book.holder.get(block["id"])
        if not owner or (owner.kind == Kind.TALENT and is_box(block)):
            continue
        if is_title(block) and plain(block["text"]) == plain(owner.name):
            continue  # said by the name, however often the page prints it
        need = _counted([words(block)])
        # a word said once covers one printed word: the owner's first, then those of others the block stands in
        for record in sorted(holders[block["id"]], key=lambda r: r is not owner):
            taken = need & left[id(record)]
            left[id(record)] -= taken
            need -= taken
        if need:
            missed.append(block)
    return missed


def _counted(texts: list[str]) -> Counter:
    return Counter(word for text in texts for word in re.findall(r"[a-z0-9]+", plain(text)))


def _strings(value):
    if isinstance(value, dict):
        value = list(value.values())
    if isinstance(value, list):
        for part in value:
            yield from _strings(part)
    else:
        yield str(value)
