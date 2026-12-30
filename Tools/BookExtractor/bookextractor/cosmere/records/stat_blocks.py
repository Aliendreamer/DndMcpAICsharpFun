"""Stat blocks: a box of lines, with the attributes and defences in a table inside it."""
from __future__ import annotations

import re

from ..words import Vocabulary
from .book import Book
from .model import ATTRIBUTES, SYMBOL, Check, Dropped, Kind, Record, text_of, unstarred
from .sections import Section

_KIND_LINE = re.compile(r"^(?:Tier (?P<tier>\d+) (?P<role>Minion|Rival|Boss)|(?P<special>Special Companion))"
                        r" [–-] (?P<size>\w+(?: or \w+)?) (?P<type>.+)$")
_SAMPLE = "Sample Stat Block: "
_HEADER = ["str", "def", "spd", "int", "def", "wil", "awa", "def", "pre"]
_LABEL_ABOVE = "Physical Cognitive Spiritual"
# where each attribute stands in the table's row, and each defence with its two attributes
_ATTRIBUTE_AT = (0, 2, 3, 5, 6, 8)
_DEFENSES = (("Physical", 1, "Strength", "Speed"), ("Cognitive", 4, "Intellect", "Willpower"),
             ("Spiritual", 7, "Awareness", "Presence"))
_NUMBERS = re.compile(r"(?:^| )(Focus|Investiture): *(\d+)")
_WITH_NUMBERS = ("Health:", "Focus:", "Investiture:")
_LABELLED = re.compile(r"^([A-Z][a-z]+(?: [A-Za-z]+){0,2}):")
_LINE = re.compile(r"^(Health|Deflect|Movement|Senses|Languages): *(.*)$")
_SKILLS = re.compile(r"^(?:Physical|Cognitive|Spiritual) Skills: *(.*)$")
_FEATURE_HEADS = ("Features", "Traits")
_ACTION_HEAD = "Actions"
_OPPORTUNITY_HEAD = "Opportunities and Complications"
_PARTS = {head.casefold(): part for head, part in  # a heading in small capitals is read in either case
          {**dict.fromkeys(_FEATURE_HEADS, "features"), _ACTION_HEAD: "actions",
           _OPPORTUNITY_HEAD: "opportunities"}.items()}
# a feature's name may carry a count in brackets; one that ends in "!" keeps it
_FEATURE = re.compile(r"^([A-Z][\w’'-]*(?: (?:[A-Z][\w’'-]*|of|the|on|to|and|a|for)){0,5}(?: \([^()]*\))?!?)"
                      r"(?:(?<=!)|\.) +(.+)$")
_ACTION = re.compile(rf"^{SYMBOL} +(.+?)\.(?: +(.*))?$")
_OPPORTUNITY = re.compile(r"^(Opportunity|Complication)\. +(.+)$")
_ENTRY = {"features": _FEATURE, "actions": _ACTION, "opportunities": _OPPORTUNITY}
# lines that are lists, by their printed label
_LISTED = {"Immunities": "immunities", "Surge Skills": "surgeSkills", "Metallic Art Skills": "metallicArtSkills",
           "Surges": "surges"}
_GROUPS = ("physical", "cognitive", "spiritual")  # a table's head may hold the labels printed over it
_SUBHEAD = re.compile(r"^(?:[A-Z][\w’'-]* ){1,4}Actions$")  # a heading over some of a block's actions
_COMMA = re.compile(r",(?![^()]*\))")  # one inside brackets parts no list
_COST = re.compile(r"\bCosts \d")
_STAR_MEANT = "marked with an asterisk"  # the block's own words for what a starred number is


def stat_block(section: Section, book: Book) -> list[Record]:
    made = []
    for block in book.free(section.blocks):
        lines = block["text"].split("\n")
        opens = block["kind"] == "sidebar" and len(lines) > 2 and _KIND_LINE.match(lines[1])
        if opens:
            inside = [b for b in book.free(section.blocks) if _inside(b, block)]
            record = _read(block, lines, opens, inside, book.words)
            # a box's title is set in small capitals; a part's title of the same words says how it is written
            record.name = next((s.name for s in book.sections if s.path[0] == section.path[0]
                                and s.name.casefold() == record.name.casefold()
                                and sum(map(str.isupper, s.name)) > sum(map(str.isupper, record.name))), record.name)
            made.append(record)
    return made


def _inside(block: dict, box: dict) -> bool:
    if block is box or block["page"] != box["page"]:
        return False
    x0, y0, x1, y1 = box["box"]
    within = x0 - 5 <= block["box"][0] and block["box"][2] <= x1 + 5 and y0 <= block["box"][1] <= y1
    return within and ("table" in block or block["text"] == _LABEL_ABOVE)


def _read(block: dict, lines: list[str], opens: re.Match, inside: list[dict], words: Vocabulary) -> Record:
    name = lines[0].removeprefix(_SAMPLE)
    fields: dict = {"role": opens["role"] or opens["special"], "size": opens["size"], "type": opens["type"]}
    if opens["tier"]:
        fields["tier"] = int(opens["tier"])
    record = Record(Kind.STAT_BLOCK, name, [], [block, *inside], fields=fields, text=text_of([block]))
    if lines[0] != name:
        record.drop(Dropped.PRINTED_LABEL, _SAMPLE)
    _lines(record, lines[2:], block.get("leads", []), words)
    if "focus" not in fields:
        record.ask(Check.COMPLETE, "focus was not found")
    table = next((b for b in inside if "table" in b and _is_header(b["table"]["rows"][0])), None)
    for part in inside:  # the labels over the numbers, which the fields name
        label = " ".join(part["table"]["rows"][0]) if "table" in part else part["text"]
        record.drop(Dropped.TABLE_HEADER, label)
    if table and len(table["table"]["rows"]) == 2:
        _numbers(record, table["table"]["rows"][1])
    else:
        record.ask(Check.COMPLETE, "the table of attributes and defences was not found")
    return record


def _is_header(row: list[str]) -> bool:
    cells = [cell.casefold().split() for cell in row]
    return len(cells) == len(_HEADER) and all(
        words and words[-1] == head and all(w in _GROUPS for w in words[:-1]) for words, head in zip(cells, _HEADER))


def _opening(part: str, line: str, leads: list[str]) -> dict | None:
    """The entry a line opens. A feature's name is what the book sets in bold, whatever words it holds."""
    if part == "features":
        lead = next((b for b in leads if b.endswith(".") and line.startswith(f"{b} ")), None)
        if lead:
            return {"name": lead.removesuffix("."), "text": line[len(lead):].strip()}
    opens = _ENTRY[part].match(line)
    if not opens:
        return None
    if part == "actions":
        return {"activation": opens[1], "name": opens[2], "text": opens[3] or ""}
    return {"name": opens[1], "text": opens[2]}


def _unmarked_action(record: Record, line: str, leads: list[str]) -> dict | None:
    """A bold opening that names its cost is an action though no symbol is printed before it: which one is asked.
    Other bold openings are an action's own options."""
    lead = next((b for b in leads if _COST.search(b) and not b.startswith("[") and line.startswith(f"{b} ")), None)
    if not lead:
        return None
    record.ask(Check.COMPLETE, "an action is printed without its activation symbol")
    return {"name": lead.rstrip("."), "text": line[len(lead):].strip()}


def _lines(record: Record, lines: list[str], leads: list[str], words: Vocabulary) -> None:
    part, entries = "", {name: [] for name in _ENTRY}
    current, heading, said = None, "", ""
    for line in lines:
        if line.casefold() in _PARTS:
            part, current, heading, said = _PARTS[line.casefold()], None, "", ""
            continue
        if not part:
            _detail(record, line)
            continue
        if part == "actions" and _SUBHEAD.match(line):
            current, heading, said = None, line, ""
            continue
        opens = _opening(part, line, leads) or (part == "actions" and _unmarked_action(record, line, leads))
        if opens:
            current = opens
            if heading:
                current["under"] = f"{heading}: {said}" if said else heading
        elif current:
            current["text"] = words.join([current["text"], line])
            continue
        else:
            if heading:  # the heading's own sentence
                said = words.join([said, line]) if said else line
            elif part != "opportunities":  # its opening sentence is no entry and stays in the text
                record.ask(Check.COMPLETE, f"a line under {part} opens no entry")
            continue
        entries[part].append(current)
    record.fields |= {key: value for key, value in entries.items() if value}


def _listed(value: str) -> list[str]:
    return [s.strip() for s in _COMMA.split(value) if s.strip()]


def _detail(record: Record, line: str) -> None:
    skills = _SKILLS.match(line)
    if skills:
        record.fields.setdefault("skills", []).extend(_listed(skills[1]))
        return
    if line.startswith(_WITH_NUMBERS):  # focus and investiture stand on health's line or on their own
        for label, value in _NUMBERS.findall(line):
            record.fields[label.lower()] = int(value)
        line = _NUMBERS.sub("", line).strip()
    found = _LINE.match(line)
    if found:
        record.fields[found[1].lower()] = found[2]
    elif labelled := _LABELLED.match(line):
        if labelled[1] in _LISTED:
            record.fields[_LISTED[labelled[1]]] = _listed(line[labelled.end():])
        else:
            record.ask(Check.COMPLETE, f"the line {labelled[1]} is in no field")
    elif line:
        record.ask(Check.COMPLETE, "a line without a label is in no field")


def _numbers(record: Record, row: list[str]) -> None:
    def cell(at: int) -> str:
        return row[at].replace("−", "-") if at < len(row) else ""

    def read(at: int) -> int | None:
        return int(cell(at)) if re.fullmatch(r"-?\d+", cell(at)) else None

    starred = [name for name, at in zip(ATTRIBUTES, _ATTRIBUTE_AT) if cell(at).endswith("*")]
    attributes = {name: int(unstarred(cell(at))) if re.fullmatch(r"-?\d+\*?", cell(at)) else None
                  for name, at in zip(ATTRIBUTES, _ATTRIBUTE_AT)}
    record.fields["attributes"] = {name.lower(): v for name, v in attributes.items() if v is not None}
    for name, value in attributes.items():
        if value is None:
            record.ask(Check.COMPLETE, f"{name} can't be read")
    if starred and _STAR_MEANT in " ".join(record.text.split()):
        record.fields["reducedWithoutArmor"] = [name.lower() for name in starred]
    elif starred:
        record.ask(Check.COMPLETE, f"nothing says what the star on {', '.join(starred)} means")
    record.fields["defenses"] = {}
    for defense, at, first, second in _DEFENSES:
        printed = read(at)
        if printed is None:
            record.ask(Check.COMPLETE, f"{defense} defense can't be read")
            continue
        record.fields["defenses"][defense.lower()] = printed
        if attributes[first] is not None and attributes[second] is not None:
            added = 10 + attributes[first] + attributes[second]
            if added != printed:
                record.ask(Check.STAT_BLOCK,
                           f"{defense} defense is {printed}; 10 + {first} + {second} is {added}")
