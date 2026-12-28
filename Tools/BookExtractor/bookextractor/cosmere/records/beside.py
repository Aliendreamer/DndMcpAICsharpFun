"""What stands beside a record's own words: a sidebar becomes a rule of its own, a quote or a caption an aside."""
from __future__ import annotations

import re

from .book import Book
from .model import ASIDES, END_MARKS, Kind, Record, is_title, plain, words
from .talents import is_box

_OF_SIDEBARS = (Kind.STAT_BLOCK, Kind.TERM, Kind.CHART_ENTRY)  # kinds whose sidebar is the record itself
_FIELD = "asides"
_OF_SECTIONS = (Kind.RULE, Kind.PATH, Kind.ORDER, Kind.SURGE, Kind.SPECIALTY)  # about a whole part, not one entry
_SENTENCE = 40  # characters of a line of running words
_WIDE = 400  # points across a table that fills both columns
_LISTED = " • "  # parts the words of a printed list, as a card's are: no diagram's label has it


def _tables_apart(book: Book) -> None:
    """A titled table that fills a page without running words, or hangs under a box, only landed in the section
    that was open: its words are its table's or its rows' records', not that rule's."""
    running = {b["page"] for b in book.blocks
               if b["kind"] == "text" and b["style"] in ("body", "flavour") and len(b["text"]) >= _SENTENCE}
    boxes = [b for b in book.blocks if b["kind"] == "sidebar"]
    for rule in [r for r in book.records if r.kind == Kind.RULE]:
        for block in [b for b in rule.owned if "table" in b]:
            # a table across both columns whose rows are records is no paragraph's either
            wide = block["id"] in book.row_tables and block["box"][2] - block["box"][0] > _WIDE
            if not (wide or _titled_table(book, block)):
                continue
            if block["page"] in running and not wide and not any(_hangs(block, box) for box in boxes):
                continue
            made = next((r for r in book.of(Kind.TABLE) if block in r.shown), None)
            if not made and block["id"] not in book.row_tables or len(rule.owned) == 1:
                continue
            rule.owned.remove(block)
            del book.holder[block["id"]]
            rule.text = _without(rule.text, words(block))
            if made:
                made.shown.remove(block)
                book.give(made, [block])


def _titled_table(book: Book, block: dict) -> bool:
    """A table has a title, or is the second column of one: the same head, on the same page."""
    return bool(block["table"]["title"]) or any(
        "table" in other and other["table"]["title"] and other["page"] == block["page"]
        and other["table"]["rows"][0] == block["table"]["rows"][0] for other in book.blocks)


def _hangs(table: dict, box: dict) -> bool:
    x0, y0, x1, _ = table["box"]
    left, _, right, bottom = box["box"]
    top = box["box"][1]  # in the box's frame, or right under its words
    return box["page"] == table["page"] and top <= y0 < bottom + 30 and left < x1 and x0 < right


def set_apart(book: Book) -> list[dict]:
    """Returns the words of diagrams, which are taken from their records."""
    _tables_apart(book)
    labels = []
    for record in list(book.records):
        if record.kind in (Kind.HERO, Kind.SUMMARY):
            continue  # every box of its pages is the record itself
        if record.kind not in _OF_SIDEBARS:
            # a card on a picture is a rule of its own, whatever its part says
            for block in [b for b in record.owned if b.get("card") and _is_sidebar(b) and _titled(b)]:
                _own_rule(book, record, [block])
            if not (record.owned or record.shown):
                book.records.remove(record)
                continue
            found = [b for b in record.owned if _is_label(b)]
            for block in found:
                _take(book, record, block)
            labels += found
            if found and not (record.owned or record.shown):
                book.records.remove(record)
                continue
        if not any(map(_is_body, record.owned)):
            # nothing to stand beside: these words are the record; but a picture's caption is never its words
            if any(not is_title(b) and b["kind"] != "caption" for b in record.owned):
                _set_beside(record, [b for b in record.owned if b["kind"] == "caption"])
            continue
        cards = []
        if record.kind not in _OF_SIDEBARS:
            cards = [b for b in record.owned if _is_card(b)]
            sidebars = [b for b in record.owned if _is_sidebar(b) and b not in cards]
            for block in sidebars:
                if _titled(block):
                    _own_rule(book, record, [block])
            for title, body in _under_titles(record.owned):
                _own_rule(book, record, [title, body])
        _set_beside(record, [b for b in record.owned if _is_aside(b) or b in cards])
    _place_captions(book)
    return labels


def _set_beside(record: Record, beside: list[dict]) -> None:
    if beside:
        record.fields[_FIELD] = [words(b) for b in beside]
        for block in beside:
            record.text = _without(record.text, words(block))


def _place_captions(book: Book) -> None:
    """A picture's caption stands where the picture found room. It goes to the record it names, else to the record
    of its whole section, never to the entry that happens to stand beside it. A note laid on a picture has no section
    but the chapter's, unless its pages are nothing but pictures and one card names what they show."""
    for block in [b for b in book.blocks if b["kind"] == "caption"]:
        holder = book.holder.get(block["id"])
        if not holder:
            continue
        if block.get("note"):
            target = _named_by(book, block, holder) or _card_of_spread(book, block) or _of_chapter(book, block)
        elif words(block) in holder.fields.get(_FIELD, []):
            target = _named_by(book, block, holder) \
                or (None if holder.kind in _OF_SECTIONS else _of_section(book, block))
        else:
            continue
        if target and target is not holder:
            _move(book, block, holder, target)


def _move(book: Book, block: dict, holder: Record, target: Record) -> None:
    said = words(block)
    holder.owned.remove(block)
    if said in holder.fields.get(_FIELD, []):
        holder.fields[_FIELD].remove(said)
        if not holder.fields[_FIELD]:
            del holder.fields[_FIELD]
    else:
        holder.text = _without(holder.text, said)
    book.give(target, [block])
    target.fields.setdefault(_FIELD, []).append(said)
    if not (holder.owned or holder.shown):
        book.records.remove(holder)


def _card_of_spread(book: Book, block: dict) -> Record | None:
    """The one card of two facing pages, for a note on a page that has no title or running words of its own."""
    worded = {b["page"] for b in book.blocks if b["kind"] == "text"}
    pages = {block["page"], block["page"] ^ 1} - worded
    cards = [b for b in book.blocks if b.get("card") and b["page"] in pages]
    return book.holder.get(cards[0]["id"]) if block["page"] in pages and len(cards) == 1 else None


def _of_chapter(book: Book, block: dict) -> Record | None:
    path = block["headings"][:1]
    found = [r for r in book.records if path and r.kind in _OF_SECTIONS
             and any(b["headings"] == path and b is not block and not b.get("card") for b in r.owned)]
    return min(found, key=lambda r: r.kind != Kind.RULE) if found else None


def _named_by(book: Book, block: dict, holder: Record) -> Record | None:
    """The record of the same chapter whose whole name the caption holds: one of the caption's own section, or
    of this page or the one beside it."""
    said, chapter, page = plain(block["text"]), block["headings"][:1], block["page"]
    found = []
    for record in book.records:
        name = plain(record.name)
        stands = [b for b in (*record.owned, *record.shown) if b is not block]
        if record.kind not in (Kind.TERM, Kind.TABLE) and len(name) > 2 and name in said \
                and re.search(rf"(?<!\w){re.escape(name)}(?!\w)", said) \
                and any(b["headings"][:1] == chapter and (abs(b["page"] - page) <= 1 or b["headings"] == block["headings"])
                        for b in stands):
            found.append(record)
    longest = [r for r in found if len(plain(r.name)) == max(len(plain(f.name)) for f in found)]
    if holder in longest:
        return holder
    here = [r for r in longest if any(b["page"] == page for b in (*r.owned, *r.shown))]
    best = here or longest
    return best[0] if len(best) == 1 else None


def _of_section(book: Book, block: dict) -> Record | None:
    """The record of the nearest section around the caption that is about all of it."""
    path = block["headings"]
    for depth in range(len(path), 0, -1):
        found = [r for r in book.records if r.kind in _OF_SECTIONS
                 and any(b["headings"] == path[:depth] and b is not block for b in r.owned)]
        if found:
            return min(found, key=lambda r: r.kind != Kind.RULE)
    return None


def _is_label(block: dict) -> bool:
    """A word of a diagram, a column's title or the like: short lines that end nothing, no talent's box, and set
    in the type of boxes. A line in the book's or a hand's type is a banner's title, a greeting or a signature.
    Words that a line leads to from a picture are its label, however long."""
    if block.get("callout"):
        return True
    return block["kind"] == "sidebar" and not is_box(block) and not block.get("prose") and not any(
        len(line) >= _SENTENCE or line.endswith(END_MARKS) or _LISTED in line
        for line in map(str.strip, block["text"].split("\n")))


def _take(book: Book, record: Record, block: dict) -> None:
    record.owned.remove(block)
    del book.holder[block["id"]]
    record.text = _without(record.text, words(block))
    said = [b["page"] for b in record.owned if not is_title(b)] or [b["page"] for b in [*record.owned, *record.shown]]
    if said and record.page not in said:
        record.page = said[0]


def _is_aside(block: dict) -> bool:
    return block["kind"] == "caption" or block["style"] in ASIDES and not block.get("letter")


def _is_body(block: dict) -> bool:
    return block["kind"] != "sidebar" and not is_title(block) and not _is_aside(block)


def _is_sidebar(block: dict) -> bool:
    """A sidebar with a title and words; one line alone is a column's title, and a tree's box is its talent."""
    return block["kind"] == "sidebar" and not is_box(block) \
        and ("\n" in block["text"].strip() or block.get("banner", False))  # a part's title under its era's badge


def _titled(block: dict) -> bool:
    """A box's first line is its title unless it is the start of a sentence, as a quote's or a letter's is."""
    first, _, rest = block["text"].strip().partition("\n")
    return not first.rstrip().endswith((".", ",")) and not rest.lstrip()[:1].islower()


def _is_card(block: dict) -> bool:
    """A picture of a card: a line of small print and its name in a hand, which ends nothing."""
    lines = block["text"].strip().split("\n")
    return block["kind"] == "sidebar" and len(lines) == 2 and lines[0].endswith(".") \
        and len(lines[1]) < _SENTENCE and not lines[1].endswith(END_MARKS)


def _under_titles(owned: list[dict]) -> list[tuple[dict, dict]]:
    """A box whose title is a block of its own, over the words that have none."""
    pairs = []
    for title, body in zip(owned, owned[1:]):
        if title["kind"] == body["kind"] == "sidebar" and title["box"] and body["box"] \
                and title["page"] == body["page"] and "\n" not in title["text"].strip() and _titled(title) \
                and "\n" in body["text"].strip() and not _titled(body) \
                and -5 <= body["box"][1] - title["box"][3] < 20 \
                and title["box"][0] < body["box"][2] and body["box"][0] < title["box"][2]:
            pairs.append((title, body))
    return pairs


def _own_rule(book: Book, record: Record, blocks: list[dict]) -> None:
    title, _, said = "\n".join(b["text"].strip() for b in blocks).partition("\n")
    # a talent's sidebar is its group's, not the talent's
    place = list(record.place) if record.kind == Kind.TALENT else [*record.place, record.name]
    for block in blocks:
        record.owned.remove(block)
        record.text = _without(record.text, words(block))
    if record.owned:
        record.page = record.owned[0]["page"]
    book.add(Record(Kind.RULE, title, place, blocks, text=said))


def _without(text: str, said: str) -> str:
    """The text without these whole lines."""
    return re.sub(rf"(?<![^\n]){re.escape(said)}(?![^\n])\n?", "", text, count=1).strip("\n")
