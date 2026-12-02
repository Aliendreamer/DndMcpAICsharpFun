"""Class parser (PHB / TCE class chapters) and its verification checks.

A class is anchored on its "Hit Dice:" line (next to a "Class Features" heading), named only from the chapter
heading above it, and runs to its subclass-group heading ("Primal Paths"). Feature refs come from the level
table's Features column; each row's level is its row index (the ordinal cell may be OCR-garbled).
"""
from __future__ import annotations

import re
import statistics
from dataclasses import dataclass

from rapidfuzz import fuzz

from ..entity_types import EntityType
from ..checks import Check
from ..layout import fix_digits
from ..model import Line, Page
from ..tables import Table, read_table
from . import ParseContext, Parsed
from .charcommon import ABILITIES, SKILLS, SUBCLASS_GROUPS, SUBCLASS_LEVELS, character_body, class_source, ordinal, with_sidebars
from .charcommon import HAS_DIGIT as _HAS_DIGIT
from .charcommon import HEADING_MAX_WORDS
from .charcommon import like as _like
from .charcommon import squash as _squash
from .text import join_text
from .spell import paragraphs

_MAX_SECTION = 1500  # lines a class section may span before the subclass-group heading
_SECTION_HEADS = ("Hit Points", "Proficiencies", "Equipment", "Starting Equipment", "Quick Build",
                  "Class Features")
NUMBER_WORDS = {"one": 1, "two": 2, "three": 3, "four": 4, "five": 5, "six": 6}
# a uses marker, not part of the feature's name: "Action Surge (one use)", "Channel Divinity (2/rest)"
FIRST_GRANT = re.compile(r"\s*\((?:one use|1 use|1 extra|\d/rest)\)\s*$", re.I)
_SIDEKICK = re.compile(r"sidekick gains ?the following class features\b.{0,80}?summarized on the (\w+) table", re.I)
_PAREN = re.compile(r"\s*\([^)]*\)\s*$")
_HEADING_MATCH = 85  # fuzz ratio of a heading to the printed one
_CLASS_FEATURES = "Class Features"  # the heading over a class's features
_LABEL_LINE = re.compile(r"^\s*([A-Za-z ]{3,20}?)\s*[:;]\s*(.*)$")  # "Armor: Light armor"
_LABEL_MATCH = 85  # fuzz ratio of a label to the printed one
_NEXT_LABEL = re.compile(r"^[A-Za-z ]{3,24}[:;]")  # the next label ends a wrapped value
_LABEL_WRAP = 4  # a value's wrapped lines end before this many lines past its label
_SAME_COLUMN = 4  # a line this close (in line heights) to the label's left edge is in its column
_LABEL_FLUSH = 0.4  # a same-column line this little indented from the label is not its wrapped value
_CONTINUES = re.compile(r"\b(?:and|or|of|from)$")  # a value that visibly continues across a column break
_CONTINUED_ENDS = (",", "-")
_HIT_DICE = "Hit Dice"
_HIT_DICE_LINE = re.compile(r"^\s*([A-Za-z ]{6,12})\s*[:;]")  # "Hit Dice: 1d12"
_HIT_DICE_MATCH = 85
_HIT_DICE_VALUE = re.compile(r"Hit Dice\s*[:;]?\s*(\S+)", re.I)
_DICE = re.compile(r"(\d+)d(\d+)")
_HIT_POINTS = "Hit Points at 1st Level"  # printed under the Hit Dice line
_HIT_POINTS_PREFIX = 22  # characters of the line compared with it
_HIT_POINTS_MATCH = 80
_HIT_POINTS_BEFORE = 3  # the Hit Points line is within the two lines after Hit Dice
_PAGE_REACH = 1  # a Class Features heading sits on the anchor's page or this many pages either side
_HEADING_PAGES = 2  # the chapter heading sits on the anchor's page or this many pages before
_CLASS_NAME_MAX_WORDS = 3
_MIN_LETTERS = 3  # letters a chapter heading has at least
_HEADING_HEIGHT = 1.35  # a chapter heading is this much taller than the book's median line
_GROUP_MAX_WORDS = 4
_GROUP_MATCH = 88  # fuzz ratio of a subclass-group heading to its printed plural
_PLURAL_END = "s"
_LIST_SPLIT = re.compile(r",|\band\b|&")  # "Strength, Constitution"
NAME_MATCH = 85  # fuzz ratio of an ability or skill name to the printed one
NONE = "none"  # a proficiency list that opens with this is empty
ITEM_SPLIT = re.compile(r",\s*(?![^()]*\))")  # a comma outside parentheses
_CHOOSE_FROM = re.compile(r"^choose (\w+)(?: skills?)? from (.*)$", re.I)  # "Choose two from Arcana, History"
_CHOOSE_ANY = re.compile(r"^choose any (\w+)", re.I)  # "Choose any three"
_ARMOR_LABEL = "Armor"
_WEAPONS_LABEL = "Weapons"
_TOOLS_LABEL = "Tools"
_SAVES_LABEL = "Saving Throws"
_SKILLS_LABEL = "Skills"
_PROFICIENCY_LABELS = (_ARMOR_LABEL, _WEAPONS_LABEL, _TOOLS_LABEL, _SAVES_LABEL, _SKILLS_LABEL)
_PROFICIENCY_REACH = 40  # lines after the anchor searched for the proficiency labels
_MULTI_MINIMUM = re.compile(r"Ability Score Minimum", re.I)
_MULTI_REQUIREMENT = re.compile(r"\b(?:an?|and)\s+([A-Z][a-z]+)\s+score of (\d+)")  # "a Strength score of 13"
_MULTI_GAINED = re.compile(r"Proficiencies Gained\..*?:\s*(.*?)\.(?:\s|$)")
_TOOL_WORDS = ("tools", "kit")  # a gained proficiency naming one of these is a tool
_FEATURES_HEADER = "features"  # the level table's Features column ends with this
EMPTY_CELLS = ("", "-", "—")  # a Features cell with no feature
_GAIN_SUFFIXES = ("feature", "features")  # "Path feature": a later subclass gain
_REPEATED = 2  # a name printed this often is the majority spelling
_MISREAD_MATCH = 92  # fuzz ratio of a once-printed name to the majority spelling it misreads
_IMPROVEMENT = re.compile(r"improvements?$")  # "Wild Shape improvement": no heading of its own
_ASI_NAME = "abilityscoreimprovement"  # ... except this one
SECTION_MATCH = 85  # fuzz ratio of a heading to a table feature name
_SECTION_HEAD_MATCH = 90  # fuzz ratio of a heading to one of _SECTION_HEADS
_KICK_MAX_WORDS = 2  # a sidekick class heading
_KICK_HEIGHT = 1.1  # ... set this much above the median line
_KICK_WINDOW = 16  # lines after it searched for the "summarized on the <Name> table" sentence
_KICK_END_MIN = 1.4  # a heading this tall (in median lines) ends a sidekick class ...
_KICK_END_MAX = 2.2  # ... a taller one is an art credit
_CUE_HEADING_LINES = 2  # a feature heading spans at most this many lines
_CUE_TEXT_LINES = 2  # the level cue sits in this many lines after the heading
_SPELL_FEATURE_MATCH = 85  # fuzz ratio of an owner feature to Spellcasting / Pact Magic
_SPELL_CUE_LEVEL = 1  # a cue at this level under a spell feature is its own sub-heading
_LEVEL_HEADER = "Level"  # the first header of the level table


def _heading_like(t: str) -> bool:
    t = t.strip()
    return 0 < len(t.split()) <= HEADING_MAX_WORDS and t[:1].isalpha() and not t.endswith((".", ",", ";", ":"))


def _label(lines: list[Line], i: int, label: str) -> str | None:
    """Value of a 'Label: value' line at i, with its wrapped continuation lines joined. The book indents a
    wrapped value under its label; across a column break, the value must visibly continue (a trailing comma,
    hyphen or joining word, or a lowercase start)."""
    head = lines[i]
    m = _LABEL_LINE.match(head.text)
    if not m or not _like(m.group(1), label, _LABEL_MATCH):
        return None
    parts = [m.group(2)]
    for j in range(i + 1, min(i + _LABEL_WRAP, len(lines))):
        nl, nt = lines[j], lines[j].text.strip()
        if _NEXT_LABEL.match(nt):
            break
        same_col = nl.page == head.page and abs(nl.box[0] - head.box[0]) < _SAME_COLUMN * head.height
        if same_col:
            if nl.box[0] - head.box[0] < _LABEL_FLUSH * head.height:
                break
        elif not (parts[-1].rstrip().endswith(_CONTINUED_ENDS) or _CONTINUES.search(parts[-1])
                  or nt[:1].islower()):
            break
        parts.append(nt)
    return join_text([p for p in parts if p]).strip()


# ---------- anchors and section bounds ----------
def _is_class_features(t: str) -> bool:
    return _heading_like(t) and _like(t, _CLASS_FEATURES, _HEADING_MATCH)


def _anchors(L: list[Line]) -> list[int]:
    """Indices of 'Hit Dice:' lines followed by 'Hit Points at 1st Level' with a Class Features heading on
    the same, previous or next page (TCE prints the heading after the Hit Points block)."""
    cf_pages = {l.page for l in L if _is_class_features(l.text)}
    out = []
    for i, l in enumerate(L):
        m = _HIT_DICE_LINE.match(l.text)
        if not m or not _like(m.group(1), _HIT_DICE, _HIT_DICE_MATCH):
            continue
        if not any(_like(L[j].text[:_HIT_POINTS_PREFIX], _HIT_POINTS, _HIT_POINTS_MATCH)
                   for j in range(i + 1, min(i + _HIT_POINTS_BEFORE, len(L)))):
            continue
        if cf_pages & set(range(l.page - _PAGE_REACH, l.page + _PAGE_REACH + 1)):
            out.append(i)
    return out


def _class_heading(L: list[Line], a: int, lo: int, med: float) -> tuple[int | None, str]:
    """(index, name) of the chapter heading: the tallest heading line before the anchor on the anchor page or
    the two pages before it. The name is "" unless that heading is a known class."""
    page = L[a].page
    cands = [i for i in range(lo, a) if L[i].page >= page - _HEADING_PAGES and _heading_like(L[i].text)
             and len(L[i].text.split()) <= _CLASS_NAME_MAX_WORDS and not _HAS_DIGIT.search(L[i].text)
             and sum(c.isalpha() for c in L[i].text) >= _MIN_LETTERS and L[i].height >= _HEADING_HEIGHT * med
             and not _is_class_features(L[i].text)]
    if not cands:
        return None, ""

    def key(i: int) -> str | None:
        return next((c for c in SUBCLASS_GROUPS if _squash(c) == _squash(L[i].text)), None)

    # a decorative art word ('VERSE') can be taller than the chapter heading; a printed class name wins
    named = [i for i in cands if key(i)]
    best = max(named or cands, key=lambda i: L[i].height)
    return best, key(best) or ""


def _group_end(L: list[Line], a: int, stop: int, cls: str) -> int | None:
    """Index of the subclass-group heading ('Primal Paths') after the anchor, or None."""
    if not cls:
        return None
    plural = SUBCLASS_GROUPS[cls][1]
    for i in range(a + 1, stop):
        t = L[i].text.strip()
        if _heading_like(t) and len(t.split()) <= _GROUP_MAX_WORDS and _squash(t).endswith(_PLURAL_END) \
                and _like(t, plural, _GROUP_MATCH):
            return i
    return None


# ---------- fields ----------
def _hd(text: str) -> dict | None:
    m = _HIT_DICE_VALUE.search(text)
    d = _DICE.fullmatch(fix_digits(m.group(1))) if m else None
    return {"number": int(d.group(1)), "faces": int(d.group(2))} if d else None


def abilities(value: str) -> list[str] | None:
    out = []
    for tok in _LIST_SPLIT.split(value):
        tok = tok.strip(" .")
        if not tok:
            continue
        hit = next((v for k, v in ABILITIES.items() if _like(tok, k, NAME_MATCH)), None)
        if hit is None:
            return None
        out.append(hit)
    return out or None


_ARMOR = {"light armor": ["light"], "medium armor": ["medium"], "heavy armor": ["heavy"], "shields": ["shield"],
          "shield": ["shield"], "all armor": ["light", "medium", "heavy"]}
_WEAPONS = {"simple weapons": "simple", "martial weapons": "martial", "all simple weapons": "simple",
            "all martial weapons": "martial"}


def items(value: str) -> list[str]:
    value = re.sub(r"\s+", " ", value).strip(" .")
    if not value or value.lower().startswith(NONE):
        return []
    return [t.strip() for t in ITEM_SPLIT.split(value) if t.strip()]


def _armor(value: str) -> list | None:
    out: list = []
    for t in items(value):
        key = t.lower()
        bare = _PAREN.sub("", key).strip()
        if key in _ARMOR:
            out += [x for x in _ARMOR[key] if x not in out]
        elif bare in _ARMOR and len(_ARMOR[bare]) == 1:  # "shields (druids will not ... made of metal)"
            out.append({"proficiency": _ARMOR[bare][0], "full": key})
        else:
            out.append(key)
    return out or None


def _weapons(value: str) -> list | None:
    out = [_WEAPONS.get(t.lower(), t.lower()) for t in items(value)]
    return out or None


def _skills(value: str) -> list | None:
    v = re.sub(r"\s+", " ", value)
    m = _CHOOSE_FROM.match(v.strip(" ."))
    if m:
        count = NUMBER_WORDS.get(m.group(1).lower())
        names = []
        for tok in _LIST_SPLIT.split(m.group(2)):
            tok = tok.strip(" .")
            if not tok:
                continue
            hit = next((s for s in SKILLS if _like(tok, s, NAME_MATCH)), None)
            if hit is None:
                return None
            names.append(hit.lower())
        return [{"choose": {"from": names, "count": count}}] if count and names else None
    m = _CHOOSE_ANY.match(v.strip())
    if m and NUMBER_WORDS.get(m.group(1).lower()):
        return [{"any": NUMBER_WORDS[m.group(1).lower()]}]
    return None


def _proficiencies(L: list[Line], a: int, end: int) -> tuple[list[str] | None, dict | None]:
    vals: dict[str, str] = {}
    for i in range(a, min(end, a + _PROFICIENCY_REACH)):
        for label in _PROFICIENCY_LABELS:
            if label not in vals:
                v = _label(L, i, label)
                if v is not None:
                    vals[label] = v
    saves = abilities(vals[_SAVES_LABEL]) if _SAVES_LABEL in vals else None
    sp: dict = {}
    if _ARMOR_LABEL in vals and (arm := _armor(vals[_ARMOR_LABEL])):
        sp["armor"] = arm
    if _WEAPONS_LABEL in vals and (wpn := _weapons(vals[_WEAPONS_LABEL])):
        sp["weapons"] = wpn
    if _TOOLS_LABEL in vals and (tools := items(vals[_TOOLS_LABEL])):
        sp["tools"] = [t.lower() for t in tools]
    if _SKILLS_LABEL in vals and (sk := _skills(vals[_SKILLS_LABEL])):
        sp["skills"] = sk
    return saves, sp or None


def _multiclassing(text: str) -> dict | None:
    """Only when the class pages print it (TCE does; the PHB prints multiclassing in chapter 6)."""
    flat = re.sub(r"\s+", " ", text)
    if not _MULTI_MINIMUM.search(flat):
        return None
    req: dict = {}
    for word, score in _MULTI_REQUIREMENT.findall(flat):
        ab = ABILITIES.get(word)
        if ab:
            req[ab] = int(score)
    if not req:
        return None
    out: dict = {"requirements": req}
    m = _MULTI_GAINED.search(flat)
    if m:
        gained: dict = {}
        for t in items(m.group(1)):
            key = t.lower()
            if key in _ARMOR:
                gained.setdefault("armor", []).extend(x for x in _ARMOR[key] if x not in gained.get("armor", []))
            elif key in _WEAPONS:
                gained.setdefault("weapons", []).append(_WEAPONS[key])
            elif any(w in key for w in _TOOL_WORDS):
                gained.setdefault("tools", []).append(key)
            else:
                gained = {}
                break
        if gained:
            out["proficienciesGained"] = gained
    return out


def _features_col(t: Table) -> int | None:
    return next((i for i, h in enumerate(t.headers) if _squash(h).endswith(_FEATURES_HEADER)), None)


def _cell_features(cell: str) -> list[str]:
    cell = re.sub(r"\s+", " ", cell).strip()
    if cell in EMPTY_CELLS:
        return []
    return [x.strip() for x in ITEM_SPLIT.split(cell) if x.strip() and x.strip() not in EMPTY_CELLS]


def _is_gain(name: str, cls: str, level: int) -> bool:
    if level not in SUBCLASS_LEVELS.get(cls, []):
        return False
    s = _squash(name)
    return s == _squash(SUBCLASS_GROUPS[cls][0]) or s.endswith(_GAIN_SUFFIXES)


def majority_spelling(names: list[str]) -> dict[str, str]:
    """A name printed once that is a near-copy of a name printed several times ('Ability Score Improvernent'
    among fifteen 'Ability Score Improvement') is the OCR misreading it: map it to the majority spelling."""
    counts: dict[str, int] = {}
    for n in names:
        counts[n] = counts.get(n, 0) + 1
    out = {}
    for n, c in counts.items():
        if c == 1:
            best = max((m for m in counts if m != n and counts[m] >= _REPEATED and _like(n, m, _MISREAD_MATCH)),
                       key=lambda m: counts[m], default=None)
            if best:
                out[n] = best
    return out


def _class_features(t: Table, cls: str, src: str) -> list | None:
    col = _features_col(t)
    if col is None:
        return None
    cells = [_cell_features(row[col] if col < len(row) else "") for row in t.rows]
    fix = majority_spelling([n for c in cells for n in c])
    out: list = []
    for idx, names in enumerate(cells):
        level = idx + 1  # R3: the row index, never the (possibly garbled) ordinal cell
        for name in (fix.get(n, n) for n in names):
            ref = f"{FIRST_GRANT.sub('', name)}|{cls}|{src}|{level}"
            out.append({"classFeature": ref, "gainSubclassFeature": True} if _is_gain(name, cls, level) else ref)
    return out



def ref_string(r) -> str:
    return r["classFeature"] if isinstance(r, dict) else r


def ref_name(r) -> str:
    return ref_string(r).split("|")[0]


def base_name(name: str) -> str:
    return _PAREN.sub("", name).strip()


def _feature_names(refs: list | None) -> list[str]:
    """Distinct base feature names a heading is expected for. Later subclass gains ('Path feature') and
    improvements to an earlier feature ('Wild Shape improvement') have no heading of their own."""
    out: list[str] = []
    for r in refs or []:
        n = base_name(ref_name(r))
        sq = _squash(n)
        if isinstance(r, dict) and sq.endswith(_GAIN_SUFFIXES):
            continue
        if _IMPROVEMENT.search(sq) and sq != _ASI_NAME:
            continue
        if not any(_squash(n) == _squash(o) for o in out):
            out.append(n)
    return out


def _feature_sections(L: list[Line], a: int, end: int, names: list[str], skip: set[int]) \
        -> list[tuple[str, int]]:
    """(feature name, heading index) for each expected feature, in text order. Each name takes its
    best-matching heading line (earliest on a tie), so 'Artificer Spell List' cannot claim 'Artificer
    Specialist' when the real heading is printed later; a line serves one name only."""
    scored = []
    for i in range(a + 1, end):
        if i in skip or not _heading_like(L[i].text):
            continue
        for n in names:
            r = fuzz.ratio(_squash(L[i].text), _squash(n))
            if r >= SECTION_MATCH:
                scored.append((-r, i, n))
    found: dict[str, int] = {}
    taken: set[int] = set()
    for _, i, n in sorted(scored):
        if n not in found and i not in taken:
            found[n] = i
            taken.add(i)
    return sorted(found.items(), key=lambda kv: kv[1])


_MINOR = {"a", "an", "and", "as", "at", "by", "for", "from", "in", "of", "on", "or", "the", "to", "with"}


def _printed_spelling(table_name: str, heading: str) -> str:
    """The feature name as its heading prints it (headings are set larger and read more reliably than table
    cells). A heading that differs only in case keeps the table's casing; otherwise the heading's words are
    used, cased from the table word where they share letters (the OCR mixes cases in small-caps headings)."""
    heading = re.sub(r"\s+", " ", heading).strip()
    if _squash(heading) == _squash(table_name):
        return table_name
    tw = table_name.split()
    out = []
    for i, hw in enumerate(heading.split()):
        t = tw[i] if i < len(tw) else ""
        if t and hw.lower() == t.lower():
            out.append(t)
        elif t and hw.lower().startswith(t.lower()):
            out.append(t + hw[len(t):].lower())
        elif i and hw.lower() in _MINOR:
            out.append(hw.lower())
        else:
            out.append(hw[:1].upper() + hw[1:].lower())
    return " ".join(out)


def _respell(refs: list | None, spelling: dict[str, str]) -> list | None:
    """Refs renamed to the heading spelling of their base name ('Signature Spell' -> 'Signature Spells');
    a trailing note ('Brutal Critical (1 die)') is kept."""
    if not refs:
        return refs
    by_sq = {_squash(k): v for k, v in spelling.items()}
    out: list = []
    for r in refs:
        ref = ref_string(r)
        name, rest = ref.split("|", 1)
        base = base_name(name)
        new = by_sq.get(_squash(base))
        if new and new != base:
            ref = f"{new}{name[len(base):]}|{rest}"
        out.append({**r, "classFeature": ref} if isinstance(r, dict) else ref)
    return out


def _entries(L: list[Line], sections: list[tuple[str, int]], end: int, skip: set[int] = frozenset()) \
        -> list[dict]:
    heads = {i for _, i in sections}
    out = []
    for name, i in sections:
        body: list[Line] = []
        for j in range(i + 1, end):
            t = L[j].text.strip()
            if j in skip:  # the level table, printed in the column after a feature
                continue
            if j in heads or (_heading_like(t) and any(_like(t, h, _SECTION_HEAD_MATCH) for h in _SECTION_HEADS)):
                break
            body.append(L[j])
        out.append({"type": "entries", "name": name, "entries": paragraphs(body) if body else []})
    return out


def _in_table(l: Line, t: Table | None) -> bool:
    """A body line printed inside the level table (by position: reading order rebuilds Line objects)."""
    if t is None or t.box is None or l.page != t.page:
        return False
    x, y = (l.box[0] + l.box[2]) / 2, (l.box[1] + l.box[3]) / 2
    return t.box[0] <= x <= t.box[2] and t.box[1] <= y <= t.box[3]


def _find_table(ctx: ParseContext, first: int, last: int) -> Table | None:
    for n in range(first, last + 1):
        pg: Page | None = ctx.pages.get(n)
        if pg is None:
            continue
        t = read_table(pg, _LEVEL_HEADER)
        if t is not None and _features_col(t) is not None:
            return t
    return None


def _sidekick_anchors(L: list[Line], med: float) -> list[tuple[int, str]]:
    """(heading index, name) of each TCE sidekick class: a heading followed by "A sidekick gains the following
    class features ... as summarized on the <Name> table", where <Name> spells the heading. The name is
    the prose spelling (the small-caps heading OCR mixes cases)."""
    out = []
    for i, l in enumerate(L):
        t = l.text.strip()
        if not (_heading_like(t) and len(t.split()) <= _KICK_MAX_WORDS and l.height >= _KICK_HEIGHT * med):
            continue
        window = join_text([x.text.strip() for x in L[i + 1:i + _KICK_WINDOW]])
        m = _SIDEKICK.search(re.sub(r"\s+", " ", window))
        if m and _squash(m.group(1)) == _squash(t):
            out.append((i, m.group(1)))
    return out


def _sidekick_end(L: list[Line], i: int, stop: int, med: float) -> int:
    """The next section heading after a sidekick class: a heading set well above body height (art credits,
    set far taller still, are not headings)."""
    for j in range(i + 1, stop):
        t = L[j].text.strip()
        if _heading_like(t) and _KICK_END_MIN * med <= L[j].height <= _KICK_END_MAX * med:
            return j
    return stop


# a feature's text opens with the level it is gained at; a sub-heading inside a feature (a Fighting Style option,
# a Metamagic option, "Spell Slots") does not
_HEAD_CUE = re.compile(r"^(?:at|starting at|beginning at|by|by the time you reach|(?:beginning |starting )?when you "
                       r"reach)\s+(\S+?)[,]?\s+level\b", re.I)
_SPELL_FEATURES = ("Spellcasting", "Pact Magic")


def _cued_headings(L: list[Line], a: int, end: int, sections: list[tuple[str, int]], skip: set[int]) \
        -> list[tuple[str, str]]:
    """(heading text, level cue) of each feature heading in the class text that no table name claimed: a heading
    (one or two heading lines) whose text opens with a level cue ("At 2nd level", "11th-level Expert feature").
    A 1st-level cue under the Spellcasting feature ("Cantrips": "At 1st level, you know three cantrips") is the
    feature's own sub-heading, not a feature."""
    matched = {i for _, i in sections}
    out = []
    i = a + 1
    while i < end:
        t = L[i].text.strip()
        if i in matched or i in skip or not _heading_like(t) \
                or any(_like(t, h, _SECTION_HEAD_MATCH) for h in _SECTION_HEADS) \
                or (i - 1 >= 0 and (i - 1) in matched):
            i += 1
            continue
        k = i + 1
        while k < min(end, i + _CUE_HEADING_LINES) and k not in skip and _heading_like(L[k].text) \
                and k not in matched:
            k += 1
        cue_text = fix_digits(" ".join(L[j].text.strip() for j in range(k, min(end, k + _CUE_TEXT_LINES))))
        m = _HEAD_CUE.match(cue_text) or _LABEL_CUE.match(cue_text)
        lvl = ordinal(fix_digits(m.group(1).replace(" ", "")).rstrip(",")) if m else None
        if lvl is not None:
            owner = max(((j, n) for n, j in sections if j < i), default=(0, ""))[1]
            if not (lvl == _SPELL_CUE_LEVEL and any(_like(owner, s, _SPELL_FEATURE_MATCH) for s in _SPELL_FEATURES)):
                out.append((" ".join(L[j].text.strip() for j in range(i, k)), m.group(0)))
        i = k
    return out


def _build(L: list[Line], ctx: ParseContext, cls: str, start: int, a: int, end: int, table: Table | None,
           src: str, sidekick: bool = False) -> Parsed:
    lines = L[start:end]
    text = "\n".join(l.text for l in lines)
    refs = _class_features(table, cls, src) if table is not None and cls else None
    skip_idx = {i for i in range(a, end) if _in_table(L[i], table)}
    sections = _feature_sections(L, a, end, _feature_names(refs), skip_idx)
    spelling = {n: _printed_spelling(n, L[i].text) for n, i in sections}
    refs = _respell(refs, spelling)
    sections = [(spelling[n], i) for n, i in sections]
    saves, sp = _proficiencies(L, a, end)
    group = SUBCLASS_GROUPS.get(cls)
    fields: dict = {
        "hd": _hd(L[a].text), "proficiency": saves, "startingProficiencies": sp,
        # TCE prints the multiclassing rules in a sidebar, which the entries leave out
        "multiclassing": _multiclassing("\n".join(l.text for l in with_sidebars(ctx, L[start], L[end - 1]))),
        "subclassTitle": group[0] if group and _squash(group[0]) in _squash(text) else None,
        "classFeatures": refs, "entries": _entries(L, sections, end, skip_idx) or None,
    }
    p = Parsed(type=EntityType.CLASS, name=cls, fields=fields, text=text, lines=lines)
    p.checks = class_checks(fields, table, [L[i].text for _, i in sections], text, name=cls, sidekick=sidekick,
                            cued_headings=_cued_headings(L, a, end, sections, skip_idx))
    return p


@dataclass
class ClassSpan:
    """One class chapter found in the book: its lines `L[start:end]`, anchored at the Hit Dice line `a`."""
    L: list[Line]
    cls: str
    start: int
    a: int
    end: int
    table: Table | None
    src: str
    sidekick: bool = False


def find_classes(body: list[Line], ctx: ParseContext) -> list[ClassSpan]:
    """Every class chapter in `body` (reading-ordered lines of the whole book), then the TCE sidekick classes
    (Expert, Spellcaster, Warrior), which print no Hit Dice line."""
    L = character_body(body, ctx)
    if not L:
        return []
    med = statistics.median(l.height for l in L) or 1.0
    anchors = _anchors(L)
    out: list[ClassSpan] = []
    prev_end = 0
    for k, a in enumerate(anchors):
        nxt = anchors[k + 1] if k + 1 < len(anchors) else len(L)
        start, cls = _class_heading(L, a, prev_end, med)
        start = a if start is None else start
        stop = min(nxt, a + _MAX_SECTION, len(L))
        g = _group_end(L, a, stop, cls)
        end = g if g is not None else stop
        if g is None and k + 1 < len(anchors):
            # without a group heading, stop before the next class's chapter heading
            nstart, _ = _class_heading(L, nxt, a + 1, med)
            end = min(end, nstart if nstart is not None else nxt)
        prev_end = end
        table = _find_table(ctx, L[start].page, L[a].page + 1)
        src = class_source(cls, ctx.source) if cls else ""
        out.append(ClassSpan(L, cls, start, a, end, table, src))
    kicks = _sidekick_anchors(L, med)
    for k, (a, cls) in enumerate(kicks):
        stop = min(kicks[k + 1][0] if k + 1 < len(kicks) else len(L), a + _MAX_SECTION)
        end = _sidekick_end(L, a, stop, med)
        table = _find_table(ctx, L[a].page, L[end - 1].page)
        # a sidekick class is defined by the book that prints it
        out.append(ClassSpan(L, cls, a, a, end, table, ctx.source, sidekick=True))
    return out


def read_class(span: ClassSpan, ctx: ParseContext) -> Parsed:
    """The class a span holds: its fields, entries and checks."""
    return _build(span.L, ctx, span.cls, span.start, span.a, span.end, span.table, span.src, span.sidekick)


def parse_classes(body: list[Line], ctx: ParseContext) -> list[Parsed]:
    """Every class in `body`, through the Class layout."""
    from ..layouts import parse_as
    return parse_as(EntityType.CLASS, body, ctx)


# ---------- checks ----------
def _bonus(cell: str) -> str:
    """Normalise a proficiency-bonus cell. The OCR reads a printed '+3' as 'E+' (a known confusion), once with
    a stray '$' (the TCE Warrior table)."""
    c = re.sub(r"\s+", "", cell)
    return "+3" if c in ("E+", "ε+", "3+", "$E+") else fix_digits(c)


def class_checks(fields: dict, table: Table | None, feature_headings: list[str], text: str,
                 name: str = "", sidekick: bool = False,
                 cued_headings: list[tuple[str, str]] | None = None) -> list[Check]:
    who = name or (m.group(1).title() if (m := re.search(r"per (\w+) level", text)) else "this class")
    return [_hit_die(fields, text, sidekick), _table_read(table, who), _bonus_steps(table, who),
            _features_match(fields, table, feature_headings, who, cued_headings or [])]


def _hit_die(fields: dict, text: str, sidekick: bool = False) -> Check:
    name = "hit-die-consistent"
    hd = fields.get("hd") or {}
    faces = hd.get("faces")
    if sidekick and not faces:
        # a sidekick class prints no Hit Dice: the sidekick rolls the Hit Die in its own stat block
        # printed when labelled ("Hit Dice: ld", any token, a superset of _hd's colon case), or unlabelled with a
        # digit ("Hit Dice 1d8"; prose like "spend Hit Dice to heal" has none)
        m = re.search(r"Hit\s*Dice\s*[:;]\s*\S+|Hit\s*Dice\s+\S*\d\S*", text, re.I)
        if m:
            return Check(name, False, f"a Hit Dice line is printed in the sidekick class ('{m.group(0)}') "
                                      "but no Hit Dice were read")
        return Check(name, True)
    if not faces:
        return Check(name, False, "Hit Dice not read")
    flat = fix_digits(re.sub(r"\s+", " ", text))
    m = re.search(r"Hit Points at 1st Level\s*[:;]?\s*(\d+)", flat, re.I)
    if not m:
        return Check(name, False, f"Hit Dice 1d{faces} read but no 'Hit Points at 1st Level' value found")
    first = int(m.group(1))
    if first != faces:
        return Check(name, False, f"Hit Dice 1d{faces} but Hit Points at 1st Level is {first}")
    m = re.search(r"Hit Points at Higher Levels\s*[:;]?\s*1d(\d+)\s*\(or (\d+)\)", flat, re.I)
    if m and (int(m.group(1)) != faces or int(m.group(2)) != faces // 2 + 1):
        return Check(name, False, f"Hit Dice 1d{faces} but Hit Points at Higher Levels is "
                                  f"1d{m.group(1)} (or {m.group(2)}); expected 1d{faces} (or {faces // 2 + 1})")
    return Check(name, True)


def _table_read(table: Table | None, who: str) -> Check:
    name = "level-table-read"
    if table is None:
        return Check(name, False, f"no level table with a Features column read for {who}")
    if len(table.rows) != 20:
        return Check(name, False, f"{who} level table has {len(table.rows)} rows, expected 20")
    if _features_col(table) is None:
        return Check(name, False, f"{who} level table has no Features column (headers {table.headers})")
    return Check(name, True)


def _bonus_steps(table: Table | None, who: str) -> Check:
    name = "proficiency-bonus-steps"
    if table is None:
        return Check(name, False, f"no level table read for {who}")
    col = next((i for i, h in enumerate(table.headers)
                if "proficiency" in _squash(h) or _squash(h).endswith("bonus")), None)
    if col is None:
        return Check(name, False, f"{who} level table has no Proficiency Bonus column")
    bad = []
    for idx, row in enumerate(table.rows):
        lvl = idx + 1
        want = f"+{2 + (lvl - 1) // 4}"
        got = _bonus(row[col]) if col < len(row) else ""
        if got != want:
            bad.append(f"level {lvl}: {got or 'empty'!s} (expected {want})")
    if bad:
        return Check(name, False, f"{who} proficiency bonus off at " + "; ".join(bad[:5]))
    return Check(name, True)


def _features_match(fields: dict, table: Table | None, headings: list[str], who: str,
                    cued: list[tuple[str, str]] = ()) -> Check:
    name = "features-match-table"
    if table is None:
        return Check(name, False, f"no level table read for {who}, so its features cannot be matched")
    refs = fields.get("classFeatures")
    if not refs:
        return Check(name, False, f"no features read from the {who} level table")
    problems = []
    cls = ref_string(refs[0]).split("|")[1]
    # every table feature needs its heading; the two must spell the name alike (case and a trailing die or
    # uses note aside). The refs carry the heading spelling, so the table's own names are compared here.
    missing, differ = [], []
    for n in _feature_names(_class_features(table, cls, "") or refs):
        if any(_squash(n) == _squash(h) for h in headings):
            continue
        best = max(headings, key=lambda h: fuzz.ratio(_squash(n), _squash(h)), default=None)
        if best is not None and fuzz.ratio(_squash(n), _squash(best)) >= 85:
            differ.append(f"the table prints '{n}' but the heading prints '{_printed_spelling(n, best)}'")
        else:
            missing.append(n)
    if missing:
        problems.append("no heading in the class text for " + ", ".join(missing))
    problems += differ
    # and the reverse: every feature heading printed in the class text has its table cell
    names = [_squash(base_name(ref_name(r))) for r in refs]
    for h, cue in cued:
        if not any(fuzz.ratio(_squash(h), n) >= 85 for n in names):
            problems.append(f"the class text prints the feature heading '{h}' ('{cue}') but the level table "
                            f"lists no such feature")
    if not any(ref_string(r).endswith("|1") for r in refs):
        problems.append("level 1 lists no features")
    problems += _level_cues(fields.get("entries") or [], refs)
    gains = sorted({int(ref_string(r).rsplit("|", 1)[1]) for r in refs if isinstance(r, dict)})
    want = SUBCLASS_LEVELS.get(cls)
    if want is not None and gains != want:
        problems.append(f"subclass feature levels {gains} but {cls} gains them at {want}")
    if problems:
        return Check(name, False, f"{who}: " + "; ".join(problems))
    return Check(name, True)


_CUE = re.compile(r"^(?:at|starting at|beginning at|when you reach)\s+(\S+)\s+level\b", re.I)
# the label under a sidekick feature heading: "11th-level Expert feature" (OCR: "1 1th-level")
_LABEL_CUE = re.compile(r"^(\d[\d ]{0,2}(?:st|nd|rd|th))-level\s+\w+\s+feature\b", re.I)


def _level_cues(entries: list, refs: list) -> list[str]:
    """A feature whose text opens with "At 2nd level" / "Starting at 3rd level" must sit at that level in the
    table (catches a Features cell read into the wrong row)."""
    out = []
    for e in entries:
        if not isinstance(e, dict) or not e.get("entries"):
            continue
        first = str(e["entries"][0]).strip()
        m = _CUE.match(first) or _LABEL_CUE.match(first)
        lvl = ordinal(fix_digits(m.group(1).replace(" ", "")).rstrip(",")) if m else None
        if lvl is None:
            continue
        levels = sorted({int(ref_string(r).rsplit("|", 1)[1]) for r in refs
                         if _squash(base_name(ref_string(r).split("|")[0])).rstrip("s") == _squash(e["name"]).rstrip("s")})
        if levels and lvl not in levels:
            out.append(f"{e['name']} text says {m.group(1)} level but the table lists it at level {levels}")
    return out

