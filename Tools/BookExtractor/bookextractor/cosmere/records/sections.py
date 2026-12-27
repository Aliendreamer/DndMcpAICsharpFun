"""The reading as a tree of headings, without the parts of the book that are no records."""
from __future__ import annotations

import re
from dataclasses import dataclass, field

from .model import Chapter, LeftOut

_NUMBER = re.compile(r"^(chapter|appendix) \w{1,3}$", re.I)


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


def left_out(block: dict, reading: dict) -> LeftOut | None:
    """Why a block is no record's: the book's own front and back matter."""
    chapter = block["headings"][0].casefold() if block["headings"] else ""
    parts = [c for c in reading["contents"] if c["level"] == 1]
    part = next((c["title"].casefold() for c in reversed(parts) if c["page"] <= block["page"]), "")
    if chapter in (Chapter.CONTENTS, Chapter.TABLE_OF_CONTENTS):
        return LeftOut.CONTENTS
    if parts and block["page"] < parts[0]["page"]:
        return LeftOut.CREDITS
    if part == Chapter.CHARACTER_SHEET:
        return LeftOut.ADVERTISING if block["page"] == reading["report"]["pages"] else LeftOut.CHARACTER_SHEET
    if Chapter.ACKNOWLEDGMENTS in (part, chapter):
        return LeftOut.CREDITS
    return LeftOut.LEGEND if _is_legend(block) else None


def _is_legend(block: dict) -> bool:
    table = block.get("table")
    if table:
        firsts = [row[0].casefold() for row in table["rows"]]
        symbols = all(f.startswith("[") and f.endswith("]") for f in firsts)
        return symbols or [c.casefold() for c in table["rows"][0]] == ["icon", "meaning"]
    return block["kind"] == "sidebar" and " ".join(block["text"].split()).casefold().startswith("icon meaning")


def build(blocks: list[dict]) -> tuple[list[Section], list[dict]]:
    """Every section, parents before their children and otherwise in the book's order; and the blocks under no heading."""
    found: dict[tuple[str, ...], Section] = {}
    tops: list[Section] = []
    loose: list[dict] = []

    def section(path: tuple[str, ...]) -> Section:
        if path not in found:
            found[path] = Section(path)
            (section(path[:-1]).children if len(path) > 1 else tops).append(found[path])
        return found[path]

    for index, block in enumerate(blocks):
        path = tuple(block["headings"])
        # a chapter's number stands before its title and belongs to the chapter the title names
        if len(path) == 1 and _NUMBER.match(path[0]) and index + 1 < len(blocks):
            after = blocks[index + 1]["headings"]
            if after and after[0].startswith(f"{path[0]}:"):
                path = (after[0],)
        if path:
            section(path).blocks.append(block)
        else:
            loose.append(block)
    return [s for top in tops for s in top.walk()], loose
