"""Spell parser (Player's Handbook layout) and its verification checks."""
from __future__ import annotations

import re
import statistics

from rapidfuzz import fuzz, process

from ..entity_types import EntityType
from ..checks import Check
from ..model import Line
from . import ParseContext, Parsed
from .monster import _ENTRY, SECTIONS, _after_label, _is_heading_caps, _is_size_line, _title, has_label
from .text import join_text

SCHOOLS = {"abjuration": "A", "conjuration": "C", "divination": "D", "enchantment": "E",
           "evocation": "V", "illusion": "I", "necromancy": "N", "transmutation": "T"}
LABELS = ["Casting Time", "Range", "Components", "Duration"]
# how many lines a value may wrap over before the next label must appear
_WINDOW = {0: 4, 1: 3, 2: 10}
_DIGIT = str.maketrans({"I": "1", "i": "1", "l": "1", "O": "0", "o": "0", "S": "5", "Z": "2", "B": "8"})
_NUM = r"[0-9IiOoSZBl]+"
_LEVEL = re.compile(r"^([0-9IlOSZB]{1,2})(?:st|nd|rd|th)[- ]?[Ll]evel\s*([A-Za-z]{6,})\s*(\(\s*\w*\s*\)?)?$")
_CANTRIP = re.compile(r"^([A-Za-z]{6,})\s+cantrip\s*(\(\s*\w*\s*\)?)?$", re.I)
STAT_END_GAP_FACTOR = 0.9  # x median line height: the gap after a summoned stat block's actions that ends it
# casting-time unit as printed -> 5etools unit
_TIME_UNITS = {"action": "action", "bonus action": "bonus", "reaction": "reaction", "round": "round",
               "minute": "minute", "hour": "hour", "day": "day"}
# a casting time's number and unit ("1 bonus action", "10 minutes"), tolerant of OCR digit noise
_TIME = re.compile(rf"^({_NUM})\s*(bonus action|action|reaction|round|minute|hour|day)s?\b", re.I)
PAGE_FURNITURE = re.compile(r"^(?:part \d+\s*\|?\s*spells|spells\s*\|?\s*part \d+|chapter \d+\W.*)$", re.I)
_WORDS = ["one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten"]
_HIGHER = re.compile(r"\bat higher levels?\.\s*", re.I)
# a sidebar label before the name: "Spell: Chaos Bolt" (GGR)
_LABEL = re.compile(r"^\s*spell\s*:\s*", re.I)
# OCR's "Ist"/"lst" for "1st" (ORDINAL on the layout)
ORD = re.compile(r"\b[Il](?=st\b)")
CASTING_TIME = LABELS[0]  # the label right below a level line anchors a spell
STAT_ANCHOR = "Armor Class"  # the label that confirms a creature stat block printed inside a spell
START_LABEL_WINDOW = 3  # the Casting Time label sits within this many lines below the level line (exclusive end)
MAX_BLOCK_LINES = 80  # the last spell's block is read for at most this many lines
FIRST_LABEL_SLACK = 2  # lines between the level line and the first labelled line
SCHOOL_CUTOFF = 70  # fuzz score a printed school word needs
RITUAL_CUTOFF = 70  # fuzz score the "(ritual)" token needs
STAT_SECTION_CUTOFF = 85  # fuzz ratio a header needs to be a stat block section ("Actions" ...)
STAT_SECTION_MAX_WORDS = 3
STAT_SIZE_WINDOW = 3  # a size line follows a stat block's name within this many lines (exclusive end)
STAT_ANCHOR_WINDOW = 3  # ... and Armor Class within this many lines after it (exclusive end)
TALL_LINE_FACTOR = 1.3  # a line taller than this times the median is a heading or a quote line
OVERSIZE_FACTOR = 1.6  # a line taller than this times the median ends the text (or is art, when also short)
QUOTE_END_FACTOR = 1.2  # a pull-quote's tall run ends at a line no taller than this times the median
SHORT_HEADING_MAX_WORDS = 4
QUOTE_MIN_WORDS = 4
QUOTE_MAX_LINES = 10  # a pull-quote's attribution line comes within this many lines
ART_MAX_CHARS = 8  # an oversize line shorter than this is decorative art or a drop cap
RANGE_WORDS = ("touch", "sight", "unlimited")  # printed ranges that are a single word
RANGE_SHAPES = ("hemisphere", "sphere", "cone", "line", "cube")  # shapes of a "Self (30-foot ...)" range


def num(s: str) -> int:
    return int(s.translate(_DIGIT))


def school(word: str) -> str | None:
    hit = process.extractOne(word.lower(), list(SCHOOLS), score_cutoff=SCHOOL_CUTOFF)
    return SCHOOLS[hit[0]] if hit else None


def _ritual(token: str | None) -> bool:
    word = re.sub(r"[^a-z]", "", (token or "").lower())
    return bool(word) and fuzz.ratio(word, "ritual") >= RITUAL_CUTOFF


def _level_line(t: str) -> tuple[int, str | None, bool] | None:
    m = _LEVEL.match(t)
    if m:
        return num(m.group(1)), school(m.group(2)), _ritual(m.group(3))
    m = _CANTRIP.match(t)
    if m:
        return 0, school(m.group(1)), _ritual(m.group(2))
    return None


def _starts(L: list[Line]) -> list[int]:
    """Index of the 'Nth-level school' line, anchored on a Casting Time label right below it."""
    st: list[int] = []
    for i, l in enumerate(L):
        if i == 0 or _level_line(l.text) is None:
            continue
        if any(has_label(L[j].text, CASTING_TIME) for j in range(i + 1, min(i + START_LABEL_WINDOW, len(L)))):
            st.append(i)
    return st


# ---------- field conversion ----------
def time_field(raw: str | None) -> list[dict] | None:
    if not raw:
        return None
    head, _, cond = raw.partition(",")
    out: list[dict] = []
    for part in re.split(r"\s+or\s+", head.strip(), flags=re.I):
        m = _TIME.match(part.strip())
        if not m:
            return None
        out.append({"number": num(m.group(1)), "unit": _TIME_UNITS[m.group(2).lower()]})
    if cond.strip():
        out[-1]["condition"] = cond.strip()
    return out


def _dist_unit(w: str) -> str:
    return "miles" if w.lower().startswith("mile") else "feet"


def range_field(raw: str | None) -> dict | None:
    if not raw:
        return None
    t = raw.strip().lower()
    for word in RANGE_WORDS:
        if t == word:
            return {"type": "point", "distance": {"type": word}}
    if t == "special":
        return {"type": "special"}
    if t == "self":
        return {"type": "point", "distance": {"type": "self"}}
    m = re.match(rf"^self\s*\(\s*({_NUM})[- ](foot|feet|mile|miles)\b(.*)\)$", t)
    if m:
        rest = m.group(3)
        shape = next((s for s in RANGE_SHAPES if s in rest), "radius")
        return {"type": shape, "distance": {"type": _dist_unit(m.group(2)), "amount": num(m.group(1))}}
    m = re.match(rf"^({_NUM})\s*(feet|foot|miles?)$", t)
    if m:
        return {"type": "point", "distance": {"type": _dist_unit(m.group(2)), "amount": num(m.group(1))}}
    return None


def components_field(raw: str | None) -> dict | None:
    if not raw:
        return None
    raw = re.sub(r"\b([VSM])\s*[.;]\s*(?=[VSM]\b)", r"\1, ", raw.strip())  # OCR: "V. S" for "V, S"
    m = re.match(r"^([VSMvsm](?:\s*,\s*[VSMvsm])*)\s*(?:\((.*?)\)?)?\s*$", raw, re.S)
    if not m:
        return None
    letters = {x.strip().upper() for x in m.group(1).split(",")}
    out: dict = {}
    if "V" in letters:
        out["v"] = True
    if "S" in letters:
        out["s"] = True
    if "M" in letters:
        out["m"] = re.sub(r"\s+", " ", m.group(2) or "").strip()
    return out


def duration_field(raw: str | None) -> list[dict] | None:
    if not raw:
        return None
    t = raw.strip().rstrip(".")
    if t.lower().startswith("instantaneous"):
        return [{"type": "instant"}]
    if t.lower() == "special":
        return [{"type": "special"}]
    if t.lower().startswith("until dispelled"):
        return [{"type": "permanent", "ends": ["dispel", "trigger"] if "trigger" in t.lower() else ["dispel"]}]
    t = re.sub(r"(?i)\b(one|two|three|four|five|six|seven|eight|nine|ten)\b",
               lambda m: str(_WORDS.index(m.group(1).lower()) + 1), t)
    m = re.match(rf"^(concentration,?\s*)?(?:up to\s+)?({_NUM})\s*(round|minute|hour|day)s?$", t, re.I)
    if not m:
        return None
    d: dict = {"type": "timed", "duration": {"type": m.group(3).lower(), "amount": num(m.group(2))}}
    if m.group(1):
        d["concentration"] = True
    return [d]


# ---------- block parsing ----------
def _strip_label(t: str, label: str) -> str:
    """Drop 'Components:' / 'Component:' / 'Components:V' (OCR drops letters or the space after the colon)."""
    m = re.match(r"^[A-Za-z ]{3,16}?\s*[:;]\s*", t)
    return t[m.end():].strip() if m else _after_label(t, label).lstrip(": ").strip()


def header(L: list[Line], i: int, end: int) -> tuple[dict[str, str | None], int]:
    """Read the four labelled lines below the level line; returns (raw values, index where the body starts)."""
    vals: dict[str, str | None] = {k: None for k in LABELS}
    j = i + 1
    pos: list[int] = []
    for k, label in enumerate(LABELS):
        lo = j if k == 0 else pos[-1] + 1
        hi = min(end, lo + (FIRST_LABEL_SLACK if k == 0 else _WINDOW[k - 1]))
        hit = next((x for x in range(lo, hi) if has_label(L[x].text, label)), None)
        if hit is None:
            break
        pos.append(hit)
    for k, p in enumerate(pos):
        stop = pos[k + 1] if k + 1 < len(pos) else p + 1
        parts = [_strip_label(L[p].text, LABELS[k])] + [L[x].text for x in range(p + 1, stop)]
        vals[LABELS[k]] = join_text([s for s in parts if s])
    nxt = pos[-1] + 1 if pos else i + 1
    if len(pos) == 4 and duration_field(vals["Duration"]) is None and nxt < end:
        longer = join_text([vals["Duration"] or "", L[nxt].text])  # a wrapped duration value
        if duration_field(longer) is not None:
            vals["Duration"] = longer
            nxt += 1
    return vals, nxt


def paragraphs(body: list[Line]) -> list[str]:
    paras: list[list[str]] = []
    ref: float | None = None
    page: int | None = None
    prev = ""
    for l in body:
        x = l.box[0]
        if page != l.page or ref is None or abs(x - ref) > 3 * l.height:
            ref, page = x, l.page
        else:
            ref = min(ref, x)
        indented = 0.4 * l.height < x - ref <= 3 * l.height
        if paras and not (indented and re.search(r"[.!?:)\"']$", prev)):
            paras[-1].append(l.text)
        else:
            paras.append([l.text])
        prev = l.text
    return [join_text(p) for p in paras]


def _entries(body: list[Line]) -> tuple[list[str], list[dict]]:
    entries: list[str] = []
    higher: list[dict] = []
    for para in paragraphs(body):
        para = ORD.sub("1", para)  # OCR "Ist" for "1st"
        m = _HIGHER.search(para)
        if m and not higher and (m.start() == 0 or para[m.start() - 1] == " "):
            if para[:m.start()].strip():
                entries.append(para[:m.start()].strip())
            higher.append({"type": "entries", "name": "At Higher Levels", "entries": [para[m.end():].strip()]})
        else:
            entries.append(para)
    return entries, higher


def printed_name(raw: str) -> str:
    """Printed spell name, repairing the OCR's lost spaces ('ControlWeatheR', 'Eviland Good')."""
    raw = _LABEL.sub("", raw)
    t = raw if " " in raw.strip() else re.sub(r"(?<=[a-z]{4})(?=[A-Z][a-z])", " ", raw)  # only a lone glued token
    t = _title(t)
    return re.sub(r"\b([A-Z][a-z]{3,})(and|of)\b(?= [A-Z])", lambda m: f"{m.group(1)} {m.group(2)}", t)


def _section_break(l: Line, med: float) -> bool:
    """A caps heading (e.g. 'PARALYZED'), an oversized line, or a short tall heading ('Magic Items')
    ends the spell text."""
    t = l.text.strip()
    short_heading = l.height > TALL_LINE_FACTOR * med and len(t.split()) <= SHORT_HEADING_MAX_WORDS \
        and t[:1].isupper() and not t.endswith((".", ",", ";", ":"))
    return _is_heading_caps(t) or l.height > OVERSIZE_FACTOR * med or short_heading


# a decorative quote ("Scholars have engaged in lengthy debates ... -Fizban") inside the text flow
_ATTRIBUTION = re.compile(r"^[-—–~]\s*[A-Z][\w'. ]{1,30}$")


def _pull_quote(L: list[Line], x: int, end: int, med: float) -> int:
    """Length of a pull-quote starting at x: a run of tall sentence lines closed by an attribution
    line ('-Fizban'). 0 when there is none (a merely tall 'At Higher Levels.' line is not a quote)."""
    t = L[x].text.strip()
    if not (L[x].height > TALL_LINE_FACTOR * med and len(t.split()) >= QUOTE_MIN_WORDS
            and any(c.islower() for c in t)):
        return 0
    for y in range(x + 1, min(x + QUOTE_MAX_LINES, end)):
        if _ATTRIBUTION.match(L[y].text.strip()):
            return y - x + 1
        if L[y].height <= QUOTE_END_FACTOR * med:
            return 0
    return 0


def _stat_section(t: str) -> bool:
    """'Actions', 'Reactions', 'Bonus Actions', 'Legendary Actions' headers inside a stat block."""
    return len(t.split()) <= STAT_SECTION_MAX_WORDS and not t.endswith(".") and \
        process.extractOne(t.lower(), list(SECTIONS), scorer=fuzz.ratio, score_cutoff=STAT_SECTION_CUTOFF) is not None


def _stat_block_at(L: list[Line], x: int, end: int) -> bool:
    """A stat block name at x: a size line within two lines, then Armor Class within two more."""
    for y in range(x + 1, min(x + STAT_SIZE_WINDOW, end)):
        if _is_size_line(L[y].text):
            return any(has_label(L[z].text, STAT_ANCHOR) for z in range(y + 1, min(y + STAT_ANCHOR_WINDOW, end)))
    return False


def _col_gap(a: Line, b: Line) -> float | None:
    """Vertical gap between consecutive lines of one column; None across columns or pages."""
    if a.page != b.page or abs(a.box[0] - b.box[0]) > 100:
        return None
    return b.box[1] - a.box[3]


def collect_body(L: list[Line], med: float, nxt: int, end: int, higher: re.Pattern = _HIGHER,
                  decor=None) -> list[Line]:
    """The spell text's lines from `nxt` to the section break; `higher` opens the higher-level paragraph that ends a
    summoned stat block, `decor(line)` marks a line of decoration to leave out."""
    body: list[Line] = []
    in_block = after_actions = False
    skip_to = 0
    for x in range(nxt, end):
        if x < skip_to:
            continue
        l = L[x]
        if decor is not None and decor(l):
            continue
        if in_block:  # a summoned creature's stat block printed inside the spell (FTD, TCE)
            if not higher.match(l.text):
                if _stat_section(l.text):
                    after_actions = True
                    continue
                g = _col_gap(L[x - 1], l)
                if not (after_actions and g is not None and g >= STAT_END_GAP_FACTOR * med and not _ENTRY.match(l.text)):
                    continue
            in_block = False
        if _stat_block_at(L, x, end):
            in_block, after_actions = True, False
            continue
        quote = _pull_quote(L, x, end, med)
        if quote:
            skip_to = x + quote
            continue
        if l.height > OVERSIZE_FACTOR * med and len(l.text) < ART_MAX_CHARS:
            continue  # decorative art / drop-cap glyphs inside the text flow
        if _section_break(l, med):
            break
        body.append(l)
    return body


def _parse_block(L: list[Line], med: float, i: int, end: int) -> Parsed:
    level, school, ritual = _level_line(L[i].text) or (0, None, False)
    vals, nxt = header(L, i, end)
    body = collect_body(L, med, nxt, end)
    duration = duration_field(vals["Duration"])
    entries, higher = _entries(body)
    fields: dict = {
        "level": level, "school": school, "time": time_field(vals["Casting Time"]),
        "range": range_field(vals["Range"]), "components": components_field(vals["Components"]),
        "duration": duration, "ritual": ritual,
        "concentration": bool(duration and any(d.get("concentration") for d in duration)),
        "entries": entries, "entriesHigherLevel": higher,
    }
    name = printed_name(L[i - 1].text)
    block = [L[i - 1]] + L[i:nxt] + body
    text = "\n".join(l.text for l in block)
    # the structured duration is checked against the printed line, not just against itself
    if vals["Duration"] is not None:
        text = re.sub(r"(?m)^Duration.*$", "Duration: " + vals["Duration"], text, count=1) \
            if re.search(r"(?m)^Duration", text) else text
    return Parsed(type=EntityType.SPELL, name=name, fields=fields, text=text, lines=block)


def parse_spells(lines: list[Line], ctx: ParseContext | None = None) -> list[Parsed]:
    """Parse every spell found in `lines` (reading order, pages concatenated)."""
    from ..layouts import parse_as
    return parse_as(EntityType.SPELL, lines, ctx)


def read_spell(L: list[Line], med: float, i: int, end: int) -> Parsed:
    """The spell whose level line is `L[i]`, its block ending before `end`, with its checks."""
    p = _parse_block(L, med, i, end)
    p.checks = spell_checks(p)
    return p


# ---------- checks ----------
_HIGHER_MARK = re.compile(r"at higher level", re.I)


def _printed(p: Parsed, label: str, until: str) -> str:
    m = re.search(rf"(?ims)^{label}\w*\s*[:;]?\s*(.*?)^{until}", p.text)
    return re.sub(r"\s+", " ", m.group(1)).strip() if m else ""


_SHAPES = ("hemisphere", "sphere", "cone", "line", "cube", "radius")


def _printed_range_kind(printed: str) -> tuple[str | None, str | None]:
    """(kind, shape) of a printed range line: kind is self/touch/sight/unlimited/special/feet/miles."""
    low = printed.lower().strip()
    for word in ("self", "touch", "sight", "unlimited", "special"):
        if low.startswith(word):
            shape = next((s for s in _SHAPES if s in low), None) if word == "self" else None
            return word, shape
    if re.search(r"\bmiles?\b", low):
        return "miles", None
    if re.search(r"\b(?:feet|foot|ft)\b", low):
        return "feet", None
    return None, None


def _range_agrees(p: Parsed) -> bool:
    printed = _printed(p, "Range", "Component")
    rng = p.fields.get("range") or {}
    if not printed:
        return False
    nums = sorted(num(n) for n in re.findall(rf"(?<![A-Za-z]){_NUM}(?![A-Za-z])", printed) if re.search(r"\d|^[IlO]$", n))
    amount = (rng.get("distance") or {}).get("amount")
    got = sorted(([amount] if amount is not None else []))
    if nums != got:
        return False
    # the printed range TYPE must agree with the parsed one ("Self (30-foot radius)" is a self-origin shape)
    kind, shape = _printed_range_kind(printed)
    if kind is None:
        return False
    rtype = rng.get("type")
    dtype = (rng.get("distance") or {}).get("type")
    if rtype == "special":
        got_kind, got_shape = "special", None
    elif rtype == "point":
        got_kind, got_shape = dtype, None
    else:  # a shape: the spell is self-centred
        got_kind, got_shape = "self", rtype
    if kind != got_kind:
        return False
    return shape is None or got_shape is None or shape == got_shape


def _level_school_agrees(p: Parsed) -> bool:
    """The parsed level and school letter must be the ones the printed level line spells."""
    printed = p.lines[1].text if len(p.lines) > 1 else ""
    m = _LEVEL.match(printed)
    if m:
        level, word = num(m.group(1)), m.group(2).lower()
    else:
        m = _CANTRIP.match(printed)
        if not m:
            return False
        level, word = 0, m.group(1).lower()
    name = next((n for n, c in SCHOOLS.items() if c == p.fields.get("school")), None)
    if name is None or p.fields.get("level") != level:
        return False
    best = process.extractOne(word, list(SCHOOLS), score_cutoff=70)
    return best is not None and best[0] == name


def _components_agree(p: Parsed) -> bool:
    printed = _printed(p, "Component", "Duration")
    comp = p.fields.get("components") or {}
    head = printed.split("(")[0]
    letters = set(re.findall(r"\b[VSM]\b", head))
    have = {k.upper() for k in comp}
    return bool(letters) and letters == have


def spell_checks(p: Parsed) -> list[Check]:
    f = p.fields
    time = f.get("time") or []
    comp = f.get("components")
    dur = f.get("duration")

    def chk(name: str, ok: bool, why: str) -> Check:
        return Check(name, ok, "" if ok else why)

    level_ok = (isinstance(f.get("level"), int) and 0 <= f["level"] <= 9 and f.get("school") in SCHOOLS.values()
                and _level_school_agrees(p))
    time_ok = bool(time) and all(isinstance(t.get("number"), int) and t["number"] > 0
                                 and t.get("unit") in _TIME_UNITS.values() for t in time)
    if time_ok and any(t["unit"] == "reaction" for t in time):
        time_ok = all(t.get("condition") for t in time if t["unit"] == "reaction")
    rng = f.get("range")
    range_ok = bool(rng) and (rng["type"] == "special" or bool(rng.get("distance")))
    comp_ok = bool(comp) and ("m" not in comp or bool(comp["m"]))
    printed = re.search(r"(?mi)^Duration:\s*(.*)$", p.text)
    shows_conc = bool(printed and "concentration" in printed.group(1).lower())
    has_conc = bool(dur) and any(d.get("concentration") for d in dur)
    conc_ok = f.get("concentration") is has_conc and (printed is None or shows_conc == has_conc)
    ents = f.get("entries") or []
    last = ents[-1] if ents else ""
    complete = bool(ents) and (not isinstance(last, str) or "\u2022" in last
                               or bool(re.search(r"[.!?:)\"'\u201d]\s*$", last)))  # a bullet list may end unpunctuated
    split_ok = not (not f.get("entriesHigherLevel") and any(_HIGHER_MARK.search(str(e)) for e in ents))
    return [
        chk("level-school", level_ok,
            f"level {f.get('level')!r} / school {f.get('school')!r} not recognised or disagree with the printed level line"),
        chk("casting-time", time_ok, "casting time missing or unparseable"),
        chk("range", range_ok and _range_agrees(p), "range missing, unparseable, or disagrees with the printed line"),
        chk("components", comp_ok and _components_agree(p),
            "components missing, unparseable, or disagree with the printed line"),
        chk("duration", bool(dur), "duration missing or unparseable"),
        chk("concentration-agrees", conc_ok, "concentration flag disagrees with the printed duration"),
        chk("entries-complete", complete, f"description does not end in terminal punctuation: ...{last[-40:]!r}"),
        chk("higher-level-split", split_ok, "'At Higher Levels' still inline in entries"),
    ]
