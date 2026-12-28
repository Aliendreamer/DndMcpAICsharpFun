"""`build_records`: each claimer takes its records from the sections, and what is left becomes rules."""
from __future__ import annotations

import re
from collections import Counter

from ..words import Vocabulary
from . import (beside, charts, glossary, heroes, items, kept, magazines, names, origins, paths, play, report, rewards,
               sections, stat_blocks, statistics, summaries, talents, trees)
from .book import Book
from .model import Check, LeftOut, Record, is_title, slug
from .rules import rule

# asked in this order; the last takes what is left
CLAIMERS = (charts.claim, talents.claim, trees.claim, statistics.level_table, origins.ancestry, origins.singer_form,
            origins.culture, statistics.attribute, statistics.module, statistics.skill,
            statistics.expertise, stat_blocks.stat_block, items.boxed_weapon, items.traits, items.rows,
            items.describe, items.mounts, items.unique_fabrials, items.kits, rewards.reward, glossary.term, play.condition, play.action, play.damage_type, play.injury,
            paths.specialty, paths.surge, paths.order, paths.heroic, play.table, rule)
# look at all records once they are made
CHECKS = (trees.check, talents.check_names, paths.check_specialties, items.check, glossary.check, names.check,
          kept.empty)


_GOES_ON = re.compile(r"[a-z,;’-]$")


def build_records(reading: dict) -> dict:
    """The `records` object of a reading's result. The same reading always gives the same one."""
    left: Counter = Counter()
    remaining = []
    drawn = sections.drawn_charts(reading["blocks"])
    whole = [b for b in reading["blocks"] if "sheet" in b or "summary" in b]  # pages that are one record
    for block in reading["blocks"]:
        if block in whole:
            continue
        reason = LeftOut.ARTICLE if magazines.outside(block, reading) else \
            sections.left_out(block, reading) or (LeftOut.CHART if block["page"] in drawn else None)
        if reason:
            left[reason] += 1
        else:
            remaining.append(sections.take_era(block))
    remaining = sections.era_down(remaining)
    remaining = sections.join_cut(remaining, Vocabulary(b["text"] for b in reading["blocks"]))
    tree, loose = sections.build(remaining)
    book = Book(reading, tree, [*remaining, *whole])
    for record in (*heroes.heroes([b for b in whole if "sheet" in b]),
                   *summaries.summaries([b for b in whole if "summary" in b])):
        book.add(record)
    for claim in CLAIMERS:
        for section in tree:
            for record in claim(section, book):
                book.add(record)
    labels = beside.set_apart(book)
    left[LeftOut.LABEL] += len(labels)
    for record in book.records:  # a record's title and its first words say its era; a row's record has its own
        opening = record.owned[:1] + [b for b in record.owned if not is_title(b)][:1]
        era = next((b["era"] for b in opening if b.get("era")), None)
        if era:
            record.fields["era"] = era
    for check in CHECKS:
        check(book)
    def stands(record: Record) -> int:  # where its own words or rows are, not a picture's caption
        blocks = [*record.owned, *record.shown]
        return book.order[([b for b in blocks if b["kind"] != "caption"] or blocks)[0]["id"]]

    records = sorted(book.records, key=lambda r: (stands(r), r.kind, r.name))
    _name(book, records)
    return {"game": reading["game"], "book": reading["book"], "pageOffset": reading["pageOffset"],
            "pageSize": reading["pageSize"], "contents": reading["contents"],
            "records": [_written(book, r) for r in records],
            "report": report.build(records, left, [p for b in sorted(loose + kept.unsaid(book),
                                                                     key=lambda b: book.order[b["id"]])
                                                   for p in sections.parts(b)],
                                   sorted(labels, key=lambda b: book.order[b["id"]]))}


def _sentences(text: str, words: Vocabulary) -> str:
    """A box keeps the printed lines; one that goes on in small letters is the same sentence. A table's rows stay."""
    out: list[str] = []
    for line in text.split("\n"):
        if out and _GOES_ON.search(out[-1]) and line[:1].islower() and " | " not in out[-1] + line:
            out[-1] = words.join([out[-1], line])
        else:
            out.append(line)
    return "\n".join(out)


def _name(book: Book, records: list[Record]) -> None:
    """Ids of kind, place and name; records that would share one are numbered in the book's order, and ask."""
    ids = [".".join([book.reading["book"], r.kind, *(slug(p) for p in r.place if slug(p)), slug(r.name) or "untitled"])
           for r in records]
    for made in {one for one, count in Counter(ids).items() if count > 1}:
        same = [i for i, one in enumerate(ids) if one == made]
        eras = [records[i].fields.get("era") for i in same]
        if all(eras) and len(set(eras)) == len(eras):  # one of each era: the book's own two
            for i, era in zip(same, eras):
                ids[i] = f"{made}.era-{era}"
    total, seen = Counter(ids), Counter()
    for record, made in zip(records, ids):
        record.id = made
        if total[made] > 1:
            seen[made] += 1
            record.id = f"{made}-{seen[made]}"
            record.ask(Check.NAME, f"{total[made]} records of this kind and place are named {record.name}")


def _marks(blocks: list[dict]) -> list[dict]:
    """One box for each page and column that the blocks cover."""
    marks = []
    for page in sorted({b["page"] for b in blocks}):
        columns: list[list[int]] = []
        for box in sorted((b["box"] for b in blocks if b["page"] == page), key=lambda x: (x[0], x[1])):
            last = columns[-1] if columns else None
            if last and box[0] < last[2]:
                columns[-1] = [last[0], min(last[1], box[1]), max(last[2], box[2]), max(last[3], box[3])]
            else:
                columns.append(list(box))
        marks += [{"page": page, "box": box} for box in columns]
    return marks


def _written(book: Book, record: Record) -> dict:
    at = {b["id"]: index for index, b in enumerate(book.reading["blocks"])}  # a cut paragraph's parts stand apart
    owned = sorted((p for b in record.owned for p in sections.parts(b)), key=lambda p: at[p["id"]])
    shown = [p for b in record.shown for p in sections.parts(b)]
    return {"id": record.id, "kind": record.kind.value, "name": record.name, "place": record.place,
            "page": record.page, "marks": _marks(owned + shown), "blocks": [b["id"] for b in owned],
            "fields": record.fields, "text": _sentences(record.text, book.words),
            "questions": [{"check": q.check.value, "page": q.page, "detail": q.detail} for q in record.questions]}
