"""The tiles of a chart over two pages: an entry each, in the group whose banner stands over it."""
from __future__ import annotations

from .book import Book
from .model import Dropped, Kind, Record
from .sections import Section

_ROW = 30  # banners this close in height stand in one row


def claim(section: Section, book: Book) -> list[Record]:
    blocks = book.free(section.blocks)
    tiles = [b for b in blocks if "tile" in b]
    if not tiles:
        return []
    banners = [b for b in blocks if b.get("chart") == "group"]
    first = min(b["page"] for b in tiles + banners)
    width = book.reading["pageSize"][0]

    def middle(block: dict) -> float:  # across the two pages side by side
        return (block["box"][0] + block["box"][2]) / 2 + (block["page"] - first) * width

    made: list[Record] = []
    grouped: set[str] = set()
    for tile in tiles:
        banner = _banner(tile, banners, middle)
        group = banner["text"] if banner else ""
        name, title, marks = (tile["tile"][key] for key in ("name", "title", "marks"))
        text = tile["text"].split("\n")[1 + len(marks) + bool(title):]
        fields = {key: value for key, value in (("group", group), ("title", title)) if value}
        record = Record(Kind.CHART_ENTRY, name, [p for p in (section.name, group) if p], [tile],
                        fields=fields, text="\n".join(text))
        for mark in marks:
            record.drop(Dropped.CHART_SYMBOL, mark)
        if banner and banner["id"] not in grouped:
            grouped.add(banner["id"])
            record.owned.append(banner)
        made.append(record)
    # the chart's title, and a banner over no tile, are the first entry's to hold
    for block in blocks:
        if block.get("chart") and block["id"] not in grouped:
            made[0].owned.append(block)
            made[0].drop(Dropped.CHART_BANNER, block["text"])
    return made


def _banner(tile: dict, banners: list[dict], middle) -> dict | None:
    """The nearest banner of the lowest row above the tile; a tile above every banner takes the row under it."""
    above = [b for b in banners if b["box"][1] <= tile["box"][1]]
    found = above or banners
    if not found:
        return None
    edge = (max if above else min)(b["box"][1] for b in found)
    row = [b for b in found if abs(b["box"][1] - edge) <= _ROW]
    return min(row, key=lambda b: abs(middle(b) - middle(tile)))
