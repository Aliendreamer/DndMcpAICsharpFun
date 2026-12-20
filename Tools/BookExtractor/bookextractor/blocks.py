"""Prose blocks of a book for the app's search chunks: the printed headings and the text between them.

`build_blocks(pages, slug)` returns `{"type": "section_header" | "text", "text", "page", "level"}` items in page then
reading order (`level` is None on text). Headings and their levels come from the section reader
(`parsers.sections.read_sections`); a chapter title is a level-1 header and pushes the sections under it down by
one. A heading wrapped onto two lines is one header. Every other line is text, sidebars and margin notes included
(table rows stay as lines of a text item); running heads and page numbers are already out of `reading_order`.
Text breaks at a heading and at a page, so a chunk's page number stays right.
"""
from __future__ import annotations

from .assemble import book_context
from .layout import join_hyphens, reading_order
from .model import Line, Page
from .pages import classify_page
from .parsers.sections import UNKNOWN_CHAPTER, Section, chapter_titles, read_sections

_SAME_SIZE = 0.15  # a heading's wrapped second line is set within this fraction of the first line's height


def _key(l: Line) -> tuple:
    return (l.page, l.box, l.text)


def _heading_lines(s: Section) -> list[Line]:
    """The leading lines of a section that make up its title (a wrapped heading is two lines of one size)."""
    words = len(s.title.split())
    first = s.lines[0]
    out = [first]
    have = len(first.text.split())
    for l in s.lines[1:]:
        if have >= words or l.page != first.page or abs(l.height - first.height) > _SAME_SIZE * first.height:
            break
        out.append(l)
        have += len(l.text.split())
    return out


def build_blocks(pages: list[Page], book_slug: str) -> list[dict]:
    by_number = {p.number: p for p in pages}
    ctx = book_context(book_slug, by_number)
    body: list[Line] = []
    for p in pages:
        if classify_page(p) in ("rules", "art"):
            body.extend(join_hyphens(reading_order(p)))
    if not body:
        return []

    sections = read_sections(body, ctx)
    chapters = chapter_titles(ctx.cache.get("character_body") or body) if sections else chapter_titles(body)
    chapter_names = {t for _, t in chapters} | {UNKNOWN_CHAPTER}

    first_of: dict[tuple, tuple[str, int]] = {}  # a heading's first line -> (title, level)
    skip: set[tuple] = set()  # the other lines of a heading
    ctx_body = ctx.cache.get("character_body") or body
    for ks, title in chapters:
        lines = sorted((ctx_body[k] for k in ks), key=lambda l: next(i for i, b in enumerate(ctx_body) if b is l))
        first_of[_key(lines[0])] = (title, 1)
        skip.update(_key(l) for l in lines[1:])
    for s in sections:
        lines = _heading_lines(s)
        offset = 1 if s.parents and s.parents[0] in chapter_names else 0
        first_of[_key(lines[0])] = (s.title, s.level + offset)
        skip.update(_key(l) for l in lines[1:])

    items: list[dict] = []
    run: list[str] = []
    run_page = 0

    def flush() -> None:
        nonlocal run
        if run:
            items.append({"type": "text", "text": " ".join(run), "page": run_page, "level": None})
            run = []

    for l in body:
        k = _key(l)
        if k in first_of:
            flush()
            title, level = first_of[k]
            items.append({"type": "section_header", "text": title, "page": l.page, "level": level})
        elif k in skip:
            continue
        else:
            if run and l.page != run_page:
                flush()
            run_page = l.page
            run.append(l.text.strip())
    flush()
    return items
