"""2024 layout of monsters (the 2025 Monster Manual stat block).

A block opens with its NAME line, then `<Size> <Type> (<Tags>), <Alignment>`, then `AC 15 Initiative +3 (13)`,
`HP 110 (13d8 + 52)`, `Speed ...`, a `MOD SAVE` table of the six abilities in two rows of three, labelled property
lines, `CR 5 (XP 1,800; PB +3)` and the section heads `Traits`, `Actions`, `Bonus Actions`, `Reactions` and
`Legendary Actions`. The 2014 helpers read every field value; this layout recognises the block, reads the ability table
and the property lines, and gathers the sections. Entries have the shape of the 2014 monsters. The Initiative and Gear
lines and the lore's Habitat/Treasure line stay in the entity text: the canonical schema has no field for them, and
2014 monsters never fill `environment` from a printed line."""
from __future__ import annotations

import dataclasses
import re


from ..builder import EntityBuilder
from ..checks import XP_BY_CR, Check, hp_con_check, hp_dice_check
from ..entity_types import EntityType
from ..layout import DIGIT_MAP, fix_digits
from ..model import Line, clean
from ..parsers import ParseContext, Parsed, monster
from ..parsers.charcommon import vertical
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
SECTION_KEYS = monster.SECTIONS_2024  # a printed section head -> its body section (shared with the world parser)
TABLE_HEADS = ("MOD", "SAVE")  # the column heads over the table
# a size-type-alignment line, coarsely (`monster.is_size_line` decides): "Medium Fiend (Devil), Lawful Evil"
SIZE_TYPE_LINE = re.compile(r"^[A-Za-z]{4,}\s.*,\s*[A-Za-z]")
AC_LINE = re.compile(r"^AC\s*(\d.*)$")  # the line that anchors a block, with or without the Initiative after it
INITIATIVE_AFTER = re.compile(r"\s*Initiative\b.*$", re.I)
HP_LINE = re.compile(r"^HP\b\s*(.*)$", re.I)
NO_CR = "None"  # a summoned creature has no challenge rating: "CR None (XP 0; PB equals your Proficiency Bonus)"
CR_LINE = re.compile(rf"^(?:CR|Challenge)\s*([0-9/lIOS]+|{NO_CR})\s*\(", re.I)  # "CR 5 (XP 1,800; PB +3)"; OCR may spell it out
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
# geometry, in line heights (the height of the size line, a body line, for the column tests; of the line itself else)
COLUMN_SPAN = 8.0  # a line this far right of the name's left edge or less is in the block's column; further, the next
OUTDENT = 2.0  # a line starting this far left of the column's edge is page furniture (a mirrored folio)
EPIGRAPH_INDENT = 1.4  # a line set in this far from the column's edge ends the box: an epigraph quote below it
HEADING_UPPER = 0.6  # a line with no full stop and this share of capitals is a lore heading or epigraph, not a box line
ENTRY_HEAD = re.compile(r"^([A-Z][^.]{0,60})\.(?:\s|$)")  # "Fire Breath (Recharge 5-6). Dexterity ...": an entry opens
ENTRY_PART = re.compile(r"^(?:(?:Failure|Success|Hit)\b|\d+:)")  # a part of a running entry: "Failure: ...", "6: Ray."
ENTRY_WORDS = 8  # an entry's name is at most this many words (a lore sentence's first clause is longer)
SENTENCE_END = (".", "!", "?")  # a line ending with one of these has finished its sentence
SENTENCE_STOP = re.compile(r"\.")  # a full stop: the line is a sentence, not a heading
BOX_GAP = 2.5  # a vertical gap this wide ends the box: it is only ever between a box and the lore beside it
ALIGN_TOL = 1.0  # the box carries on in the next column from the height of its AC line, this far above it at most
BOTTOM_REACH = 4.0  # a box carries on into the next column only when its column's text comes this near the page foot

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


def unframed(line: Line) -> Line:
    """The line without the sideways credit the reading order merged into it (its fragments set sideways are dropped;
    box and text are those of the rest)."""
    kept = [f for f in line.frags if not vertical(f.box)]
    if len(kept) == len(line.frags) or not kept:
        return line
    box = (min(f.box[0] for f in kept), min(f.box[1] for f in kept), max(f.box[2] for f in kept),
           max(f.box[3] for f in kept))
    return dataclasses.replace(line, text=clean(" ".join(f.text for f in kept)), box=box, height=box[3] - box[1],
                               frags=kept)


def _section_of(t: str) -> str | None:
    """The body section a heading line opens ("Legendary Actions", "TRAITS", ...), None for any other line."""
    return monster.section_key(t, SECTION_KEYS)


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
    L: list[Line] = block.lines  # the block's own lines: name, size line, ... (other columns' lines are not in it)
    i = NAME_LINES_ABOVE
    name = monster.title_case(L[0].text)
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
    while j < len(L):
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
    while j < len(L):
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
    fields["cr"] = "" if _no_cr(cr_raw) else fix_digits(cr_raw or "")
    fields.update(monster.body_fields(body))

    # the printed lines the block claims: its own and the page furniture (credits) among them
    p = Parsed(type=EntityType.MONSTER, name=name, fields=fields, text="\n".join(l.text for l in L),
               lines=block.meta["claim"])
    p.checks = monster_checks_2024(p, table, cr_raw)
    return EntityBuilder.of(p)


def _no_cr(cr_raw: str | None) -> bool:
    return (cr_raw or "").lower() == NO_CR.lower()


def monster_checks_2024(p: Parsed, table: list[Line], cr_raw: str | None) -> list[Check]:
    f = p.fields
    hp = f.get("hp") or {}
    cr = f.get("cr") or ""
    abilities = ability_table(table)
    no_cr = _no_cr(cr_raw)  # a summoned creature prints no challenge rating: nothing to check

    def req(name: str, ok: bool, what: str) -> Check:
        return Check(name, ok, "" if ok else f"{what} missing")

    unread = [k for k, (score, _m, _s) in abilities.items() if score is None]
    checks = [
        Check("abilities-read", not unread, "" if not unread else "unreadable ability scores: " + ", ".join(unread)),
        req("ac-present", bool(f.get("ac")), "armor class"),
        req("hp-present", "average" in hp, "hit points"),
        *([] if no_cr else [req("cr-present", bool(cr), "challenge rating")]),
        req("speed-present", bool(f.get("speed")), "speed"),
        hp_dice_check(hp.get("average"), hp.get("formula")),
        hp_con_check(hp.get("formula"), f.get("con")),
    ]
    if not no_cr:
        checks.append(Check("cr-legal", cr in XP_BY_CR, "" if cr in XP_BY_CR else f"{cr!r} is not a legal CR"))
        xp = XP_PART.search(p.text)
        exp = XP_BY_CR.get(cr)
        printed = int(xp.group(1).replace(",", "")) if xp else None
        ok = exp is not None and printed == exp
        checks.append(Check("xp-matches-cr", ok, "" if ok else f"CR {cr!r} is {exp} XP, printed {printed}"))
    checks.append(_complete_abilities(abilities))
    checks.append(_consistent_abilities(abilities, p.text))
    return checks


def _complete_abilities(abilities: Abilities) -> Check:
    """Every ability whose score was read has a readable mod and a readable save (the table prints all three). A
    number the OCR dropped or garbled is listed here; it is never guessed and never left out silently."""
    unread = [f"{key} {', '.join(what for what, v in (('mod', mod), ('save', save)) if v is None)}"
              for key, (score, mod, save) in abilities.items() if score is not None and (mod is None or save is None)]
    return Check("saves-read", not unread, "" if not unread else "unreadable mod or save: " + "; ".join(unread))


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
    COLUMN_SPAN = COLUMN_SPAN
    OUTDENT = OUTDENT
    EPIGRAPH_INDENT = EPIGRAPH_INDENT
    HEADING_UPPER = HEADING_UPPER
    ENTRY_HEAD = ENTRY_HEAD
    ENTRY_PART = ENTRY_PART
    ENTRY_WORDS = ENTRY_WORDS
    SENTENCE_END = SENTENCE_END
    SENTENCE_STOP = SENTENCE_STOP
    BOX_GAP = BOX_GAP
    ALIGN_TOL = ALIGN_TOL
    BOTTOM_REACH = BOTTOM_REACH
    CONDITIONS = CONDITIONS

    def _starts(self, L: list[Line]) -> list[int]:
        """Index of each size line whose name line is above it and whose AC and Initiative lines follow it."""
        found: list[int] = []
        for i, line in enumerate(L):
            if i < self.NAME_LINES_ABOVE or not self.SIZE_TYPE_LINE.match(line.text) \
                    or not monster.is_size_line(line.text):
                continue
            if L[i - self.NAME_LINES_ABOVE].page != line.page:
                continue  # the name is the last line of the page before: the block has no name to read
            window = [l.text for l in L[i + 1:i + 1 + self.FIND_WINDOW]]
            # a summoned creature (inside a spell) has no Initiative: its AC line is followed by the HP line
            if any(self.AC_LINE.match(t) for t in window) and any(
                    self.INITIATIVE_AFTER.search(t) or self.HP_LINE.match(t) for t in window):
                found.append(i)
        return found

    def _opens_entry(self, text: str) -> bool:
        """Whether a line opens an entry or a section: `Fire Breath (Recharge 5-6). ...` or `Actions`."""
        m = self.ENTRY_HEAD.match(text)
        return bool(m and len(m.group(1).split()) <= self.ENTRY_WORDS) or _section_of(text) is not None

    def _is_heading(self, text: str) -> bool:
        """A lore heading or epigraph line: no full stop, and mostly capitals or every word capitalised."""
        letters = [c for c in text if c.isalpha()]
        upper = sum(c.isupper() for c in letters) / len(letters) if letters else 1.0
        titled = all(w[0].isupper() or not w[0].isalpha() for w in text.split())
        return not self.SENTENCE_STOP.search(text) and (upper >= self.HEADING_UPPER or titled)

    def _carries_on(self, last: str, first: str) -> bool:
        """Whether `first`, the first line beside a box, carries on the box whose column ends with `last`: after a
        finished sentence it opens an entry or a section; in mid-sentence it is anything but a heading."""
        if last.rstrip().endswith(self.SENTENCE_END):
            return self._opens_entry(first) or bool(self.ENTRY_PART.match(first))
        return self._opens_entry(first) or not self._is_heading(first)

    def _box(self, body: list[Line], i: int, stop: int, page_foot: dict[int, float]) -> list[int]:
        """Indexes of the lines of the box whose size line is `body[i]`, in reading order: from its name line down its
        column until the gap or the epigraph that ends the box, then (when that column runs to the page foot and the
        next column carries on from the height of the AC line) the lines of the column to its right, again until the
        gap. Lore beside the box sits above that height; credits and folios are page furniture and not in it."""
        first = i - self.NAME_LINES_ABOVE
        left, page, unit = body[first].box[0], body[first].page, body[i].height
        ac = next((l for l in body[i + 1:i + 1 + self.FIND_WINDOW] if self.AC_LINE.match(l.text)), body[i])

        summon = not any(self.INITIATIVE_AFTER.search(l.text) for l in body[i + 1:i + 1 + self.FIND_WINDOW])
        seen_cr = [False]

        def run(idx: list[int], edge: float) -> list[int]:
            out: list[int] = []
            for j in idx:
                l = body[j]
                head = l.text.split()[:1]
                # a summoned creature sits inside a spell's prose: past its CR line, a line after a finished sentence
                # that opens no entry or section is the spell's own text again
                if out and summon and seen_cr[0] and body[out[-1]].text.rstrip().endswith(self.SENTENCE_END) \
                        and not (self._opens_entry(l.text) or self.ENTRY_PART.match(l.text)):
                    break
                seen_cr[0] = seen_cr[0] or bool(self.CR_LINE.match(l.text))
                if out and (l.box[1] - body[out[-1]].box[3] >= self.BOX_GAP * body[out[-1]].height
                            or (l.box[0] - edge >= self.EPIGRAPH_INDENT * unit
                                and not (head and head[0].upper() in self.TABLE_HEADS))):
                    break
                out.append(j)
            return out

        on_page = [j for j in range(first, stop) if body[j].page == page and not vertical(body[j].box)]
        own = run([j for j in on_page if -self.OUTDENT * unit <= body[j].box[0] - left <= self.COLUMN_SPAN * unit],
                  left)
        if body[own[-1]].box[3] < page_foot[page] - self.BOTTOM_REACH * body[own[-1]].height:
            return own
        beside = [j for j in on_page if body[j].box[0] - left > self.COLUMN_SPAN * unit
                  and body[j].box[1] >= ac.box[1] - self.ALIGN_TOL * ac.height]
        if not beside or not self._carries_on(body[own[-1]].text, body[beside[0]].text):
            return own
        return own + run(beside, body[beside[0]].box[0])

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        starts = self._starts(body)
        shown = [unframed(l) for l in body]  # the lines as printed, without the credits merged into them
        page_foot: dict[int, float] = {}
        for l in shown:
            if not vertical(l.box):
                page_foot[l.page] = max(page_foot.get(l.page, 0.0), l.box[3])
        blocks: list[Block] = []
        for k, i in enumerate(starts):
            stop = starts[k + 1] - self.NAME_LINES_ABOVE if k + 1 < len(starts) else len(body)
            idx = self._box(shown, i, stop, page_foot)
            # the credits among the box's lines stay claimed by it, as they were when the box was a plain span
            credits = [body[j] for j in range(idx[0], idx[-1] + 1)
                       if j not in idx and vertical(body[j].box) and body[j].page == body[i].page]
            blocks.append(Block(i, idx[-1] + 1, [shown[j] for j in idx],
                                {"claim": [body[j] for j in idx] + credits}))
        return blocks

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [read_monster_2024(block, ctx)]


register(Monster2024Layout())
