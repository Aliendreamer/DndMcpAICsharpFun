"""A block a record owns keeps its words: each stands in a record that holds the block, or a rule drops it."""
from __future__ import annotations

import re
from collections import Counter

from .book import Book
from .model import Kind, Record, is_title, plain, words
from .talents import is_box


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
