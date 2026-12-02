"""2024 layout of monsters (the 2025 Monster Manual stat block).

A block opens with its NAME line, then `<Size> <Type> (<Tags>), <Alignment>`, then `AC 15 Initiative +3 (13)`,
`HP 110 (13d8 + 52)`, `Speed ...`, a `MOD SAVE` table of the six abilities in two rows of three, labelled property
lines, `CR 5 (XP 1,800; PB +3)` and the section heads `Traits`, `Actions`, `Bonus Actions`, `Reactions` and
`Legendary Actions`. The 2014 helpers read every field value; this layout recognises the block, reads the ability table
and the property lines, and gathers the sections. Entries have the shape of the 2014 monsters. The Initiative and Gear
lines and the lore's Habitat/Treasure line stay in the entity text: the canonical schema has no field for them, and
2014 monsters never fill `environment` from a printed line."""
from __future__ import annotations

import re

from rapidfuzz import fuzz, process

from ..builder import EntityBuilder
from ..checks import XP_BY_CR, Check, hp_con_check, hp_dice_check
from ..entity_types import EntityType
from ..layout import DIGIT_MAP, fix_digits
from ..model import Line
from ..parsers import ParseContext, Parsed, monster
from ..parsers.hazard_rules import CONDITIONS
from ..parsers.monster import has_label
from ..systems import GameSystem
from . import Block, register

INITIATIVE_LABEL = "Initiative"
VULNERABILITIES_LABEL = "Vulnerabilities"
RESISTANCES_LABEL = "Resistances"
IMMUNITIES_LABEL = "Immunities"
GEAR_LABEL = "Gear"
# the labelled property lines after the table, with the field each fills (Gear fills none)
PROPERTY_LABELS = ((monster.SKILLS_LABEL, "skill"), (VULNERABILITIES_LABEL, "vulnerable"),
                   (RESISTANCES_LABEL, "resist"), (IMMUNITIES_LABEL, "immune"), (GEAR_LABEL, ""),
                   (monster.SENSES_LABEL, "senses"), (monster.LANGUAGES_LABEL, "languages"))
ABILITY_NAMES = ("Str", "Dex", "Con", "Int", "Wis", "Cha")
SECTION_HEADS = ("Traits", "Actions", "Bonus Actions", "Reactions", "Legendary Actions")
SECTION_KEYS = dict(zip((h.lower() for h in SECTION_HEADS),
                        (monster.TRAIT_SECTION, "action", "bonus", "reaction", monster.LEGENDARY_SECTION)))
TABLE_HEADS = ("MOD", "SAVE")  # the column heads over the table
# a size-type-alignment line, coarsely (`monster.is_size_line` decides): "Medium Fiend (Devil), Lawful Evil"
SIZE_TYPE_LINE = re.compile(r"^[A-Za-z]{4,}\s.*,\s*[A-Za-z]")
AC_LINE = re.compile(r"^AC\s*(\d.*)$")  # the line that anchors a block, with or without the Initiative after it
INITIATIVE_AFTER = re.compile(r"\s*Initiative\b.*$", re.I)
HP_LINE = re.compile(r"^HP\b\s*(.*)$", re.I)
CR_LINE = re.compile(r"^CR\s*([0-9/lIOS]+)\s*\(", re.I)  # "CR 5 (XP 1,800; PB +3)"
XP_PART = re.compile(r"XP\s*([\d,]+)", re.I)
NUMBER = re.compile(r"^([+\-−–])?['‘’]?([0-9lIO]{1,2})$")  # a score, mod or save token
NAME_FOLD = str.maketrans({"l": "i", "1": "i", "|": "i"})  # OCR reads an I as these
NAME_CHARS = re.compile(r"^[A-Za-z1|]+$")  # the characters of a name token: no punctuation ("ft.")
NAME_MIN_MATCH = 1  # letters of a printed ability name that must be in place for a token to be that name
PB_PART = re.compile(r"PB\s*([+\-]?\d+)", re.I)  # "PB +3" on the CR line
GLUED_SIGN = re.compile(r"(?<=[0-9lIO])(?=[+\-−–])")  # "12+1" -> "12 +1"
MINUS_SIGNS = "−–"
ABILITY_GROUP = 3  # numbers after a name: score, mod, save
ROW_NUMBERS = 3  # a line with this many number tokens is a table row
NAME_LINES_ABOVE = 1  # the name is the line directly above the size line
FIND_WINDOW = 4  # the AC and Initiative lines follow the size line within this many lines
NONE_LANGUAGES = ("none", "-", "—")

Abilities = dict[str, tuple[int | None, int | None, int | None]]


def _number(tok: str, signed: bool) -> int | None:
    """The value of a score (`signed` False) or a mod/save (`signed` True), None when the token is not one."""
    m = NUMBER.match(tok)
    if not m or (m.group(1) is None) == signed:
        return None
    n = int(m.group(2).translate(DIGIT_MAP))
    return -n if m.group(1) in ("-", *MINUS_SIGNS) else n


def _is_name(tok: str, name: str) -> bool:
    """Whether the token is the printed ability name with OCR damage: the same length, at least NAME_MIN_MATCH letters
    in place (case apart, and l, 1, | read as i): "StR", "Srn" and "Cxr" are names, "Climb" and "Fly" are not."""
    if len(tok) != len(name) or NUMBER.match(tok) or not NAME_CHARS.match(tok):
        return False
    a, b = tok.lower().translate(NAME_FOLD), name.lower().translate(NAME_FOLD)
    return sum(x == y for x, y in zip(a, b)) >= NAME_MIN_MATCH


def ability_table(lines: list[Line | str]) -> Abilities:
    """Each ability -> (score, mod, save) from the table rows, read by the fixed order of ABILITY_NAMES: a name token,
    then the score, the mod and the save. A number the OCR garbled beyond the l/I/O digits and a stray leading
    apostrophe is None; nothing is guessed."""
    tokens: list[str] = []
    for line in lines:
        tokens += GLUED_SIGN.sub(" ", getattr(line, "text", line)).split()
    groups: list[list[str]] = []
    for tok in tokens:
        if tok.upper() in TABLE_HEADS:
            continue
        if len(groups) < len(ABILITY_NAMES) and _is_name(tok, ABILITY_NAMES[len(groups)]):
            groups.append([])  # a group starts only at the next expected ability name
        elif groups:
            groups[-1].append(tok)
    out: Abilities = {}
    for k, name in enumerate(ABILITY_NAMES):
        nums = (groups[k] if k < len(groups) else [])[:ABILITY_GROUP]
        nums += [""] * (ABILITY_GROUP - len(nums))
        out[name.lower()] = (_number(nums[0], False), _number(nums[1], True), _number(nums[2], True))
    return out


def _is_row(t: str) -> bool:
    """A table row opens with an ability name and holds at least ROW_NUMBERS numbers."""
    toks = GLUED_SIGN.sub(" ", t).split()
    return bool(toks) and any(_is_name(toks[0], n) for n in ABILITY_NAMES) \
        and sum(1 for tok in toks if NUMBER.match(tok)) >= ROW_NUMBERS


def _section_of(t: str) -> str | None:
    """The body section a heading line opens ("Legendary Actions", "TRAITS", ...), None for any other line."""
    t = monster.SECTION_PAREN.sub("", t)
    if len(t.split()) > monster.SECTION_MAX_WORDS or t.endswith("."):
        return None
    hit = process.extractOne(t.lower(), list(SECTION_KEYS), scorer=fuzz.ratio, score_cutoff=monster.SECTION_MATCH)
    return SECTION_KEYS[hit[0]] if hit else None


def _is_condition_group(group: str) -> bool:
    words = [w.strip().lower() for w in group.split(",") if w.strip()]
    return bool(words) and all(w in CONDITIONS for w in words)


def _immunities(raw: str) -> tuple[list, list[str]]:
    """(damage immunities, condition immunities) of one Immunities line: `Fire, Poison; Poisoned`."""
    damage: list[str] = []
    conditions: list[str] = []
    for group in (g.strip() for g in raw.split(";") if g.strip()):
        if _is_condition_group(group):
            conditions += monster.simple_list(group)
        else:
            damage.append(group)
    return monster.damage_list("; ".join(damage)), conditions


def read_monster_2024(block: Block, ctx: ParseContext) -> EntityBuilder:
    L: list[Line] = block.meta["L"]
    i = block.start
    name = monster.title_case(L[i - NAME_LINES_ABOVE].text)
    st_line = monster.norm_size_line(L[i].text)
    parts = monster.split_top(st_line)
    head = parts[0] if parts else st_line
    align = ", ".join(parts[1:])
    size = monster.size_of(st_line)

    vals: dict[str, str] = {}
    table: list[Line] = []
    cur: str | None = None
    j = i + 1
    cr_raw: str | None = None
    while j < block.end:
        t = L[j].text
        ac = AC_LINE.match(t)
        cm = CR_LINE.match(t)
        if cm:
            cr_raw = cm.group(1)
            j += 1
            break
        if ac and "ac" not in vals:
            cur = "ac"
            vals[cur] = INITIATIVE_AFTER.sub("", ac.group(1))
        elif HP_LINE.match(t) and "hp" not in vals:
            cur = "hp"
            vals[cur] = HP_LINE.match(t).group(1)
        elif has_label(t, monster.SPEED_LABEL) and "speed" not in vals:
            cur = "speed"
            vals[cur] = monster.after_label(t, monster.SPEED_LABEL)
        elif has_label(t, INITIATIVE_LABEL):
            cur = None
        elif any(has_label(t, lab) for lab, _ in PROPERTY_LABELS):
            lab, key = next((lab, key) for lab, key in PROPERTY_LABELS if has_label(t, lab))
            cur = key or lab
            vals[cur] = monster.after_label(t, lab)
        elif _is_row(t):
            cur = None
            table.append(L[j])
        elif t.split()[:1] and t.split()[0].upper() in TABLE_HEADS:
            cur = None
        elif cur:
            vals[cur] += " " + t
        j += 1

    body: dict[str, list[str]] = {key: [] for key in monster.BODY_SECTIONS}
    sec = monster.TRAIT_SECTION
    while j < block.end:
        t = L[j].text
        head_sec = _section_of(t)
        if head_sec:
            sec = head_sec
        else:
            body[sec].append(t)
        j += 1

    fields: dict = {"size": [monster.SIZE_CODE[size]] if size else [], "type": monster.type_field(head)}
    if align:
        fields["alignment"] = monster.alignment_field(align)
    ac_value = monster.ac_field(vals.get("ac", ""))
    if ac_value:
        fields["ac"] = ac_value
    hp = monster.hp_field(vals.get("hp", ""))
    if hp:
        fields["hp"] = hp
    speed = monster.speed_field(vals.get("speed", ""))
    if speed:
        fields["speed"] = speed
    saves: dict[str, str] = {}
    for key, (score, mod, save) in ability_table(table).items():
        if score is not None:
            fields[key] = score
        base = mod if mod is not None else (score - 10) // 2 if score is not None else None
        if save is not None and base is not None and save != base:
            saves[key] = f"{save:+d}"
    if saves:
        fields["save"] = saves
    if "skill" in vals:
        fields["skill"] = monster.bonus_map(vals["skill"], False)
    if "vulnerable" in vals:
        fields["vulnerable"] = monster.damage_list(vals["vulnerable"])
    if "resist" in vals:
        fields["resist"] = monster.damage_list(vals["resist"])
    if "immune" in vals:
        damage, conditions = _immunities(vals["immune"])
        if damage:
            fields["immune"] = damage
        if conditions:
            fields["conditionImmune"] = conditions
    if "senses" in vals:
        senses, passive = monster.senses_field(vals["senses"])
        if senses:
            fields["senses"] = senses
        if passive is not None:
            fields["passive"] = passive
    if "languages" in vals:
        langs = monster.simple_list(vals["languages"])
        if langs and langs[0].lower() not in NONE_LANGUAGES:
            fields["languages"] = langs
    fields["cr"] = fix_digits(cr_raw or "")
    fields.update(monster.body_fields(body))

    lines = L[i - NAME_LINES_ABOVE:block.end]
    p = Parsed(type=EntityType.MONSTER, name=name, fields=fields, text="\n".join(l.text for l in lines), lines=lines)
    p.checks = monster_checks_2024(p, table, cr_raw)
    return EntityBuilder.of(p)


def monster_checks_2024(p: Parsed, table: list[Line], cr_raw: str | None) -> list[Check]:
    f = p.fields
    hp = f.get("hp") or {}
    cr = f.get("cr") or ""
    abilities = ability_table(table)

    def req(name: str, ok: bool, what: str) -> Check:
        return Check(name, ok, "" if ok else f"{what} missing")

    unread = [k for k, (score, _m, _s) in abilities.items() if score is None]
    checks = [
        Check("abilities-read", not unread, "" if not unread else "unreadable ability scores: " + ", ".join(unread)),
        req("ac-present", bool(f.get("ac")), "armor class"),
        req("hp-present", "average" in hp, "hit points"),
        req("cr-present", bool(cr), "challenge rating"),
        req("speed-present", bool(f.get("speed")), "speed"),
        hp_dice_check(hp.get("average"), hp.get("formula")),
        hp_con_check(hp.get("formula"), f.get("con")),
        Check("cr-legal", cr in XP_BY_CR, "" if cr in XP_BY_CR else f"{cr!r} is not a legal CR"),
    ]
    xp = XP_PART.search(p.text)
    exp = XP_BY_CR.get(cr)
    printed = int(xp.group(1).replace(",", "")) if xp else None
    ok = exp is not None and printed == exp
    checks.append(Check("xp-matches-cr", ok, "" if ok else f"CR {cr!r} is {exp} XP, printed {printed}"))
    checks.append(_consistent_abilities(abilities, p.text))
    return checks


def _consistent_abilities(abilities: Abilities, text: str) -> Check:
    """Every read mod is (score - 10) // 2 and every read save is the mod or the mod plus the proficiency bonus of the
    CR line. A misread number is flagged here, never repaired."""
    pb_m = PB_PART.search(text)
    pb = int(pb_m.group(1)) if pb_m else None
    bad: list[str] = []
    for key, (score, mod, save) in abilities.items():
        if score is None:
            continue
        expected = (score - 10) // 2
        if mod is not None and mod != expected:
            bad.append(f"{key} mod {mod:+d} for score {score}")
        base = mod if mod is not None else expected
        if save is not None and pb is not None and save not in (base, base + pb):
            bad.append(f"{key} save {save:+d} is neither {base:+d} nor {base + pb:+d}")
    return Check("abilities-consistent", not bad, "" if not bad else "; ".join(bad))


class Monster2024Layout:
    entity_type = EntityType.MONSTER
    system = GameSystem.DND5E_2024
    INITIATIVE_LABEL = INITIATIVE_LABEL
    VULNERABILITIES_LABEL = VULNERABILITIES_LABEL
    RESISTANCES_LABEL = RESISTANCES_LABEL
    IMMUNITIES_LABEL = IMMUNITIES_LABEL
    GEAR_LABEL = GEAR_LABEL
    PROPERTY_LABELS = PROPERTY_LABELS
    ABILITY_NAMES = ABILITY_NAMES
    SECTION_HEADS = SECTION_HEADS
    SECTION_KEYS = SECTION_KEYS
    TABLE_HEADS = TABLE_HEADS
    SIZE_TYPE_LINE = SIZE_TYPE_LINE
    AC_LINE = AC_LINE
    INITIATIVE_AFTER = INITIATIVE_AFTER
    HP_LINE = HP_LINE
    CR_LINE = CR_LINE
    XP_PART = XP_PART
    NUMBER = NUMBER
    NAME_FOLD = NAME_FOLD
    NAME_MIN_MATCH = NAME_MIN_MATCH
    NAME_CHARS = NAME_CHARS
    PB_PART = PB_PART
    GLUED_SIGN = GLUED_SIGN
    ABILITY_GROUP = ABILITY_GROUP
    ROW_NUMBERS = ROW_NUMBERS
    NAME_LINES_ABOVE = NAME_LINES_ABOVE
    FIND_WINDOW = FIND_WINDOW
    NONE_LANGUAGES = NONE_LANGUAGES
    CONDITIONS = CONDITIONS

    def _starts(self, L: list[Line]) -> list[int]:
        """Index of each size line whose name line is above it and whose AC and Initiative lines follow it."""
        found: list[int] = []
        for i, line in enumerate(L):
            if i < self.NAME_LINES_ABOVE or not self.SIZE_TYPE_LINE.match(line.text) \
                    or not monster.is_size_line(line.text):
                continue
            window = [l.text for l in L[i + 1:i + 1 + self.FIND_WINDOW]]
            if any(self.AC_LINE.match(t) for t in window) and any(self.INITIATIVE_AFTER.search(t) for t in window):
                found.append(i)
        return found

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        starts = self._starts(body)
        blocks: list[Block] = []
        for k, i in enumerate(starts):
            end = starts[k + 1] - self.NAME_LINES_ABOVE if k + 1 < len(starts) else len(body)
            # a block ends with its page: a continuation on the next page is read by a later step
            end = next((e for e in range(i, end) if body[e].page != body[i].page), end)
            blocks.append(Block(i, end, body[i:end], {"L": body}))
        return blocks

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [read_monster_2024(block, ctx)]


register(Monster2024Layout())
