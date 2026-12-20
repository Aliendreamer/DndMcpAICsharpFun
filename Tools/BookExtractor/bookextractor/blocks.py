"""Prose blocks of a book for the app's search chunks: the printed headings and the text between them.

`build_blocks(pages, slug)` returns `{"type": "section_header" | "text", "text", "page", "level"}` items in page then
reading order (`level` is None on text). Headings and their levels come from the section reader
(`parsers.sections.read_sections`); a chapter title is a level-1 header and every section sits one level below its read
level (so a section outside any chapter is level 2 too). A heading wrapped onto two lines is one header. Every other line is text, sidebars and margin notes included
(table rows stay as lines of a text item); running heads and page numbers are already out of `reading_order`.
Text breaks at a heading, at a page (so a chunk's page number stays right) and at a paragraph break (a gap or a
column change), so a table stays apart from the prose around it. Chapter running feet are cut out.
"""
from __future__ import annotations

import re
from dataclasses import replace

from .assemble import _restore_drop_caps, book_context
from .layout import join_hyphens, reading_order
from .model import Line, Page
from .names import build_vocabulary
from .pages import classify_page
from .parsers.sections import chapter_titles, read_sections

_WORD = r"[A-Z][A-Z'\u2019&-]*(?=\s|$)"
# a chapter running foot, alone or glued to a body line: "86 CHAPTER 2 | DUNGEON MASTER'S TOOLS" or "... TOOLS 87"
_FOOT = re.compile(rf"(?:\b\d{{1,3}}\s+)?\bCHAPTER\s+\d+\s*\|\s*{_WORD}(?:\s+{_WORD})*(?:\s+\d{{1,3}}\b)?")
_GAP = 0.8  # a vertical gap over this many (smaller) line heights is a paragraph break


def _without_foot(lines: list[Line]) -> list[Line]:
    out = []
    for l in lines:
        t = _FOOT.sub(" ", l.text)
        if t != l.text:
            t = " ".join(t.split())
            if not t:
                continue
            l = replace(l, text=t)
        out.append(l)
    return out


def _breaks(prev: Line, l: Line) -> bool:
    """A paragraph break: a column change (the line starts above the last) or a gap between the two lines."""
    return l.box[1] < prev.box[1] or l.box[1] - prev.box[3] > _GAP * min(prev.height, l.height)


def _key(l: Line) -> tuple:
    return (l.page, l.box, l.text)


def build_blocks(pages: list[Page], book_slug: str) -> list[dict]:
    by_number = {p.number: p for p in pages}
    ctx = book_context(book_slug, by_number)
    kinds = {p.number: classify_page(p) for p in pages}
    ordered = {p.number: reading_order(p) for p in pages if kinds[p.number] in ("rules", "art")}
    listed = [l.text for p in pages if kinds[p.number] in ("index", "toc") for l in p.lines]
    vocab = build_vocabulary((l.text for p in pages if kinds[p.number] == "rules" for l in ordered[p.number]), listed)
    body: list[Line] = []
    for p in pages:
        if p.number in ordered:
            body.extend(_without_foot(join_hyphens(_restore_drop_caps(ordered[p.number], vocab))))
    if not body:
        return []

    sections = read_sections(body, ctx)
    read = ctx.cache.get("character_body") or body  # the lines read_sections read: chapter indices are into these
    chapters = chapter_titles(read)
    at = {id(l): i for i, l in enumerate(read)}

    first_of: dict[tuple, tuple[str, int]] = {}  # a heading's first line -> (title, level)
    skip: set[tuple] = set()  # the other lines of a heading
    for ks, title in chapters:
        lines = [read[k] for k in ks]
        lines.sort(key=lambda l: at[id(l)])
        first_of[_key(lines[0])] = (title, 1)
        skip.update(_key(l) for l in lines[1:])
    for s in sections:  # a chapter is level 1, so every section sits one level below its read level
        first_of[_key(s.lines[0])] = (s.title, s.level + 1)
        skip.update(_key(l) for l in s.lines[1:s.head_lines])

    items: list[dict] = []
    run: list[str] = []
    run_page = 0
    prev: Line | None = None

    def flush() -> None:
        nonlocal run
        if run:
            items.append({"type": "text", "text": " ".join(run), "page": run_page, "level": None})
            run = []

    for l in body:
        k = _key(l)
        if k in first_of:
            flush()
            prev = None
            title, level = first_of[k]
            items.append({"type": "section_header", "text": title, "page": l.page, "level": level})
        elif k in skip:
            continue
        else:
            if run and (l.page != run_page or prev is not None and _breaks(prev, l)):
                flush()
            prev = l
            run_page = l.page
            run.append(l.text.strip())
    flush()
    return items
