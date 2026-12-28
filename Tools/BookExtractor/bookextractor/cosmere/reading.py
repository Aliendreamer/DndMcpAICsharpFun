"""Reads a Cosmere book: PDF pages to blocks in reading order, and a report of what needs a look."""
from __future__ import annotations

import multiprocessing
import re
from collections import Counter
from concurrent.futures import ProcessPoolExecutor
from copy import copy
from dataclasses import dataclass
from pathlib import Path

import pymupdf

from . import furniture, report, sheets, spreads, summaries
from .headings import Headings, is_chapter_number, join_letters
from .lines import Box, Line, PageLines, Span, centre_in, read_page, union
from .order import gutters, in_order, place, same_row, spans_a_gutter
from .paragraphs import Paragraph, paragraphs, run_in
from .records.build import build_records
from .records.magazines import SUMMARY_PAGES
from .records.sections import drawn_charts
from .styles import (ASIDE, HEADING_LEVELS, chapter_mention, is_body_family, is_bold, is_box_font, is_card_title,
                     is_drop_cap, is_note, is_prose_font, is_symbol_font, line_style)
from .symbols import UNKNOWN, from_characters, place_drawings
from .tables import Table, framed, frameless
from .words import Vocabulary, clean


_PROSE = 40  # characters of a paragraph that is running text, not a label or a legend
_PAGES = 10  # on which running words start at one place before it is a column's
_COLUMN = 200.0  # the least a column measures
_SIGNED = re.compile(r"(?:^|\s)(—[A-Z][^—\n]{0,30})$")  # a letter's signature, at the end of its words
# "By" and a writer's name, or two writers'
_BYLINE = re.compile(r"(?:By|BY) [A-Z][\w’'.-]*(?: (?:and )?[A-Z][\w’'.-]*){1,4}")
_SUBTITLE = re.compile(r"An? (?:[\w’'™-]+ ){0,3}(?:Adventure|Scenario) (?:by|for) ")
_BANNER_ERA = re.compile(r"in (E ?RA [12])", re.I)  # the second line of a part's banner
_OPPOSITE = re.compile(r"opposite: ", re.I)  # before the title of a handout that fills the facing page
_NOTE_ENDS = (".", "!", "?", "”", "…")
_WHITE = 0xFFFFFF
_AT = 10.0  # the most space between the end of a picture's line and the words it leads to
_LONG = 40  # pages from which reading processes are worth their start


def read_book(pdf: Path, slug: str, progress=None, processes: int = 2) -> dict:
    """A long book's pages are read by `processes` side by side; the result is the same."""
    with pymupdf.open(pdf) as document:
        toc = document.get_toc()
        count = len(document)
        if processes < 2 or count < _LONG:
            digests: dict = {}
            pages = _collect((read_page(page, digests) for page in document), count, progress)
        else:
            with ProcessPoolExecutor(processes, multiprocessing.get_context("spawn"), _open, (str(pdf),)) as pool:
                pages = _collect(pool.map(_read_opened, range(count), chunksize=4), count, progress)
    reading = assemble(pages, toc, slug)
    reading["records"] = build_records(reading)
    return reading


def _collect(read, count: int, progress) -> list[PageLines]:
    pages = []
    for page in read:
        pages.append(page)
        if progress:
            progress(len(pages), count)
    return pages


_opened: dict = {}  # a reading process's own document, and what it keeps of its pictures


def _open(pdf: str) -> None:
    _opened["document"], _opened["digests"] = pymupdf.open(pdf), {}


def _read_opened(index: int) -> PageLines:
    return read_page(_opened["document"][index], _opened["digests"])


@dataclass
class _Float:
    """A sidebar, box, table, caption or quote: it stands beside the running text, not inside a paragraph of it."""
    kind: str
    box: Box
    lines: list[Line]
    table: Table | None = None
    mark: str = ""  # what it is to a picture: "callout" (a line leads to it), "note" (on it) or "card" (named, on it)


class _Book:
    def __init__(self, slug: str, words: Vocabulary) -> None:
        self.slug, self.words = slug, words
        self.headings = Headings()
        self.subtitle: dict | None = None  # the block of the last line that says what adventure a title names
        self.blocks: list[dict] = []
        self.left_out: Counter[str] = Counter()
        self.looks: list[dict] = []
        self.pictured = False  # cards and notes stand on its pictures
        self.handout: list[str] = []  # the headings of the last handout's title
        self.opposite = False  # that title is the next page's
        self.numbered: set[int] = set()  # the pages that print their number
        self.columns: set[int] = set()  # where the running words' columns start
        self.numbers: Counter[int] = Counter()  # blocks so far, by page


def assemble(pages: list[PageLines], toc: list, slug: str) -> dict:
    stamps = set().union(*map(furniture.stamp_types, pages))
    feet = furniture.running_feet(pages)
    types = furniture.foot_types(pages, feet)
    kept: list[tuple[PageLines, list[Line]]] = []
    left_out: Counter[str] = Counter()
    offsets: Counter[int] = Counter()  # PDF page minus the page number it prints
    numbered: set[int] = set()
    for page in pages:
        lines = []
        maps = furniture.map_words(page)
        filled = sheets.is_filled(page.lines)
        for line in page.lines:
            reason = furniture.left_out(line, page, stamps, feet, types) or ("map" if line in maps else None)
            if reason and not (filled and reason == "artist"):  # a sheet names no artist, and has small print
                left_out[reason] += 1
                if reason == "page-number":
                    numbered.add(page.number)
                    offsets[page.number - int(line.text.strip())] += 1
            else:
                lines.append(line)
        left_out["description"] += page.described
        left_out["hidden"] += page.hidden
        kept.append((page, lines))
    book = _Book(slug, Vocabulary(ln.text for _, lines in kept for ln in lines))
    book.left_out, book.numbered = left_out, numbered
    book.columns = _column_starts(kept)
    # a book that leads lines from its pictures to their words lays cards and notes on them too
    book.pictured = any(page.leaders for page in pages)
    over = spreads.find(kept, book.words)
    chart: list[str] = []  # the chapter and title of the chart whose left page was read last
    for page, lines in kept:
        spread = over.get(page.number)
        if spread:
            if spread.title_line:
                chart = [*book.headings.current()[:1], spread.title]
            _spread(book, page, spread, chart)
        first = len(book.blocks)
        before = copy(book.headings)
        _read(book, page, lines)
        if drawn_charts(book.blocks[first:]):  # its titles are a picture's: what was in force goes on
            book.headings = before
        if spread and spread.chart:  # a note among the tiles is the chart's, not the text's before it
            for block in book.blocks[first:]:
                if spread.across[0] <= (block["box"][0] + block["box"][2]) / 2 <= spread.across[1]:
                    block["headings"] = list(chart)
    art = [page.number for page in pages if page.pictures and not page.lines]
    toc, lost = report.place_contents(toc, book.blocks)
    book.looks += report.check_textless(art, book.blocks) + report.check_contents(toc, book.blocks, lost)
    sizes = Counter((round(page.width), round(page.height)) for page in pages)
    return {"game": "cosmere", "book": slug,
            "pageOffset": offsets.most_common(1)[0][0] if offsets else None,
            "pageSize": list(sizes.most_common(1)[0][0]) if sizes else None,
            "contents": [{"title": " ".join(title.split()), "level": level, "page": number}
                         for level, title, number in toc if number >= 1],
            "blocks": book.blocks,
            "report": report.build(len(pages), book.blocks, book.left_out, book.looks, len(toc))}


def _spread(book: _Book, page: PageLines, spread: spreads.Spread, chart: list[str]) -> None:
    """A chart's title, banners and tiles stand under the chart, and leave the headings of the text alone."""
    if spread.title_line:
        _add(book, page, "text", "chapter", spread.title_line.box, spread.title, chart)
        book.blocks[-1]["chart"] = "title"
    for banner in spread.banners:
        _add(book, page, "text", "entry-title", banner.box, banner.text.strip(), chart)
        book.blocks[-1]["chart"] = "group"
    for tile in spread.tiles:
        _add(book, page, "sidebar", "sidebar", union(ln.box for ln in tile.lines), tile.text, chart)
        book.blocks[-1]["tile"] = {"name": tile.name, "title": tile.title, "marks": tile.marks}
    for logo in spread.logos:
        _add(book, page, "sidebar", "sidebar", logo.box, logo.text.strip(), chart or book.headings.current())


def _without_shadow(line: Line) -> Line:
    """A first letter and its shadow at the same place come as one line: the letter is kept once."""
    letters = [s for s in line.spans if s.text.strip()]
    if len(letters) > 1 and all(is_drop_cap(s) for s in letters) and len({(s.text, s.xs[0]) for s in letters}) == 1:
        return Line(line.box, (letters[0],), line.rotated)
    return line


def _drawn_once(lines: list[Line]) -> list[Line]:
    """A title is drawn twice at one place, to give it a shadow or an edge."""
    kept: list[Line] = []
    for line in lines:
        line = _without_shadow(line)
        if not any(one.text == line.text and all(abs(a - b) <= 1.5 for a, b in zip(one.box, line.box)) for one in kept):
            kept.append(line)
    return [ln for ln in kept if not any(_opens_with(other, ln) for other in kept)]


def _opens_with(line: Line, first: Line) -> bool:
    """A line whose first words, two or more of them, were drawn once more at the same place."""
    said = first.text.strip()
    return line is not first and " " in said and len(line.text.strip()) > len(said) \
        and line.text.strip().startswith(said) and line.spans[0].font == first.spans[0].font \
        and all(abs(a - b) <= 1.5 for a, b in zip(line.box[:2], first.box[:2]))


def _read(book: _Book, page: PageLines, lines: list[Line]) -> None:
    lines = _drawn_once(lines)
    if book.handout and book.headings.current() == book.handout and page.number not in book.numbered \
            and not book.opposite:
        book.headings.end_handout()  # a page without a number is another handout, whose title is a picture
    book.opposite = False
    printed = ["".join(s.text for s in ln.spans if not is_symbol_font(s.font)) for ln in lines]
    before = len(book.blocks)
    turned = []
    for line in lines:
        line, unknown = from_characters(line)
        if line.text.strip():  # the symbol font also writes mere spacers
            turned.append(line)
        book.looks += [report.look(page.number, "unknown-symbol", f"character {report.at(line.box)}")] * unknown
    if sheets.is_filled(turned):  # its circles are no symbols, and it has no large letters to join
        parts, form = sheets.read(page, turned, book.words)
        for part in parts:
            _add(book, page, "sidebar", "sidebar", part.box, part.text, [])
            book.blocks[-1]["sheet"] = {"label": part.label, "said": part.said}
        book.looks += report.check_complete(page.number, [clean(text) for text in printed],
                                            [clean(ln.text) for ln in form], book.blocks[before:])
        return
    lines, unknown = place_drawings(turned, page.shapes)
    book.looks += [report.look(page.number, "unknown-symbol",
                               f"{s.parts} parts, {(s.box[2] - s.box[0]) / (s.box[3] - s.box[1]):.1f} wide")
                   for s in unknown]
    lines = [one for one, _ in join_letters(lines)]
    slanted = [ln for ln in lines if ln.rotated]
    for line in slanted:
        book.looks.append(report.look(page.number, "unplaced-line", f"line {report.at(line.box)}"))
    lines = [ln for ln in lines if not ln.rotated]
    lines = _drop_caps(lines)
    floats: list[_Float] = []
    summary = ""
    if page.number in SUMMARY_PAGES.get(book.slug, ()):
        prepared = summaries.prepare(page, lines)
        summary, lines = prepared.title, prepared.lines
        floats = [_Float("sidebar", union(ln.box for ln in group), group) for group in prepared.groups]
        book.left_out["drawing"] += prepared.left_out
        book.headings = Headings()
        printed = [ln.text for ln in [*lines, *(one for group in prepared.groups for one in group)]]
        _add(book, page, "text", "chapter", (0, 0, page.width, 40), summary, book.headings.add("chapter", summary))

    for table in framed(lines, page.shapes, book.words):
        if not table.certain:  # its lines stay text, and a person is asked
            book.looks.append(report.look(page.number, "uncertain-table", f"table {report.at(table.box)}"))
            continue
        floats.append(_Float("table", table.box, table.lines, table))
        lines = [ln for ln in lines if ln not in table.lines]
    # a chapter's title stands on its banner and is no sidebar
    titles = [ln for ln in lines if line_style(ln) == "chapter" or is_chapter_number(ln.text.strip())]
    boxes, lines = _boxes(page, [ln for ln in lines if ln not in titles])
    # words outside every box that a line leads to, or that are set as a picture's note is, are the picture's
    for group in _near([ln for ln in lines if _box_type(ln)]):
        box = union(ln.box for ln in group)
        if _pointed_at(box, page.leaders):
            floats.append(_Float("sidebar", box, group, mark="callout"))
        elif book.pictured and _is_note(group) and _on_picture(box, page.images) \
                and not _is_running(group, page, book.columns):
            floats.append(_Float("caption", box, group, mark="note"))
        else:
            continue
        lines = [ln for ln in lines if ln not in group]
    lines += titles
    for box, inside in _cards(page, boxes) if book.pictured else boxes:
        if book.pictured and _is_note(inside) and _on_picture(box, page.images) \
                and not _in_a_column(box, [], page.images, book.columns):
            floats.append(_Float("caption", box, inside, mark="note"))
            continue
        # a wide box, such as a stat block, has columns of its own, which are no cells
        tables = [t for side in _sides(inside, box, page.width) for t in frameless(side, book.words)]
        for table in tables:
            floats.append(_Float("table", table.box, table.lines, table))
        rest = [ln for ln in inside if not any(ln in t.lines for t in tables)]
        if rest:
            card = book.pictured and _is_card(rest) \
                and not _in_a_column(box, [f.table for f in floats if f.table], page.images, book.columns)
            floats.append(_Float("sidebar", box, rest, mark="card" if card else ""))
    for side in _sides(lines, (0, 0, page.width, page.height), page.width):
        for table in frameless(side, book.words):
            if all(ln in lines for ln in table.lines):
                floats.append(_Float("table", table.box, table.lines, table))
                lines = [ln for ln in lines if ln not in table.lines]
    aside = [ln for ln in lines if line_style(ln) in ASIDE]
    lines = [ln for ln in lines if ln not in aside]
    for style in sorted(ASIDE):
        for group in _near([ln for ln in aside if line_style(ln) == style]):
            kind = "caption" if style == "caption" else "text"
            floats.append(_Float(kind, union(ln.box for ln in group), group))
    _emit(book, page, same_row(lines), floats)
    _under_nearest_handout(book, before)
    _under_what_is_over_them(book.blocks[before:])
    book.looks += report.check_complete(page.number, printed, [ln.text for ln in slanted], book.blocks[before:])
    _sign(book.blocks, before)
    if summary:
        for block in book.blocks[before:]:
            block["summary"] = summary


def _box_type(line: Line) -> bool:
    return all(is_box_font(s.font) for s in line.spans if s.text.strip())


def _pointed_at(box: Box, leaders: list) -> bool:
    """Whether a line from a picture ends at these words."""
    x0, y0, x1, y1 = box
    return any(x0 - _AT <= x <= x1 + _AT and y0 - _AT <= y <= y1 + _AT for ends in leaders for x, y in ends)


def _said(lines: list[Line]) -> list:
    return [s for ln in sorted(lines, key=lambda ln: (ln.box[1], ln.box[0])) for s in ln.spans if s.text.strip()]


def _on_picture(box: Box, images: list[Box]) -> bool:
    """Whether a picture lies under these words or right beside them."""
    return any(image[0] < box[2] + _AT and box[0] - _AT < image[2] and image[1] < box[3] + _AT
               and box[1] - _AT < image[3] for image in images)


def _is_note(lines: list[Line]) -> bool:
    """Whole sentences in a picture note's type, under no name."""
    spans = _said(lines)
    # a bold start names a box, unless it is a name in colour before the note's white words
    named = is_bold(spans[0]) and not all(s.color == _WHITE for s in spans if not is_bold(s))
    return all(map(is_note, spans)) and not named and spans[-1].text.rstrip().endswith(_NOTE_ENDS)


def _is_card(lines: list[Line]) -> bool:
    """A name, and under it words in a picture note's type."""
    spans = _said(lines)
    under = [s for s in spans if not is_card_title(s)]
    return bool(under) and is_card_title(spans[0]) and all(map(is_note, under))


def _in_a_column(box: Box, tables: list[Table], images: list[Box], columns: set[int]) -> bool:
    """Whether a box is a column wide and starts where the book's columns do, or the tables beside it: it is the
    text's, no picture's. One right under a picture of its own width is that picture's."""
    if any(abs(i[0] - box[0]) <= 4 and abs(i[2] - box[2]) <= 4 and abs(i[3] - box[1]) <= 4 for i in images):
        return False
    return any(abs(t.box[0] - box[0]) <= 3 and abs(t.box[2] - box[2]) <= 6 for t in tables) \
        or box[2] - box[0] >= _COLUMN and any(abs(start - box[0]) <= 3 for start in columns)


def _is_running(lines: list[Line], page: PageLines, columns: set[int]) -> bool:
    """Whether words outside every box fill a column of the text, or each stands on a strip that does."""
    strips = [s.box for s in page.shapes if s.filled and _in_a_column(s.box, [], page.images, columns)]
    return _in_a_column(union(ln.box for ln in lines), [], page.images, columns) \
        or all(any(_holds(strip, ln.box) for strip in strips) for ln in lines)


def _column_starts(kept: list[tuple[PageLines, list[Line]]]) -> set[int]:
    """Where the running words of many pages, or of a page of their own, start."""
    pages: Counter[int] = Counter()
    for _, lines in kept:
        pages.update({round(ln.box[0]) for ln in lines if _runs(ln)})
    return {start for start, count in pages.items() if count >= min(_PAGES, len(kept))}


def _runs(line: Line) -> bool:
    return len(line.text.strip()) >= _PROSE and line_style(line) == "body" and is_body_family(line.spans[0].font)


def _cards(page: PageLines, boxes: list[tuple[Box, list[Line]]]) -> list[tuple[Box, list[Line]]]:
    """A card may name its thing over a picture and say what it is under it: the two boxes are one."""
    made = list(boxes)
    for upper, named in boxes:
        if not _is_card(named) or any(ln.text.rstrip().endswith(_NOTE_ENDS) for ln in named):
            continue
        for lower, said in boxes:
            if abs(lower[0] - upper[0]) < 3 and abs(lower[2] - upper[2]) < 3 and all(map(is_note, _said(said))) \
                    and any(image[1] <= upper[3] + 4 and image[3] >= lower[1] - 4 and image[0] <= upper[0] + 4
                            and image[2] >= upper[2] - 4 and lower[1] - upper[3] > 40 for image in page.images):
                made.remove((upper, named))
                made.remove((lower, said))
                made.append((union([upper, lower]), named + said))
                break
    return made


def _under_what_is_over_them(blocks: list[dict]) -> None:
    """A card on a picture stands under a part's title only where that title is over it; a title beside it, or
    printed lower, leaves it to the chapter."""
    titles = [b for b in blocks if b["kind"] == "text" and b["style"] in HEADING_LEVELS]
    for card in [b for b in blocks if b.get("card")]:
        x0, top, x1, _ = card["box"]
        if any(len(path := title["headings"]) > 1 and card["headings"][:len(path)] == path
               and not (title["box"][3] <= top + 2 and title["box"][0] < x1 and x0 < title["box"][2])
               for title in titles):
            card["headings"] = card["headings"][:1]


def _under_nearest_handout(book: _Book, first: int) -> None:
    """A handout's picture stands beside, under or before its title: its words go to the title nearest to them."""
    blocks = book.blocks[first:]
    said = [b for b in blocks if b.pop("mention", False)]
    titles = [b for b in blocks if b["style"] in HEADING_LEVELS and any(b["headings"] == m["headings"] for m in said)]
    if not titles:
        return

    def apart(a: list, b: list) -> float:
        dx, dy = (max(a[i] - b[i + 2], b[i] - a[i + 2], 0) for i in (0, 1))
        return dx * dx + dy * dy

    running = [b for b in blocks if b["kind"] == "text" and b["style"] == "body" and b not in said]
    group, places = -1, {}
    for index, block in enumerate(blocks):
        if block in titles:
            group = titles.index(block)
        own = group
        if block["kind"] != "text" or block["style"] in ASIDE:
            own = min(range(len(titles)), key=lambda i: apart(block["box"], titles[i]["box"]))
            block["headings"] = list(titles[own]["headings"])
            block.pop("card", None)  # the handout's, whatever stands over it
            if block["kind"] == "sidebar" and not any(  # a title without running words has the drawn paper's
                    b["headings"] == block["headings"] for b in running):
                block["kind"], block["style"] = "text", "body"
        # the title first, then its chapter, then what it is of
        after = 0 if block in titles else 1 if block in said else 2
        places[block["id"]] = (own, after, index)
    ids = [b["id"] for b in blocks]
    blocks.sort(key=lambda b: places[b["id"]])
    for block, made in zip(blocks, ids):
        block["id"] = made
    book.blocks[first:] = blocks


def _sign(blocks: list[dict], first: int) -> None:
    """A letter's signature stands last: after the words whose box lies inside its own, and before what is
    printed right under it, its writer's title."""
    for block in blocks[first:]:
        signed = _SIGNED.search(block["text"])
        if not signed:
            continue
        x0, top, x1, bottom = block["box"]
        beside = [b for b in blocks[first:] if b is not block and b["box"][0] < x1 and x0 < b["box"][2]]
        under = next((b for b in beside if -15 <= b["box"][1] - bottom <= 5 and "\n" not in b["text"]
                      and len(b["text"]) < 40 and not b["text"].endswith(".")), None)
        if under:
            block["letter"] = True  # signed, with its writer's title: the page's words, not a remark beside them
            block["text"] += f"\n{under['text']}"
            blocks.remove(under)
            continue
        head = block["text"][:signed.start()].rstrip()
        inside = next((b for b in beside if top <= b["box"][1] and b["box"][3] <= bottom), None)
        if inside and head:
            block["text"] = head
            inside["text"] += f"\n{signed[1]}"


def _sides(lines: list[Line], box: Box, page_width: float) -> list[list[Line]]:
    """The columns of a wide area, or the whole of a narrow one."""
    if box[2] - box[0] <= page_width * 0.6:
        return [lines]
    marks = gutters(lines, box[0], box[2])
    return [[ln for ln in lines if ln.box[0] >= left - 12 and ln.box[2] <= right + 12]
            for left, right in zip([float("-inf"), *marks], [*marks, float("inf")])]


def _drop_caps(lines: list[Line]) -> list[Line]:
    """A large first letter goes back in front of the word it starts."""
    lines = list(lines)
    for cap in [ln for ln in lines if len(ln.spans) == 1 and is_drop_cap(ln.spans[0])]:
        # the letter's box takes in the space after it, so the word may start a little inside it
        beside = [ln for ln in lines if ln is not cap and cap.box[2] - 10 <= ln.box[0] <= cap.box[2] + 30
                  and cap.box[1] - 4 <= ln.box[1] <= cap.box[3]]
        if not beside:
            continue
        first = min(beside, key=lambda ln: ln.box[1])
        head, *rest = first.spans
        letter = cap.spans[0].text.strip()
        word = head.text.lstrip()
        # "A" and "I" with a space after them are words; other letters may have one and still start the word
        gap = " " if letter in ("A", "I") and cap.spans[0].text.endswith(" ") else ""
        xs = (cap.box[0],) * len(letter + gap) + head.xs[len(head.text) - len(word):]
        joined = Span(letter + gap + word, head.font, head.size, head.color, xs)
        lines[lines.index(first)] = Line(first.box, (joined, *rest))
        lines.remove(cap)
        # the lines set in beside the letter are not indented paragraphs
        for i, line in enumerate(lines):
            if cap.box[2] - 10 <= line.box[0] <= cap.box[2] + 30 and cap.box[1] - 4 <= line.box[1] <= cap.box[3] - 4:
                lines[i] = Line((cap.box[0], *line.box[1:]), line.spans)
    return lines


def _boxes(page: PageLines, lines: list[Line]) -> tuple[list[tuple[Box, list[Line]]], list[Line]]:
    """Framed or filled areas holding text that is not the body's: sidebars and talent boxes."""
    area = page.width * page.height
    frames = sorted({s.box for s in page.shapes
                     if s.box[0] >= -2 and s.box[2] <= page.width + 2  # a line drawn off the page frames nothing
                     and s.box[2] - s.box[0] >= 80 and s.box[3] - s.box[1] >= 30
                     # the whole page's background frames nothing; a long stat block fills nearly three quarters
                     and (s.box[2] - s.box[0]) * (s.box[3] - s.box[1]) < area * 0.75},
                    key=lambda b: (b[2] - b[0]) * (b[3] - b[1]))
    held: dict[Box, list[Line]] = {}
    rest = []
    for line in lines:
        # the smallest box that holds the whole line, so that a shadow lying across two boxes takes neither's text
        frame = next((f for f in frames if _holds(f, line.box)), None) \
            or next((f for f in frames if centre_in(line.box, f)), None)
        # not one that only hangs into another, which holds the line outright: a shape that begins just over it
        if frame and not _holds(frame, line.box, 0):
            frame = next((f for f in frames if _holds(f, line.box, 0) and not _holds(f, frame)), frame)
        # a title stays with the words right under it, where a drawing's shape holds the title alone
        under = next((o for o in lines if abs(o.box[0] - line.box[0]) < 2 and -1 <= o.box[1] - line.box[3] < 4), None)
        if frame and under and is_bold(line.spans[0]) and not _holds(frame, under.box):
            frame = next((f for f in frames if _holds(f, line.box) and _holds(f, under.box)), frame)
        if frame:
            held.setdefault(frame, []).append(line)
        else:
            rest.append(line)
    boxes = []
    for frame, inside in held.items():
        if sum(is_body_family(ln.spans[0].font) for ln in inside) * 2 > len(inside):
            rest += inside
        else:
            boxes.append((frame, inside))
    return boxes, rest


def _holds(frame: Box, box: Box, off: float = 2) -> bool:
    return frame[0] - off <= box[0] and box[2] <= frame[2] + off \
        and frame[1] - off <= box[1] and box[3] <= frame[3] + off


def _near(lines: list[Line]) -> list[list[Line]]:
    groups: list[list[Line]] = []
    for line in sorted(lines, key=lambda ln: (ln.box[1], ln.box[0])):
        for group in groups:
            box = union(ln.box for ln in group)
            if line.box[1] - box[3] < 6 and line.box[0] < box[2] and line.box[2] > box[0]:
                group.append(line)
                break
        else:
            groups.append([line])
    return groups


def _emit(book: _Book, page: PageLines, lines: list[Line], floats: list[_Float]) -> None:
    body = paragraphs(in_order(lines, 0, page.width), [f.box for f in floats])
    # a page with no running text of any length holds a diagram, such as a talent tree
    diagram = not any(p.style == "body" and sum(len(ln.text) for ln in p.lines) > _PROSE for p in body)
    book.headings.new_page(diagram, goes_on=not diagram and body[0].style in ("body", "flavour"))
    marks = gutters(lines, 0, page.width)
    # a float stands where its words are: a frame may begin well above them, over the title of the page
    text = {id(f): union(ln.box for ln in f.lines) for f in floats}
    tops = [box[1] for box in [ln.box for ln in lines] + list(text.values()) if spans_a_gutter(box, marks)]
    places = [place(p.lines[0].box, marks, tops) for p in body]
    after: dict[int, list[_Float]] = {}
    # what ends over all the running words is a picture's, beside no paragraph of this page
    first = min((p.lines[0].box[1] for p in body), default=0)
    for item in sorted(floats, key=lambda f: place(text[id(f)], marks, tops)):
        here = place(text[id(item)], marks, tops)
        over = item.kind != "caption" and text[id(item)][3] < first and not any(  # nor part of a box reaching down
            _holds(text[id(other)], text[id(item)]) and text[id(other)][3] >= first for other in floats)
        anchor = -1 if over else max((index for index, there in enumerate(places) if there < here), default=-1)
        after.setdefault(anchor, []).append(item)
    for item in after.get(-1, []):
        _float(book, page, item)
    for index, paragraph in enumerate(body):
        _paragraph(book, page, paragraph)
        for item in after.get(index, []):
            _float(book, page, item)


def _add(book: _Book, page: PageLines, kind: str, style: str, box: Box, text: str, headings: list[str],
         table: dict | None = None) -> None:
    book.numbers[page.number] += 1
    block = {"id": f"{book.slug}.p{page.number}.{book.numbers[page.number]}", "kind": kind, "headings": headings, "page": page.number,
             "box": [round(v) for v in box], "text": text, "style": style}
    if table is not None:
        block["table"] = table
    book.blocks.append(block)


def _paragraph(book: _Book, page: PageLines, paragraph: Paragraph) -> None:
    last = paragraph.lines[-1]
    at = chapter_mention(last)
    if at is not None:  # it says where a handout belongs, and is no part of its title
        spans, mention = last.spans[:at], " ".join("".join(s.text for s in last.spans[at:]).split())
        title = [*paragraph.lines[:-1], *([Line(last.box, spans)] if any(s.text.strip() for s in spans) else [])]
        if title:
            _paragraph(book, page, Paragraph(paragraph.style, title))
        over = book.blocks[-1] if book.blocks else None
        book.opposite = bool(over and over["page"] == page.number and _OPPOSITE.match(over["text"]))
        if book.opposite:  # the title of the facing page
            mention = f"{_OPPOSITE.match(over['text'])[0]}{mention}"
            over["text"] = _OPPOSITE.sub("", over["text"])
            over["headings"] = book.headings.add(over["style"], over["text"])
        book.handout = book.headings.handout()
        _add(book, page, "text", "body", last.box, mention, book.handout)
        book.blocks[-1]["mention"] = True
        return
    text = book.words.join([ln.text for ln in paragraph.lines])
    if not text:
        return
    byline = paragraph.style in HEADING_LEVELS and _BYLINE.fullmatch(text)
    heading = not byline and paragraph.style in HEADING_LEVELS and len(text) < 120 and text != UNKNOWN
    box = union(ln.box for ln in paragraph.lines)
    if heading and _goes_on(book, page, paragraph.style, text, box):
        title = book.blocks[-1]
        title["text"] = f"{title['text']} {text}"
        title["box"] = [round(v) for v in union([tuple(title["box"]), box])]
        title["headings"] = book.headings.add(paragraph.style, title["text"])
        return
    subtitle = heading and _is_subtitle(book, page, paragraph.style, text)
    heading = heading and not subtitle
    headings = book.headings.add(paragraph.style, text) if heading else book.headings.current()
    style = "chapter" if heading and is_chapter_number(text) else "byline" if byline \
        else "body" if subtitle else paragraph.style
    _add(book, page, "text", style, box, text, headings)
    if subtitle:
        book.subtitle = book.blocks[-1]


def _goes_on(book: _Book, page: PageLines, style: str, text: str, box: Box) -> bool:
    """A title's second line, right under the first, that starts in small letters."""
    last = book.blocks[-1] if book.blocks else None
    return bool(last) and last["page"] == page.number and last["style"] == style and text[0].islower() \
        and -4 <= box[1] - last["box"][3] <= 8 and abs(box[0] - last["box"][0]) <= 8


def _is_subtitle(book: _Book, page: PageLines, style: str, text: str) -> bool:
    """The smaller line under a title that says what adventure it names, and the line it runs on to."""
    last = book.blocks[-1] if book.blocks else None
    if style != "minor-title" or not last or last["page"] != page.number:
        return False
    if last is book.subtitle:
        return text[0].islower()
    return last["style"] == "chapter" and bool(_SUBTITLE.match(text))


def _float(book: _Book, page: PageLines, item: _Float) -> None:
    headings = book.headings.current()
    if item.table:
        table = item.table
        headings = next((b["headings"] for b in reversed(book.blocks) if b["page"] == page.number
                         and b["kind"] == "text" and b["style"] in HEADING_LEVELS and table.title
                         and b["text"].casefold() == table.title.casefold()
                         and b["headings"][:-1] == headings[:-1]), headings)  # its own section's, right before this one
        rows = [" | ".join(row) for row in table.rows]
        _add(book, page, "table", "table", table.box, "\n".join(rows), headings,
             {"title": table.title, "rows": table.rows})
        return
    width = item.box[2] - item.box[0]
    lines = same_row(item.lines)
    if item.kind == "sidebar" and width > page.width * 0.6:
        ordered = in_order(lines, item.box[0], item.box[2])
    else:
        ordered = [(ln, (0, 0)) for ln in sorted(lines, key=lambda ln: (round(ln.box[1] / 3), ln.box[0]))]
    said = paragraphs(ordered)
    text = "\n".join(t for t in (book.words.join([ln.text for ln in p.lines]) for p in said) if t)
    title, _, under = text.partition("\n")
    if item.kind == "sidebar" and (era := _BANNER_ERA.fullmatch(under)):
        heading = f"{title} {era[1]}"  # the records take the mark off, and give its era to all under it
        _add(book, page, "text", "section", union(ln.box for ln in item.lines), heading,
             book.headings.add("section", heading))
    elif text:
        # a picture may stand in a frame: what is in it is no sidebar's when all of it is set as a caption
        # (a diagram's labels are set so too, but end no sentence)
        captioned = item.kind == "sidebar" and text.endswith(".") and all(line_style(ln) == "caption" for ln in lines)
        kind = "caption" if captioned else item.kind
        style = {"caption": "caption", "text": "quote"}.get(kind, "sidebar")
        _add(book, page, kind, style, union(ln.box for ln in item.lines), text, headings)
        if item.mark:
            book.blocks[-1][item.mark] = True
        if item.mark == "callout":
            return
        if style == "sidebar" and any(is_prose_font(s.font) for ln in item.lines for s in ln.spans if s.text.strip()):
            book.blocks[-1]["prose"] = True  # words, not only a box's or a diagram's labels
        leads = [bold for p in said if (bold := run_in(p.lines[0]))]
        if style == "sidebar" and leads:
            book.blocks[-1]["leads"] = leads  # the bold words that open its lines
