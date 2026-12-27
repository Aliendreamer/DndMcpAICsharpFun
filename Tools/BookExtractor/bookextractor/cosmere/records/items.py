"""Weapons, armour, equipment, vehicles, lodging, fabrials, their traits and the starting kits."""
from __future__ import annotations

import re
from enum import StrEnum

from .book import Book
from .model import (EMPTY_CELL, UNREADABLE, Check, Dropped, Kind, Record, camel, is_title, plain, text_of,
                    unmarked, unstarred)
from .sections import Section


class Column(StrEnum):
    """Columns that say what a table lists, in lower case."""
    DAMAGE = "damage"
    DEFLECT = "deflect value"
    VEHICLE = "vehicle"
    LODGING = "lodging"
    MOUNT = "mount"
    NAME = "name"
    TYPE = "type"
    STATE = "state"
    TIER = "tier"
    CHARGES = "charges"
    WEIGHT = "weight"
    TRAITS = "traits"
    EXPERT_TRAITS = "expert traits"


class Heading(StrEnum):
    WEAPON_TRAITS = "Weapon Traits"
    ARMOR_TRAITS = "Armor Traits"
    WEAPONS = "Weapons"
    ARMOR = "Armor"
    EQUIPMENT = "Equipment"
    MOUNTS = "Mounts"
    STANDARD_FABRIALS = "Standard Fabrials"
    UNIQUE_FABRIALS = "Unique Fabrial Effects"
    STARTING_KITS = "Starting Kits"


_TRAIT = re.compile(r"^([A-Z][A-Za-z-]+(?: [A-Z][A-Za-z-]+){0,2}(?: \[[^\]]+\])?)\. +(.+)$", re.S)
_OWN_TRAIT = "Unique:"  # an expert trait said in words
_WEAPON_LABELS = ("Skill:", "Damage:")
_BOX_LINE = re.compile(r"^(Skill|Damage|Range|Traits|Expert Traits|Weight|Price)(?: \(([^()]+)\))?: +(.+)$")
_RUN_IN = re.compile(r"^([A-Z][^.:]{1,60}?)\. +(.+)$", re.S)
_BADGE = re.compile(r"E ?RA ([12])\s+(?=[A-Z])", re.I)  # the era's badge, read before a description
_TIER = re.compile(r"^Tier (\d+) Unique Fabrial Effect\s*")
_CHARGES = re.compile(r"^Charges\. This fabrial has (\d+) charges?\.$")
_DRAWBACK, _UPGRADE = "Drawback. ", "Upgrade. "
_LABELLED = re.compile(r"^([A-Z][A-Za-z, ]{2,40}): +(.+)$", re.S)


def boxed_weapon(section: Section, book: Book) -> list[Record]:
    """A box that prints one weapon: its name, then a line for each value under its printed label."""
    made = []
    for block in book.free(section.blocks):
        name, *lines = block["text"].split("\n")
        if block["kind"] != "sidebar" or not lines or not lines[0].startswith(_WEAPON_LABELS[0]) \
                or not any(line.startswith(_WEAPON_LABELS[1]) for line in lines):
            continue
        record = Record(Kind.WEAPON, name, [Heading.WEAPONS], [block])
        while lines and (found := _BOX_LINE.match(lines[0])):
            label, needs, value = found[1], found[2], found[3]
            listed = label.casefold() in (Column.TRAITS, Column.EXPERT_TRAITS)
            record.fields[camel(label)] = _listed(value) if listed else value
            record.drop(Dropped.PRINTED_LABEL, label)
            if needs:  # the expertise that gives the expert traits
                record.fields["expertise"] = needs
            lines = lines[1:]
        record.text = "\n".join(lines)
        made.append(record)
    return made


def traits(section: Section, book: Book) -> list[Record]:
    place = {Heading.WEAPON_TRAITS: Heading.WEAPONS, Heading.ARMOR_TRAITS: Heading.ARMOR}.get(section.name)
    if not place:
        return []
    made: list[Record] = []
    for block in book.free(section.blocks):
        found = block["kind"] == "text" and _TRAIT.match(block["text"])
        if found:
            made.append(Record(Kind.TRAIT, found[1], [place], [block], text=found[2]))
    return made


def rows(section: Section, book: Book) -> list[Record]:
    """A record for each row of a table of things. The table itself stays with the words around it."""
    made = []
    for block in book.free(section.blocks):
        table = block.get("table")
        if not table:
            continue
        header = [c.casefold() for c in table["rows"][0]]
        sort = _sort(header, table["title"], section)
        if not sort:
            continue
        kind, name_column, place = sort
        book.row_tables.add(block["id"])
        group = ""
        for row in table["rows"][1:]:
            if row[0] and not any(row[1:]):  # only the first cell: it names the rows after it
                group = row[0]
                continue
            record = _row(kind, block, table["rows"][0], row, header.index(name_column), place)
            if name_column == Column.STATE:  # one thing's states: the part it stands in names it
                record.name = f"{section.path[0]} ({record.name})"
            if group:
                record.fields["group"] = group
            made.append(record)
    return made


def _sort(header: list[str], title: str, section: Section) -> tuple[Kind, Column, list[str]] | None:
    heading = title.split(":")[-1].strip() or section.name
    if Column.DAMAGE in header and Column.TYPE in header:
        return Kind.WEAPON, Column.TYPE, [heading]
    if Column.DAMAGE in header and Column.STATE in header:
        return Kind.WEAPON, Column.STATE, [Heading.WEAPONS]
    if Column.DEFLECT in header:
        return Kind.ARMOR, Column.TYPE, [Heading.ARMOR]
    if Column.VEHICLE in header:
        return Kind.VEHICLE, Column.VEHICLE, []
    if Column.LODGING in header:
        return Kind.LODGING, Column.LODGING, []
    if Column.MOUNT in header:
        return Kind.EQUIPMENT, Column.MOUNT, [Heading.MOUNTS]
    if Column.NAME in header and Column.CHARGES in header:
        return Kind.FABRIAL, Column.NAME, [Heading.STANDARD_FABRIALS]
    if header[:2] == [Column.NAME, Column.WEIGHT]:
        return Kind.EQUIPMENT, Column.NAME, [Heading.EQUIPMENT]
    return None


def _row(kind: Kind, block: dict, header: list[str], row: list[str], name_at: int, place: list[str]) -> Record:
    name, era = unmarked(row[name_at].strip(" *"))
    record = Record(kind, name, place, [], shown=[block], starred=row[name_at].strip().endswith("*"))
    era = era or block.get("era")  # or the mark of the table's title or of a heading over it
    for at, column in enumerate(header):
        if at == name_at or not column:
            continue
        cell, of_cell = unmarked(unstarred(row[at].strip()) if at < len(row) else "")
        era = era or of_cell
        listed = column.casefold() in (Column.TRAITS, Column.EXPERT_TRAITS)
        if not cell or UNREADABLE in cell:
            record.ask(Check.COMPLETE, f"the column {column} can't be read")
        elif listed:
            record.fields[camel(column)] = [] if cell == EMPTY_CELL else _listed(cell)
        else:
            record.fields[camel(column)] = cell
    if era:
        record.fields["era"] = era
    return record


def _listed(cell: str) -> list[str]:
    """Traits parted by commas outside brackets; one said in words stays whole."""
    if cell.startswith(_OWN_TRAIT):
        return [cell]
    return [t.strip() for t in re.split(r",\s*(?![^\[(]*[\])])", cell) if t.strip()]


def _base(name: str) -> str:
    return plain(re.sub(r"\s*[\[(].*$", "", name))


def _qualifiers(name: str) -> set[str]:
    inside = re.search(r"\((.*)\)", name)
    return {plain(part) for part in re.split(r"[;,]", inside[1])} if inside else set()


def _described(name: str, records: list[Record]) -> list[Record]:
    """The rows a paragraph that opens with this name is about."""
    base = _base(name)
    wanted = {q for q in _qualifiers(name) if "charge" not in q}  # "(red; 4 charges)": the count is not the name
    found = [r for r in records if _base(r.name) == base and wanted <= _qualifiers(r.name)]
    if not found and " " in name:  # "Potent Poison" for "Poison (potent, …)"
        first, rest = name.split(" ", 1)
        found = [r for r in records if _base(r.name) == plain(rest) and plain(first) in _qualifiers(r.name)]
    return found


def describe(section: Section, book: Book) -> list[Record]:
    """Under the tables, a paragraph that opens with a row's name is its description; so is what follows it."""
    kind, place = {Heading.EQUIPMENT: (Kind.EQUIPMENT, Heading.EQUIPMENT),
                   Heading.STANDARD_FABRIALS: (Kind.FABRIAL, Heading.STANDARD_FABRIALS)}.get(section.name, (None, None))
    records = [r for r in book.records if r.kind == kind and r.place == [place]]
    current: list[Record] = []
    for block in book.free(section.blocks):
        if not records or block["kind"] != "text" or is_title(block) or block["style"] != "body":
            continue
        opens = _RUN_IN.match(block["text"])
        found = _described(opens[1], records) if opens else []
        said = opens[2] if found else block["text"]
        badge = found and _BADGE.match(said)
        if badge and {r.fields.get("era") for r in found} == {int(badge[1])}:  # the rows have their era already
            said = said[badge.end():]
            found[0].drop(Dropped.PRINTED_LABEL, badge[0].strip())
        if found:
            current = found
            if kind == Kind.FABRIAL:
                _charges(found, opens[1], block["page"])
        if current:
            book.give(current[0], [block])
            if found:  # the row's name, with the count the table has too
                current[0].drop(Dropped.ROW_NAME, opens[1])
            for record in current:
                record.text = "\n".join(t for t in (record.text, said) if t)
                if record is not current[0]:
                    record.shown.append(block)
    return []


def _charges(records: list[Record], opening: str, page: int) -> None:
    said = re.search(r"(\w+) charges?\)", opening)
    for record in records:
        listed = record.fields.get(Column.CHARGES)
        if said and listed and said[1] != listed:
            record.ask(Check.SECOND_PRINT, f"the description says {said[1]} charges, the table {listed}", page)


def mounts(section: Section, book: Book) -> list[Record]:
    """A mount's own entry."""
    if len(section.path) < 2 or section.path[-2] != Heading.MOUNTS:
        return []
    for record in book.of(Kind.EQUIPMENT):
        if record.place == [Heading.MOUNTS] and plain(record.name) == plain(section.name):
            blocks = book.within(section)
            record.text = text_of(blocks, section.name)
            book.give(record, blocks)
    return []


def unique_fabrials(section: Section, book: Book) -> list[Record]:
    path = section.path
    if len(path) < 2 or path[-2] != Heading.UNIQUE_FABRIALS:
        return []
    blocks = book.within(section)
    if not blocks:
        return []
    fields: dict = {}
    said = []
    dropped = []
    for block in blocks:
        if is_title(block) or block["style"] == "caption":
            continue
        text = block["text"]
        tier, charges = _TIER.match(text), _CHARGES.match(text)
        if tier:
            fields["tier"] = int(tier[1])
            dropped.append((Dropped.PRINTED_LABEL, tier[0]))
            text = text[tier.end():]
        if charges:
            fields["charges"] = int(charges[1])
            dropped.append((Dropped.NUMBER_IN_FIELD, text))
        elif text.startswith((_DRAWBACK, _UPGRADE)):
            label = _DRAWBACK if text.startswith(_DRAWBACK) else _UPGRADE
            fields[camel(label)] = text.removeprefix(label)
            dropped.append((Dropped.PRINTED_LABEL, label))
        elif text:
            said.append(text)
    record = Record(Kind.FABRIAL, section.name, [Heading.UNIQUE_FABRIALS], blocks, fields=fields,
                    text="\n".join(said), dropped=dropped)
    for key in ("tier", "charges"):
        if key not in fields:
            record.ask(Check.COMPLETE, f"the effect's {key} can't be read")
    return [record]


def kits(section: Section, book: Book) -> list[Record]:
    path = section.path
    if len(path) < 2 or path[-2] != Heading.STARTING_KITS:
        return []
    blocks = book.within(section)
    if not blocks:
        return []
    found = (_LABELLED.match(b["text"]) for b in blocks)
    fields = {camel(m[1].replace(",", "")): m[2] for m in found if m}
    record = Record(Kind.STARTING_KIT, section.name, [], blocks, fields=fields, text=text_of(blocks, section.name))
    if not fields:
        record.ask(Check.COMPLETE, "no line of the kit was read")
    return [record]


def check(book: Book) -> None:
    """Every trait of a weapon or armour has its words, every starred item its footnote and every unique fabrial
    its row."""
    _footnotes(book)
    known: dict[str, set] = {}
    for trait in book.of(Kind.TRAIT):
        known.setdefault(trait.place[0], set()).add(_base(trait.name))
    for kind, place in ((Kind.WEAPON, Heading.WEAPONS), (Kind.ARMOR, Heading.ARMOR)):
        if place not in known:  # a small book that prints no traits has nothing to check them against
            continue
        for item in book.of(kind):
            listed = item.fields.get("traits", []) + item.fields.get("expertTraits", [])
            for name in dict.fromkeys(t for t in listed if not t.startswith(_OWN_TRAIT)):
                if _base(name) not in known.get(place, set()):
                    item.ask(Check.NAME, f"no record of the trait {name}")
    _check_unique(book)


def _footnotes(book: Book) -> None:
    """A starred item with no words of its own says its footnote: the one note of a star on its table's page."""
    notes: dict[int, list[dict]] = {}
    for block in book.blocks:
        if block["kind"] != "table" and block["text"].startswith("*"):
            notes.setdefault(block["page"], []).append(block)
    for item in book.of(Kind.EQUIPMENT):
        if not item.starred or item.text:
            continue
        found = notes.get(item.page, [])
        if len(found) == 1 and not any(mark in found[0]["text"][1:] for mark in "*†"):
            item.text = found[0]["text"].lstrip("* ")
            item.shown.append(found[0])
        else:
            item.ask(Check.COMPLETE, "no footnote on the page is plainly the one of this item's star")


def _check_unique(book: Book) -> None:
    effects = {plain(r.name): r for r in book.of(Kind.FABRIAL) if r.place == [Heading.UNIQUE_FABRIALS]}
    for _, block in book.tables():
        header = [c.casefold() for c in block["table"]["rows"][0]]
        if header[:3] != [Column.TIER, Column.TYPE, Column.CHARGES]:
            continue
        for row in block["table"]["rows"][1:]:
            effect = effects.pop(plain(row[1]), None)
            if not effect:
                holder = book.holder[block["id"]]
                holder.ask(Check.NAME, f"no entry for the fabrial effect {row[1]}", block["page"])
                continue
            for key, printed in (("tier", row[0]), ("charges", row[2])):
                if key in effect.fields and str(effect.fields[key]) != printed:
                    effect.ask(Check.SECOND_PRINT,
                               f"the table prints {key} {printed}, the entry {effect.fields[key]}", block["page"])
        for effect in effects.values():
            effect.ask(Check.NAME, "the table of effects has no row for this one")
