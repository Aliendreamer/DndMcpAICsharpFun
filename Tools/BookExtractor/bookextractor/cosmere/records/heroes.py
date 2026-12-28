"""Ready-made heroes: the two pages of a filled-in character sheet are one record."""
from __future__ import annotations

import re

from ..sheets import GROUPS, PORTRAIT, SKILLS
from .model import ATTRIBUTES, Check, Dropped, Kind, Record

_NAME = "character name"
_TALENTS = ("talents", "talents, continued")
_SHORT = {name[:3].casefold(): name for name in ATTRIBUTES} | {"str": "Strength", "spd": "Speed"}
_PAIRS = dict(zip(GROUPS, (ATTRIBUTES[0:2], ATTRIBUTES[2:4], ATTRIBUTES[4:6])))
_NUMBERS = ("health", "focus", "investiture", "deflect")
# one value each, with the name of its field; the order is the one they are read in
_VALUES = {"movement": "movement", "senses range": "sensesRange", "recovery die": "recoveryDie",
           "lifting capacity": "liftingCapacity"}
_WHO = {"purpose": "purpose", "obstacle": "obstacle"}


def heroes(blocks: list[dict]) -> list[Record]:
    """`blocks` are the parts of the sheets. A page with skills opens a hero; the next page of that name is its back."""
    pages: dict[int, list[dict]] = {}
    for block in blocks:
        pages.setdefault(block["page"], []).append(block)
    made: list[tuple[str, list[dict], list[dict]]] = []
    for _, parts in sorted(pages.items()):
        name = _one(parts, _NAME)
        if made and made[-1][0] == name and not made[-1][2] and not _part(parts, SKILLS):
            made[-1][2].extend(parts)
        else:
            made.append((name, parts, []))
    return [_hero(*one) for one in made]


def _part(parts: list[dict], label: str) -> list:
    return next((b["sheet"]["said"] for b in parts if b["sheet"]["label"] == label and b["sheet"]["said"]), [])


def _one(parts: list[dict], label: str) -> str:
    return "\n".join(_part(parts, label))


def _hero(name: str, front: list[dict], back: list[dict]) -> Record:
    record = Record(Kind.HERO, name, [], [*front, *back])
    both = [*front, *back]
    fields = record.fields
    for label in ("level", "paths", "ancestry"):
        fields[label] = _one(both, label)
    fields["level"] = _number(record, both, "level")
    fields["attributes"] = {a.lower(): _number(record, both, a.lower()) for a in ATTRIBUTES}
    fields["defenses"] = {group: _number(record, both, f"{group} defense") for group in GROUPS}
    for label in _NUMBERS:
        fields[label] = _number(record, both, label)
    rows = _part(both, SKILLS)
    fields["skills"] = [f"{skill.title()} {value}" + (f" ({ranks} rank{'s' * (ranks > 1)})" if ranks else "")
                        for skill, _, value, ranks in rows]
    for label, key in _VALUES.items():
        fields[key] = _one(both, label)
    fields["expertises"] = _part(both, "expertises")
    fields["weapons"] = _part(both, "weapons")
    talents = [talent for label in _TALENTS for talent in _part(both, label)]
    fields["talents"] = [t for t in talents if "name" in t]
    fields["equipment"] = _part(both, "armor & equipment")
    if _part(both, "marks"):
        fields["marks"] = _number(record, both, "marks")
    for label, key in _WHO.items():
        fields[key] = _one(both, label)
    fields["goals"] = _part(both, "goals")
    fields["connections"] = _one(both, "connections")
    for key in [key for key, value in fields.items() if value in ("", [])]:
        del fields[key]  # an empty box of the sheet
    told = [b["sheet"] for b in both if b["sheet"]["said"] and _tells(b["sheet"]["label"])]
    notes = [t["text"] for t in talents if "name" not in t]
    record.text = "\n".join([line for part in told for line in (_heading(part["label"], name), *part["said"])] + notes)
    _check(record, rows, front, back)
    _drop(record, front, back)
    return record


def _tells(label: str) -> bool:
    return label in ("backstory", "additional notes", "conditions & injuries") or label.startswith("running ")


def _heading(label: str, name: str) -> str:
    return f"Running {name}" if label.startswith("running ") else label.capitalize()


def _number(record: Record, parts: list[dict], label: str) -> int | str:
    said = _one(parts, label)
    if re.fullmatch(r"\d+", said):
        return int(said)
    if not any(q.detail.startswith(f"{label} ") for q in record.questions):
        record.ask(Check.COMPLETE, f"{label} can't be read")
    return said


def _check(record: Record, rows: list[list], front: list[dict], back: list[dict]) -> None:
    """The sheet's own sums; what does not add up stays as it is printed."""
    attributes, defenses = record.fields["attributes"], record.fields["defenses"]
    for group, (first, second) in _PAIRS.items():
        pair = attributes[first.lower()], attributes[second.lower()], defenses[group]
        if all(isinstance(value, int) for value in pair) and 10 + pair[0] + pair[1] != pair[2]:
            record.ask(Check.STAT_BLOCK, f"{group.capitalize()} defense is {pair[2]}; 10 + {first} + {second} is "
                                         f"{10 + pair[0] + pair[1]}")
    if not rows:
        record.ask(Check.COMPLETE, "no skill was read")
    for skill, short, value, ranks in rows:
        attribute = _SHORT.get(short.casefold(), "")
        base = attributes.get(attribute.lower())
        if not isinstance(base, int):
            record.ask(Check.COMPLETE, f"the attribute of {skill.title()} can't be read")
        elif base + ranks != value:
            record.ask(Check.STAT_BLOCK, f"{skill.title()} is {value}; {attribute} + ranks is {base + ranks}")
    if not back:
        record.ask(Check.COMPLETE, "the second page of the sheet was not found")
    for block in back:
        label, said = block["sheet"]["label"], block["sheet"]["said"]
        there = _part(front, label)
        if there and said and there != said:
            record.ask(Check.STAT_BLOCK, f"{label} is not the same on both pages")


def _drop(record: Record, front: list[dict], back: list[dict]) -> None:
    """The words of the form itself, and what the second page prints again."""
    again = {b["sheet"]["label"] for b in front if b["sheet"]["said"]}
    for block in (*front, *back):
        label = block["sheet"]["label"]
        record.drop(Dropped.PRINTED_LABEL, label)
        if label == SKILLS:
            record.drop(Dropped.PRINTED_LABEL, " ".join(row[1] for row in block["sheet"]["said"]))
        elif label in (PORTRAIT, "current") or block in back and label in again:
            record.drop(Dropped.PRINTED_AGAIN, block["text"])
        elif label in (*_TALENTS, "weapons"):
            record.drop(Dropped.PRINTED_LABEL, "Activation: " * len(block["sheet"]["said"]))
