"""2024 layout of classes (the 2024 Player's Handbook).

A class chapter opens with an art page, then the "Core <Class> Traits" table: eight labelled rows ("Primary Ability
Intelligence", "Hit Point Die D6 per Wizard level", "Saving Throw ...", "Skill Proficiencies Choose 2: ...", weapon
and tool proficiencies, "Armor Training", "Starting Equipment") printed without colons, the first line of a value
beside its label and the wrapped lines in a second column, among the description text the reading order interleaves
with it. The "Hit Point Die D6 per Wizard level" row anchors the chapter and names the class (the "Core <Class>
Traits" heading is sometimes read badly or not at all). A "<Class> Features" table lists the features of each level;
below it each feature is a "Level N: <Feature>" heading over its text. The chapter ends where the spell list or the
subclasses begin. The fields take the 2014 Class shapes (`hd`, `proficiency`, `startingProficiencies`,
`classFeatures` refs "<Feature>|<Class>||<Level>", `entries`); `primaryAbility` and `startingEquipment` are read from
the traits table too."""
from __future__ import annotations

import re
from dataclasses import dataclass

from rapidfuzz import fuzz

from ..builder import EntityBuilder
from ..checks import Check
from ..entity_types import EntityType
from ..layout import fix_digits
from ..model import Line
from ..parsers import ParseContext, Parsed, charclass, charcommon
from ..parsers.charcommon import SENTENCE_END, like, squash, vertical
from ..parsers.monster import _join_text
from ..parsers.spell import _paragraphs
from ..systems import GameSystem
from . import Block, register

# ---------- the traits table ----------
HIT_DIE_LINE = re.compile(r"^hit\s*point\s*die\s+d\s*(\S{1,3})\s+per\s+([a-z]+)\s+level\b", re.I)  # "Hit Point Die D6 per Wizard level"
PRIMARY_ABILITY = "Primary Ability"
HIT_POINT_DIE = "Hit Point Die"
SAVING_THROW = "Saving Throw"
SKILL_PROFICIENCIES = "Skill Proficiencies"
WEAPON_PROFICIENCIES = "Weapon Proficiencies"
TOOL_PROFICIENCIES = "Tool Proficiencies"
ARMOR_TRAINING = "Armor Training"
STARTING_EQUIPMENT = "Starting Equipment"
TRAIT_LABELS = (PRIMARY_ABILITY, HIT_POINT_DIE, SAVING_THROW, SKILL_PROFICIENCIES, WEAPON_PROFICIENCIES,
                TOOL_PROFICIENCIES, ARMOR_TRAINING, STARTING_EQUIPMENT)
LABEL_MATCH = 85  # fuzz ratio of a line's first words to a printed label
LABEL_SLACK = 2  # characters the OCR may lose from a label ("Proficiencies" alone is the table's sub-header, no label)
TABLE_BACK = 3  # lines before the anchor row searched for the first label (Primary Ability)
TABLE_REACH = 40  # lines after the anchor row searched for the last label's wrapped value
VALUE_OFFSET = 5.0  # a wrapped value starts this many line heights right of the label column's left edge
VALUE_GAP = 2.0  # ... and no further below the line above it than this many line heights
LABEL_ALIGN = 3.0  # a label line starts within this many line heights of the anchor row's left edge
SKILL_CHOICE = re.compile(r"^choose\s+(\w+)\s*[:;]\s*(.*)$", re.I)  # "Choose 2: Arcana, History, ..."
SKILL_ANY = re.compile(r"^choose any\s+(\w+)", re.I)  # "Choose any 3 skills (see chapter 1)"
PARENTHETICAL = re.compile(r"\s*\([^)]*\)")  # "(see chapter 6)": a reference, not a proficiency
NAME_SPLIT = re.compile(r",|\band\b|\bor\b|&")  # "Strength or Dexterity", "Insight, Nature, or Religion"
ALTERNATIVE_SPLIT = re.compile(r"\bor\b|,")  # the choices of a primary ability
WEAPON_SPLIT = re.compile(r"\s+and\s+(?=martial|simple)|,\s*", re.I)  # "Simple weapons and Martial weapons that ..."
WEAPONS_WORD = " weapons"
ARMOR_KINDS = ("light", "medium", "heavy")
SHIELD_WORD = "shield"
NUMBER_WORDS = charclass._NUMBER_WORDS
NAME_MATCH = charclass._NAME_MATCH  # fuzz ratio of an ability or skill name to the printed one

# ---------- the chapter's bounds ----------
SUBCLASS_HEADING = "{} Subclasses"  # the heading that opens the subclasses
SPELL_LIST_HEADING = "{} Spell List"  # ... or the spell list the class's text ends before
SUBCLASS_INTRO = "A {} subclass is a specialization"  # ... or the sentence under that heading
END_MATCH = 85
END_MAX_WORDS = 3  # an end heading is at most this many words
INTRO_PREFIX = 2  # extra characters of a line compared with the intro sentence
LABEL_MAX_WORDS = 6  # a short line directly above an end marker (an art label) is cut with it
TITLE_PAGES = 1  # a chapter's art page is this many pages before its traits table

# ---------- the features table ----------
FEATURES_CAPTION = "{} Features"  # "Wizard Features" over the table
FEATURES_HEADER_START = "level"  # the table's header row: "Level Bonus Class Features"
FEATURES_HEADER_END = "classfeatures"
CAPTION_MATCH = 80
ROW = re.compile(r"^\s*(?:(\S{1,3})\s+)?\S{0,2}\+\s*\d?\s*(.*)$")  # "1 +2 Spellcasting, Ritual Adept," (OCR: "5 E+ ...")
VALUE = re.compile(r"[+\-–—]?\d+(?:/\d+)?|[+\-]?\d*[dD][\dlIO]+|[–—-]|ft\.?")  # a value of a column beside the features
TABLE_ROW_REACH = 6  # lines after the caption the first row is within
MAX_LEVEL = 20
MIN_LEVEL = 1
CONT_OFFSET = 3.0  # a feature wrapped onto its own line starts this many line heights right of its row
CONT_MAX_WORDS = 8
SUBCLASS_FEATURE = "Subclass Feature"  # the cell of the later subclass levels
SUBCLASS_TITLE = "{} Subclass"  # the cell (and heading) of the level a subclass is chosen
GAIN_KEY = "gainSubclassFeature"
NUMERIC_MIN_TOKENS = 3  # a row of values ("5 17 4 3 3 2") has at least this many tokens ...
NUMERIC_TOKEN_MAX = 4  # ... each at most this long ...
NUMERIC_SHARE = 0.5  # ... and this share of them with a digit
NUMERIC_RUN_MIN = 2  # rows in a row make a table
NUMERIC_LONE_TOKENS = 8  # ... or one row of this many tokens does (a column the OCR read as one line)
HEADER_BACK = 4  # short lines above a numeric table that are its title and header
HEADER_MAX_WORDS = 12
SLOTS_TITLE = "Prepared Spell Slots per Spell Level"  # the title of the spell-slot table
SLOTS_MATCH = 80

# ---------- the feature headings ----------
HEADING = re.compile(r"^\s*le\w{2,3}\s*([^\s:;]{0,3})\s*[:;]\s*(\S.*)$", re.I)  # "Level 18: Spell Mastery", OCR "Levell:"
LOOSE_HEADING = re.compile(r"^\s*[^:;]{1,10}[:;]\s*(\S.*)$")  # a heading whose "Level N" is misread ("L. aL3: ...")
SUB_MAX_WORDS = 6  # a sub-section heading ("Eldritch Invocation Options") is at most this many words ...
SUB_GAP = 1.3  # ... and set this many line heights below the line above it, or at the top of a page
HEADING_JUNK = re.compile(r"^[\s\d:;]+")  # "Leve: 7: Beguiling Twist": the level read as part of the name
HEADING_MIN_LETTERS = 3
SECTION_MATCH = charclass._SECTION_MATCH  # fuzz ratio of a heading to a table feature name
LEVEL_DIGITS = charcommon._ORD_DIGIT  # OCR digit noise of a level number ("ll" is 11, "1O" is 10)
ASI_NAME = "Ability Score Improvement"
CAPS_MIN_WORDS = 4  # a caption in capitals is at least this many words ...
CAPS_SHARE = 0.7  # ... and this share of them all capitals
HEADING_MAX_WORDS = charclass._HEADING_MAX_WORDS

# the checks' names
HIT_DIE_CHECK = "hit-die-read"
FEATURES_CHECK = "features-table-read"


@dataclass
class ClassSpan2024:
    """One class chapter: its lines `L[start:end]`, the class and the index `a` of its Hit Point Die row."""
    L: list[Line]
    cls: str
    start: int
    a: int
    end: int
    faces: int


def _class_name(word: str) -> str | None:
    return next((c for c in charcommon.SUBCLASS_GROUPS if like(word, c, NAME_MATCH)), None)


def _die(token: str) -> int | None:
    digits = token.translate(LEVEL_DIGITS)
    return int(digits) if digits.isdigit() else None


def _anchors(L: list[Line]) -> list[tuple[int, str, int]]:
    """(index, class, faces) of each "Hit Point Die D6 per Wizard level" row."""
    out = []
    for i, l in enumerate(L):
        m = HIT_DIE_LINE.match(l.text.strip())
        cls = _class_name(m.group(2)) if m else None
        faces = _die(m.group(1)) if m else None
        if cls and faces:
            out.append((i, cls, faces))
    return out


def _end_marker(L: list[Line], a: int, stop: int, cls: str) -> int | None:
    """Index of the heading or sentence where the class's own text ends (the spell list or the subclasses)."""
    heads = (SUBCLASS_HEADING.format(cls), SPELL_LIST_HEADING.format(cls))
    intro = SUBCLASS_INTRO.format(cls)
    for i in range(a + 1, stop):
        t = L[i].text.strip()
        if len(t.split()) <= END_MAX_WORDS and not t.endswith(SENTENCE_END) \
                and any(like(t, h, END_MATCH) for h in heads):
            return i
        if like(t[:len(intro) + INTRO_PREFIX], intro, END_MATCH):
            return i
    return None


def _cut_labels(L: list[Line], m: int, floor: int) -> int:
    """`m` moved up over the short art-label lines (a subclass name, "SUBCLASS") directly above it on its page."""
    while m - 1 > floor and L[m - 1].page == L[m].page and len(L[m - 1].text.split()) <= LABEL_MAX_WORDS \
            and not L[m - 1].text.strip().endswith(SENTENCE_END):
        m -= 1
    return m


def find_classes(body: list[Line], ctx: ParseContext) -> list[ClassSpan2024]:
    """Every class chapter of the book, from the first line of its traits table's page to its end marker."""
    L = charcommon.character_body(body, ctx)
    anchors = _anchors(L)
    out: list[ClassSpan2024] = []
    for k, (a, cls, faces) in enumerate(anchors):
        start = next(i for i, l in enumerate(L) if l.page == L[a].page)
        stop = len(L)
        if k + 1 < len(anchors):
            nxt = anchors[k + 1][0]
            stop = next(i for i, l in enumerate(L) if l.page >= L[nxt].page - TITLE_PAGES)
            stop = max(stop, a + 1)
        m = _end_marker(L, a, stop, cls)
        end = _cut_labels(L, m, a) if m is not None else stop
        out.append(ClassSpan2024(L, cls, start, a, end, faces))
    return out


# ---------- traits ----------
def _label_of(text: str) -> tuple[str, str] | None:
    """(label, the rest of the line) when the line opens with a traits label."""
    t = text.strip()
    for label in TRAIT_LABELS:
        if len(t) >= len(label) - LABEL_SLACK and like(t[:len(label)], label, LABEL_MATCH) \
                and t[len(label):len(label) + 1] in ("", " "):
            return label, t[len(label):].strip()
    return None


def read_traits(L: list[Line], a: int, end: int) -> dict[str, str]:
    """The traits table's value by label. A label opens at the row's left edge; its value's wrapped lines are the
    lines in the value column no further below the line above them than a wrapped line sits. Any other line (the
    description the reading order interleaves with the table) is skipped, not a stop."""
    anchor = L[a]
    left = anchor.box[0]
    vals: dict[str, list[str]] = {}
    cur: str | None = None
    last_y = 0.0
    for i in range(max(0, a - TABLE_BACK), min(end, a + TABLE_REACH)):
        l = L[i]
        if l.page != anchor.page or vertical(l.box):
            continue
        hit = _label_of(l.text) if abs(l.box[0] - left) <= LABEL_ALIGN * anchor.height else None
        if hit and hit[0] not in vals:
            cur = hit[0]
            vals[cur] = [hit[1]]
            last_y = l.box[1]
        elif cur is not None and l.box[0] - left >= VALUE_OFFSET * anchor.height \
                and 0 <= l.box[1] - last_y <= VALUE_GAP * l.height + anchor.height:
            vals[cur].append(l.text.strip())
            last_y = l.box[1]
    return {k: _join_text([p for p in v if p]).strip() for k, v in vals.items()}


def _abilities(value: str) -> list[str] | None:
    return charclass._abilities(value)


def _primary(value: str) -> list[dict] | None:
    """"Strength or Dexterity" -> [{str}, {dex}]; "Dexterity and Wisdom" -> [{dex, wis}] (the 5etools shape)."""
    out = []
    for alt in ALTERNATIVE_SPLIT.split(value):
        ab = _abilities(alt)
        if ab:
            out.append({a: True for a in ab})
    return out or None


def _armor(value: str) -> list[str] | None:
    low = value.lower()
    out = [k for k in ARMOR_KINDS if k in low]
    if SHIELD_WORD in low:
        out.append(SHIELD_WORD)
    return out or None


def _weapons(value: str) -> list[str] | None:
    out = []
    for seg in WEAPON_SPLIT.split(PARENTHETICAL.sub("", value).strip(" .")):
        key = seg.strip().lower()
        if key.endswith(WEAPONS_WORD) and " " not in key[:-len(WEAPONS_WORD)]:
            key = key[:-len(WEAPONS_WORD)]
        if key and not key.startswith(charclass._NONE):
            out.append(key)
    return out or None


def _count(word: str) -> int | None:
    """"2" or "two" -> 2."""
    digits = fix_digits(word)
    return int(digits) if digits.isdigit() else NUMBER_WORDS.get(word.lower())


def _skills(value: str) -> list | None:
    v = value.strip(" .")
    m = SKILL_CHOICE.match(v)
    if not m:
        any_m = SKILL_ANY.match(v)
        n = _count(any_m.group(1)) if any_m else None
        return [{"any": n}] if n else None
    count = _count(m.group(1))
    names = []
    for tok in NAME_SPLIT.split(m.group(2)):
        tok = tok.strip(" .")
        if tok:
            hit = next((s for s in charcommon.SKILLS if like(tok, s, NAME_MATCH)), None)
            if hit is None:
                return None
            names.append(hit.lower())
    return [{"choose": {"from": names, "count": count}}] if count and names else None


def _proficiencies(traits: dict[str, str]) -> dict | None:
    sp: dict = {}
    if ARMOR_TRAINING in traits and (v := _armor(traits[ARMOR_TRAINING])):
        sp["armor"] = v
    if WEAPON_PROFICIENCIES in traits and (v := _weapons(traits[WEAPON_PROFICIENCIES])):
        sp["weapons"] = v
    if TOOL_PROFICIENCIES in traits and (v := charclass._items(traits[TOOL_PROFICIENCIES])):
        sp["tools"] = [t.lower() for t in v]
    if SKILL_PROFICIENCIES in traits and (v := _skills(traits[SKILL_PROFICIENCIES])):
        sp["skills"] = v
    return sp or None


# ---------- tables ----------
def _level(token: str) -> int | None:
    digits = token.translate(LEVEL_DIGITS)
    return int(digits) if digits.isdigit() and MIN_LEVEL <= int(digits) <= MAX_LEVEL else None


def features_table(L: list[Line], a: int, end: int, cls: str) -> tuple[list[tuple[int, list[str]]], set[int]]:
    """The (level, feature names) rows of the "<Class> Features" table and the indices of its lines. A row's level is
    its printed ordinal when that follows the row above, else the row above's plus one (the ordinal may be garbled
    or lost). A feature the column wraps onto a line of its own, set well right of the row, joins the row above."""
    caption = FEATURES_CAPTION.format(cls)

    def heads_table(i: int) -> bool:
        sq = squash(L[i].text)
        return (sq.startswith(FEATURES_HEADER_START) and sq.endswith(FEATURES_HEADER_END)) \
            or (len(L[i].text.split()) <= HEADING_MAX_WORDS and not L[i].text.strip().endswith(SENTENCE_END)
                and like(L[i].text, caption, CAPTION_MATCH))

    # the first caption or header line a row follows closely (a "Wizard Class Features" heading is not one)
    first = start = None
    for i in range(a, end):
        if heads_table(i):
            start = next((j for j in range(i, min(end, i + TABLE_ROW_REACH)) if ROW.match(L[j].text.strip())), None)
            if start is not None:
                first = i
                break
    if first is None or start is None:
        return [], set()
    rows: list[list] = []  # [level, cell]
    row_line = start
    last = start
    for j in range(start, end):
        t = L[j].text.strip()
        m = ROW.match(t)
        if m:
            prev = rows[-1][0] if rows else 0
            tok = _level(m.group(1)) if m.group(1) else None
            rows.append([tok if tok and tok > prev else prev + 1, m.group(2).strip()])
            row_line = j
        elif rows and L[j].page == L[row_line].page and not vertical(L[j].box) \
                and len(t.split()) <= CONT_MAX_WORDS \
                and L[j].box[0] - L[row_line].box[0] >= CONT_OFFSET * L[j].height:
            rows[-1][1] = f"{rows[-1][1]} {t}"
        else:
            break
        last = j
        if rows[-1][0] >= MAX_LEVEL:
            break
    return [(lv, _names(cell)) for lv, cell in rows if lv <= MAX_LEVEL], set(range(first, last + 1))


def _names(cell: str) -> list[str]:
    """The feature names of a Features cell: its comma-separated items without the values of the columns beside it
    ("Bardic Inspiration, D6" -> one name; "Ability Score 4 Improvement" -> "Ability Score Improvement")."""
    out = []
    for item in charclass._ITEM_SPLIT.split(re.sub(r"\s+", " ", cell)):
        name = re.sub(r"\([^)]*\)|\S+", lambda m: m.group(0) if m.group(0).startswith("(") or not VALUE.fullmatch(m.group(0))
                      else "", item)
        name = re.sub(r"\s+", " ", name).strip()
        if name and name not in charclass._EMPTY_CELLS:
            out.append(name)
    return out


def _numeric(text: str) -> bool:
    """A row of values: several short tokens, half of them with a digit ("5 17 4 3 3 2", "1d6 2 +10 ft.")."""
    tokens = text.split()
    return len(tokens) >= NUMERIC_MIN_TOKENS and all(len(t) <= NUMERIC_TOKEN_MAX for t in tokens) \
        and sum(any(c.isdigit() for c in t) for t in tokens) >= NUMERIC_SHARE * len(tokens)


def _numeric_tables(L: list[Line], a: int, end: int) -> set[int]:
    """The lines of numeric tables (spell slots, rages, focus points) with their title and header lines: runs of rows
    of values, or one line of many (a column the OCR read as a single line)."""
    rows = [i for i in range(a, end) if _numeric(L[i].text)]
    out: set[int] = set()
    run: list[int] = []
    for i in rows + [-1]:  # (the sentinel closes the last run)
        if run and i != run[-1] + 1:
            if len(run) >= NUMERIC_RUN_MIN or len(L[run[0]].text.split()) >= NUMERIC_LONE_TOKENS:
                out.update(run)
                j = run[0] - 1
                while j > a and run[0] - j <= HEADER_BACK and L[j].page == L[run[0]].page \
                        and not HEADING.match(L[j].text) and _table_header(L[j].text):
                    out.add(j)
                    j -= 1
            run = []
        run.append(i)
    return out


def _table_header(text: str) -> bool:
    """A short line with no sentence end, or the spell-slot table's title whatever the OCR made of its end."""
    t = text.strip()
    return (len(t.split()) <= HEADER_MAX_WORDS and not t.endswith(SENTENCE_END)) \
        or like(t[:len(SLOTS_TITLE) + INTRO_PREFIX], SLOTS_TITLE, SLOTS_MATCH)


# ---------- features ----------
def _headings(L: list[Line], a: int, end: int, skip: set[int], names: list[str]) -> list[tuple[int, int | None, str]]:
    """(index, level, name) of each "Level N: Name" heading of the class text. A line whose "Level N" the OCR lost
    ("L. aL3: MONK SUBCLASS") is a heading too when what follows its colon is a feature the table lists."""
    out = []
    for i in range(a, end):
        if i in skip or vertical(L[i].box):
            continue
        m = HEADING.match(L[i].text)
        loose = None if m else LOOSE_HEADING.match(L[i].text)
        if loose and not any(fuzz.ratio(squash(loose.group(1)), squash(n)) >= SECTION_MATCH for n in names):
            loose = None
        if not (m or loose):
            continue
        name = HEADING_JUNK.sub("", (m or loose).group(2 if m else 1)).strip()
        if sum(c.isalpha() for c in name) >= HEADING_MIN_LETTERS:
            out.append((i, _level(m.group(1)) if m else None, name))
    return out


def _ref(name: str, cls: str, src: str, level: int, gain: bool):
    ref = f"{name}|{cls}|{src}|{level}"
    return {"classFeature": ref, GAIN_KEY: True} if gain else ref


def _features(rows: list[tuple[int, list[str]]], heads: list[tuple[int, int | None, str]], cls: str, src: str) \
        -> tuple[list, dict[int, str]]:
    """The class's feature refs and, per heading index, the spelling of its feature. The table names every feature
    and level; a heading no table feature matches (a table row the OCR lost) adds its own."""
    names = [n for _, cell in rows for n in cell]
    fix = charclass._majority_spelling(names)
    gains = {squash(SUBCLASS_FEATURE), squash(SUBCLASS_TITLE.format(cls))}
    refs: list = []
    table_names: list[str] = []  # the feature names without their notes ("Action Surge (two uses)")
    for level, cell in rows:
        for raw in cell:
            name = fix.get(raw, raw)
            gain = squash(name) in gains
            name = SUBCLASS_FEATURE if squash(name) == squash(SUBCLASS_FEATURE) else name
            refs.append(_ref(charclass._FIRST_GRANT.sub("", name), cls, src, level, gain))
            if charclass._base(name) not in table_names:
                table_names.append(charclass._base(name))
    spelling: dict[int, str] = {}
    taken: set[str] = set()
    prev = 0

    def closest(raw: str, pool: list[str]) -> str | None:
        best = max((n for n in pool if n != SUBCLASS_FEATURE), key=lambda n: fuzz.ratio(squash(n), squash(raw)),
                   default=None)
        return best if best is not None and fuzz.ratio(squash(best), squash(raw)) >= SECTION_MATCH else None

    for i, level, raw in heads:
        best = closest(raw, [n for n in table_names if n not in taken]) or closest(raw, table_names)
        if best is not None:  # (a feature printed under two levels has a heading for each)
            spelling[i] = best
            taken.add(best)
        else:
            name = charcommon.name_case(raw)
            spelling[i] = name
            refs.append(_ref(name, cls, src, level if level and level >= prev else prev or MIN_LEVEL,
                             squash(name) == squash(SUBCLASS_TITLE.format(cls))))
        prev = level or prev
    return refs, spelling


def _repeats(refs: list, entries: list[dict], cls: str, src: str) -> list:
    """The levels the Ability Score Improvement text names ("again at Wizard levels 8, 12, and 16") that no table row
    listed."""
    have = {charclass._ref(r).rsplit("|", 1)[1] for r in refs if squash(charclass._ref_name(r)) == squash(ASI_NAME)}
    out = list(refs)
    for e in entries:
        if squash(e["name"]) == squash(ASI_NAME):
            text = " ".join(map(str, e.get("entries") or []))
            m = re.search(r"\blevels?\s+((?:\d+(?:,\s*|\s+and\s+|,\s*and\s+))*\d+)", fix_digits(text), re.I)
            for n in re.findall(r"\d+", m.group(1)) if m else []:
                if n not in have and MIN_LEVEL <= int(n) <= MAX_LEVEL:
                    out.append(_ref(e["name"], cls, src, int(n), False))
    return sorted(out, key=lambda r: int(charclass._ref(r).rsplit("|", 1)[1]))


def _caption(text: str) -> bool:
    """A pull-quote or art caption set in capitals among the text ("A BARD SHAPES INSPIRATION AND IMAGINATION INTO
    MAGIC."): most of its words are all capitals."""
    words = [w for w in text.split() if any(c.isalpha() for c in w)]
    return len(words) >= CAPS_MIN_WORDS and sum(w.isupper() for w in words) >= CAPS_SHARE * len(words)


def _subheading(L: list[Line], j: int) -> bool:
    """A sub-section heading that opens no feature ("Eldritch Invocation Options"): a short title-case line with no
    sentence end, set apart from the line above it (a gap, or the top of a page or column)."""
    t = L[j].text.strip()
    if not t or len(t.split()) > SUB_MAX_WORDS or t.endswith(SENTENCE_END + (",", ";")) \
            or not charcommon.title_case(t) or vertical(L[j].box) or HEADING.match(t):
        return False
    prev = L[j - 1]
    return prev.page != L[j].page or L[j].box[1] < prev.box[1] or L[j].box[1] - prev.box[1] >= SUB_GAP * L[j].height


def _entries(L: list[Line], heads: list[tuple[int, int | None, str]], spelling: dict[int, str], end: int,
             skip: set[int]) -> list[dict]:
    bounds = [i for i, _, _ in heads]
    out = []
    for k, (i, _, _) in enumerate(heads):
        stop = bounds[k + 1] if k + 1 < len(bounds) else end
        cut = next((j for j in range(i + 1, stop) if j not in skip and _subheading(L, j)), stop)
        body = [L[j] for j in range(i + 1, cut) if j not in skip and not vertical(L[j].box) and not _caption(L[j].text)]
        out.append({"type": "entries", "name": spelling[i], "entries": _paragraphs(body) if body else []})
    return out


def read_class(span: ClassSpan2024, ctx: ParseContext) -> Parsed:
    L, a, end, cls = span.L, span.a, span.end, span.cls
    traits = read_traits(L, a, end)
    rows, table = features_table(L, a, end, cls)
    skip = table | _numeric_tables(L, a, end)
    heads = _headings(L, a, end, skip, [charclass._base(n) for _, cell in rows for n in cell])
    src = charcommon.class_source(cls, ctx.source)
    refs, spelling = _features(rows, heads, cls, src)
    entries = _entries(L, heads, spelling, end, skip)
    refs = _repeats(refs, entries, cls, src)
    lines = L[span.start:end]
    text = "\n".join(l.text for l in lines)
    equipment = traits.get(STARTING_EQUIPMENT)
    fields: dict = {
        "hd": {"number": 1, "faces": span.faces},
        "proficiency": _abilities(traits[SAVING_THROW]) if SAVING_THROW in traits else None,
        "startingProficiencies": _proficiencies(traits),
        "multiclassing": None,
        "subclassTitle": SUBCLASS_TITLE.format(cls) if any(isinstance(r, dict) for r in refs) else None,
        "classFeatures": refs or None,
        "entries": entries or None,
        "primaryAbility": _primary(traits[PRIMARY_ABILITY]) if PRIMARY_ABILITY in traits else None,
        "startingEquipment": [{"entries": [equipment]}] if equipment else None,
    }
    p = Parsed(type=EntityType.CLASS, name=cls, fields=fields, text=text, lines=lines)
    p.checks = [
        Check(HIT_DIE_CHECK, bool(fields["proficiency"]) and HIT_POINT_DIE in traits,
              f"the {cls} traits table gives no Saving Throw or Hit Point Die row"),
        Check(FEATURES_CHECK, len(rows) == MAX_LEVEL and any(r.endswith("|1") for r in map(charclass._ref, refs)),
              f"the {cls} features table has {len(rows)} rows read, expected {MAX_LEVEL}"),
    ]
    return p


class Class2024Layout:
    entity_type = EntityType.CLASS
    system = GameSystem.DND5E_2024
    HIT_DIE_LINE = HIT_DIE_LINE
    PRIMARY_ABILITY = PRIMARY_ABILITY
    HIT_POINT_DIE = HIT_POINT_DIE
    SAVING_THROW = SAVING_THROW
    SKILL_PROFICIENCIES = SKILL_PROFICIENCIES
    WEAPON_PROFICIENCIES = WEAPON_PROFICIENCIES
    TOOL_PROFICIENCIES = TOOL_PROFICIENCIES
    ARMOR_TRAINING = ARMOR_TRAINING
    STARTING_EQUIPMENT = STARTING_EQUIPMENT
    TRAIT_LABELS = TRAIT_LABELS
    LABEL_MATCH = LABEL_MATCH
    TABLE_BACK = TABLE_BACK
    TABLE_REACH = TABLE_REACH
    VALUE_OFFSET = VALUE_OFFSET
    VALUE_GAP = VALUE_GAP
    LABEL_ALIGN = LABEL_ALIGN
    SKILL_CHOICE = SKILL_CHOICE
    SKILL_ANY = SKILL_ANY
    PARENTHETICAL = PARENTHETICAL
    LABEL_SLACK = LABEL_SLACK
    CAPS_MIN_WORDS = CAPS_MIN_WORDS
    CAPS_SHARE = CAPS_SHARE
    NAME_SPLIT = NAME_SPLIT
    ALTERNATIVE_SPLIT = ALTERNATIVE_SPLIT
    WEAPON_SPLIT = WEAPON_SPLIT
    WEAPONS_WORD = WEAPONS_WORD
    ARMOR_KINDS = ARMOR_KINDS
    SHIELD_WORD = SHIELD_WORD
    NUMBER_WORDS = NUMBER_WORDS
    NAME_MATCH = NAME_MATCH
    SUBCLASS_HEADING = SUBCLASS_HEADING
    SPELL_LIST_HEADING = SPELL_LIST_HEADING
    SUBCLASS_INTRO = SUBCLASS_INTRO
    END_MATCH = END_MATCH
    END_MAX_WORDS = END_MAX_WORDS
    INTRO_PREFIX = INTRO_PREFIX
    LABEL_MAX_WORDS = LABEL_MAX_WORDS
    TITLE_PAGES = TITLE_PAGES
    FEATURES_CAPTION = FEATURES_CAPTION
    FEATURES_HEADER_START = FEATURES_HEADER_START
    FEATURES_HEADER_END = FEATURES_HEADER_END
    CAPTION_MATCH = CAPTION_MATCH
    ROW = ROW
    TABLE_ROW_REACH = TABLE_ROW_REACH
    MAX_LEVEL = MAX_LEVEL
    MIN_LEVEL = MIN_LEVEL
    VALUE = VALUE
    CONT_OFFSET = CONT_OFFSET
    CONT_MAX_WORDS = CONT_MAX_WORDS
    SLOTS_TITLE = SLOTS_TITLE
    SLOTS_MATCH = SLOTS_MATCH
    SUBCLASS_FEATURE = SUBCLASS_FEATURE
    SUBCLASS_TITLE = SUBCLASS_TITLE
    GAIN_KEY = GAIN_KEY
    NUMERIC_MIN_TOKENS = NUMERIC_MIN_TOKENS
    NUMERIC_TOKEN_MAX = NUMERIC_TOKEN_MAX
    NUMERIC_SHARE = NUMERIC_SHARE
    NUMERIC_LONE_TOKENS = NUMERIC_LONE_TOKENS
    LOOSE_HEADING = LOOSE_HEADING
    SUB_MAX_WORDS = SUB_MAX_WORDS
    SUB_GAP = SUB_GAP
    NUMERIC_RUN_MIN = NUMERIC_RUN_MIN
    HEADER_BACK = HEADER_BACK
    HEADER_MAX_WORDS = HEADER_MAX_WORDS
    HEADING = HEADING
    HEADING_JUNK = HEADING_JUNK
    HEADING_MIN_LETTERS = HEADING_MIN_LETTERS
    SECTION_MATCH = SECTION_MATCH
    ASI_NAME = ASI_NAME
    HEADING_MAX_WORDS = HEADING_MAX_WORDS
    LEVEL_DIGITS = LEVEL_DIGITS
    HIT_DIE_CHECK = HIT_DIE_CHECK
    FEATURES_CHECK = FEATURES_CHECK

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return [Block(s.start, s.end, s.L[s.start:s.end], {"span": s}) for s in find_classes(body, ctx)]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(read_class(block.meta["span"], ctx))]


register(Class2024Layout())
