"""The book as the claimers see it: its sections, and which record holds which block."""
from __future__ import annotations

from ..words import Vocabulary
from .model import Kind, Record
from .sections import Section


class Book:
    def __init__(self, reading: dict, sections: list[Section], blocks: list[dict]) -> None:
        self.reading = reading
        self.sections = sections
        self.blocks = blocks  # those that are not left out, in reading order
        self.order = {b["id"]: index for index, b in enumerate(blocks)}
        self.records: list[Record] = []
        self.holder: dict[str, Record] = {}
        self.row_tables: set[str] = set()  # tables whose rows are records
        self.words = Vocabulary(b["text"] for b in reading["blocks"])

    def free(self, blocks) -> list[dict]:
        return [b for b in blocks if b["id"] not in self.holder]

    def within(self, section: Section) -> list[dict]:
        """The blocks of a section and all under it that no record holds yet, in reading order."""
        blocks = [b for s in section.walk() for b in s.blocks]
        return sorted(self.free(blocks), key=lambda b: self.order[b["id"]])

    def add(self, record: Record) -> None:
        self.records.append(record)
        for block in record.owned:
            self.holder[block["id"]] = record

    def give(self, record: Record, blocks: list[dict]) -> None:
        record.owned += blocks
        for block in blocks:
            self.holder[block["id"]] = record

    def of(self, kind: Kind) -> list[Record]:
        return [r for r in self.records if r.kind == kind]

    def tables(self):
        """Every table block with its section."""
        for section in self.sections:
            for block in section.blocks:
                if "table" in block:
                    yield section, block
