"""The reading as a tree of headings, without the parts of the book that are no records."""
from __future__ import annotations

import re
from dataclasses import dataclass, field

from ..words import Vocabulary
from .model import ASIDES, ERA_MARK, Chapter, LeftOut, is_title, unmarked

_NUMBER = re.compile(r"^(chapter|appendix|part) \w{1,3}$", re.I)
_ADDRESS = re.compile(r"(?:www\.)?[a-z0-9-]+\.com", re.I)
_SENTENCE_ENDS = (".", ":", "!", "?", "”", "…")  # a bracket ends no sentence that goes on in lower case
_HALF = re.compile(r"([^\W\d_]+)-$")  # a word cut at its hyphen
_FIRST = re.compile(r"[^\W\d_]*")
_LABELS = 8  # blocks on a page before it is a chart and not a title page
_SENTENCE = 40  # characters of a line of running words
_SPLIT_BADGE = re.compile(r"\b(?:E ra ([12])|ra ([12]) E)\b")


@dataclass
class Section:
    path: tuple[str, ...]
    blocks: list[dict] = field(default_factory=list)  # its own, in reading order
    children: list["Section"] = field(default_factory=list)

    @property
    def name(self) -> str:
        return self.path[-1]

    def walk(self):
        yield self
        for child in self.children:
            yield from child.walk()


def drawn_charts(blocks: list[dict]) -> set[int]:
    """The pages of names and drawings: many labels, and not one sentence or table."""
    pages: dict[int, list[dict]] = {}
    for block in blocks:
        pages.setdefault(block["page"], []).append(block)
    return {page for page, found in pages.items() if len(found) >= _LABELS and not any(map(_says, found))}


def _says(block: dict) -> bool:
    return "table" in block or any(len(line) >= _SENTENCE or line.rstrip().endswith(_SENTENCE_ENDS)
                                   for line in block["text"].split("\n"))


_BANNER_LINES = ("heroic path", "metalborn path")


def left_out(block: dict, reading: dict) -> LeftOut | None:
    """Why a block is no record's: the book's own front and back matter."""
    chapter = block["headings"][0].casefold() if block["headings"] else ""
    parts = [c for c in reading["contents"] if c["level"] == 1]
    part = next((c["title"].casefold() for c in reversed(parts) if c["page"] <= block["page"]), "")
    if chapter in (Chapter.CONTENTS, Chapter.TABLE_OF_CONTENTS):
        return LeftOut.CONTENTS
    if parts and block["page"] < parts[0]["page"]:
        return LeftOut.CREDITS
    if part.startswith(Chapter.CHARACTER_SHEET):  # one book has a sheet, another its sheets
        return LeftOut.ADVERTISING if block["page"] == reading["report"]["pages"] else LeftOut.CHARACTER_SHEET
    if block["page"] == reading["report"]["pages"] and any(  # the back cover, under the game's own logo
            b["page"] == block["page"] and b["text"].casefold() == "roleplaying game" for b in reading["blocks"]):
        return LeftOut.ADVERTISING
    if block["style"] == "body" and block["text"].casefold() in _BANNER_LINES:  # a path's banner under its name
        return LeftOut.LABEL
    if Chapter.ACKNOWLEDGMENTS in (part, chapter) or part == Chapter.CREDITS or block["style"] == "byline":
        return LeftOut.CREDITS
    if block["kind"] == "sidebar" and _ADDRESS.fullmatch(block["text"].split("\n")[-1].strip()):
        return LeftOut.ADVERTISING  # a box that ends in the game's address
    return LeftOut.LEGEND if _is_legend(block) else None


def _is_legend(block: dict) -> bool:
    table = block.get("table")
    if table:
        firsts = [row[0].casefold() for row in table["rows"]]
        symbols = all(f.startswith("[") and f.endswith("]") for f in firsts)
        return symbols or [c.casefold() for c in table["rows"][0]] == ["icon", "meaning"]
    return block["kind"] == "sidebar" and " ".join(block["text"].split()).casefold().startswith("icon meaning")


def _badges_in_order(block: dict) -> dict:
    """The badge's large letter and its small ones are read apart; the words are what the page shows."""
    def right(text: str) -> str:
        return _SPLIT_BADGE.sub(lambda m: f"Era {m[1] or m[2]}", text)

    made = {**block, "text": right(block["text"])}
    if table := block.get("table"):
        made["table"] = {"title": right(table["title"]), "rows": [[right(c) for c in row] for row in table["rows"]]}
    return made


def take_era(block: dict) -> dict:
    """A block without the era marks of its titles and headings and without a line that is nothing but a mark.
    `era` is the mark's: the block's own, else the one of the nearest heading over it."""
    block = _badges_in_order(block)
    headings, marks, era = [], [], None
    for heading in block["headings"]:
        heading, marked = unmarked(heading)
        headings.append(heading)
        marks.append(marked)
        era = marked or era
    made = {**block, "headings": headings, "marks": marks}
    table = block.get("table")
    if table:
        title, marked = unmarked(table["title"])
        made["table"], era = {**table, "title": title}, marked or era
    elif is_title(block):
        made["text"], marked = unmarked(block["text"])
        era = marked or era
    else:
        lines = block["text"].split("\n")
        marks = [ERA_MARK.fullmatch(line.strip()) for line in lines]
        if any(marks):
            made["text"] = "\n".join(line for line, mark in zip(lines, marks) if not mark)
            era = int(next(m for m in marks if m)[1])
            if block["kind"] == "sidebar" and len(lines) == 2:
                made["badge"] = era
            if marks[0] and len(lines) == 2:  # the badge over a part's title leaves the title alone on its line
                made["banner"] = True
    if era:
        made["era"] = era
    return made


def era_down(blocks: list[dict]) -> list[dict]:
    """A banner right under a heading, a line of it nothing but an era's badge, marks the whole part the heading
    stands over; a heading with a mark of its own, or a banner nearer by, keeps its era."""
    seen, banners = set(), {}
    for block in blocks:
        path = tuple(block["headings"])
        if not is_title(block) and path and path not in seen:
            seen.add(path)
            if "badge" in block:
                banners[path] = block["badge"]
    if not banners:
        return blocks
    made = []
    for block in blocks:
        path, marks = tuple(block["headings"]), block["marks"]
        for depth in range(len(path), 0, -1):  # the nearest says
            if era := marks[depth - 1] or banners.get(path[:depth]):
                block = {**block, "era": block.get("badge") or era}
                break
        made.append(block)
    return made


def join_cut(blocks: list[dict], words: Vocabulary) -> list[dict]:
    """A paragraph that a column, a page or a picture cut is one block again, which keeps the blocks it is made of
    as its `parts`. It goes on where nothing ended it and the next words begin in lower case."""
    made: list[dict] = []
    last: int | None = None  # where the paragraph stands that may go on
    tabled = {b["page"] for b in blocks if b["kind"] == "table"}
    for block in blocks:
        if block["kind"] == "table":
            # a page of tables may lie between a sentence's two halves; a table beside its words ends it
            if last is not None and parts(made[last])[-1]["page"] == block["page"]:
                last = None
        if block["kind"] == "text" and block["style"] not in ASIDES:
            before = made[last] if last is not None else None
            if before and _goes_on(before, block):
                style = before["style"] if before["style"] == block["style"] else "body"
                made[last] = {**before, "style": style, "text": _joined(before["text"], block["text"], words),
                              "parts": [*parts(before), block]}
                continue
            # nor does such a page's footnote end it
            if not (before and block["page"] in tabled and block["style"] not in ("body", "flavour")
                    and parts(before)[-1]["page"] != block["page"]):
                last = len(made)
        made.append(block)
    return made


def parts(block: dict) -> list[dict]:
    """The reading's blocks that a block is made of."""
    return block.get("parts", [block])


def _goes_on(before: dict, block: dict) -> bool:
    return {before["style"], block["style"]} <= {"body", "flavour"} \
        and before["headings"] == block["headings"] and block["text"][:1].islower() \
        and not before["text"].endswith(_SENTENCE_ENDS)


def _joined(start: str, rest: str, words: Vocabulary) -> str:
    half = _HALF.search(start)
    if half:
        tail = _FIRST.match(rest)[0]
        whole = f"{half[1]}{tail}".lower()
        return (start[:-1] if words.words[whole] else start) + rest
    return start + rest if start.endswith(("—", "/")) else f"{start} {rest}"


def build(blocks: list[dict]) -> tuple[list[Section], list[dict]]:
    """Every section, parents before their children and otherwise in the book's order; and the blocks under no heading."""
    found: dict[tuple, Section] = {}
    tops: list[Section] = []
    loose: list[dict] = []

    def section(path: tuple[str, ...], marks: tuple) -> Section:
        key = tuple(zip(path, marks))  # two parts of one name are two where their eras differ
        if key not in found:
            found[key] = Section(path)
            (section(path[:-1], marks[:-1]).children if len(path) > 1 else tops).append(found[key])
        return found[key]

    for index, block in enumerate(blocks):
        path = tuple(block["headings"])
        # a chapter's number stands before its title and belongs to the chapter the title names
        if len(path) == 1 and _NUMBER.match(path[0]) and index + 1 < len(blocks):
            after = blocks[index + 1]["headings"]
            if after and after[0].startswith(f"{path[0]}:"):
                path = (after[0],)
        if path:
            marks = block.get("marks", [])
            section(path, tuple(marks[i] if i < len(marks) else None for i in range(len(path)))).blocks.append(block)
        else:
            loose.append(block)
    return [s for top in tops for s in top.walk()], loose
