"""2014 layouts of the section-read types: rules, planes, factions, locations and lore.

All of them come out of the shared section reader (`sections.read_sections`: the book's printed heading tree), so the
reader's recognition constants are class attributes of a common base. Like the other interleaved layouts, `find` puts
each entry's whole result in `Block.meta["parsed"]` and `read` turns it into a builder (output identity outranks a
purer split). Rules are read in one scan of their own. A world section is typed Plane, Faction, Location or Lore only
once its parents and text are known, so the four world layouts share `world.find_world`, computed once per extraction
in `ctx.cache["world"]`, and each keeps its own type's entries. The printed labels, patterns and thresholds that
recognise the entries are class attributes (aliases of the module constants)."""
from __future__ import annotations

from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, Parsed, charcommon, rule, sections, world
from . import register
from .simple import _Interleaved2014Layout


class _SectionLayout(_Interleaved2014Layout):
    """What the section reader recognises: chapter titles, headings, art and quotes, and the structural net."""
    CHAPTER = sections._CHAPTER  # "Chapter 2", "Appendix B" opening a chapter title
    BARE_CHAPTER = sections._BARE_CHAPTER
    CHAPTER_HEIGHT = sections._CHAPTER_HEIGHT
    UNKNOWN_CHAPTER = sections.UNKNOWN_CHAPTER  # the title of a chapter whose title was not read
    MAP_CAPTION = sections._MAP_CAPTION  # "MAP 3.4: DEMENTLIEU"
    ABILITY_ROW = sections._ABILITY_ROW
    ORDINAL = sections._ORDINAL
    HEAD_SIZE = sections._HEAD_SIZE
    SUB_STEP = sections._SUB_STEP  # a sub-heading is set this much (relative) smaller than its section's heading
    OPEN_END = sections._OPEN_END
    OPEN_DROP = sections._OPEN_DROP
    DISPLAY = sections._DISPLAY
    DISPLAY_LINES = sections._DISPLAY_LINES
    CLOSE = sections._CLOSE
    NUMBERED_ROW = sections._NUMBERED_ROW
    SIBLINGS = sections._SIBLINGS
    STEP = sections._STEP  # "4. Describe Your Character"
    ART_INSET = sections._ART_INSET
    QUOTE_TALL = sections._QUOTE_TALL
    QUOTE_JOIN = sections._QUOTE_JOIN
    QUOTE_WORDS = sections._QUOTE_WORDS
    QUOTE_PITCH = sections._QUOTE_PITCH
    QUOTE_CLEAR = sections._QUOTE_CLEAR
    NET_WORDS = sections._NET_WORDS
    NET_DISPLAY = sections._NET_DISPLAY
    NET_CAPS = sections._NET_CAPS
    LABELLED = sections._LABELLED  # "Variant:", "Optional Rule:" before a rule's name
    GENERIC = sections._GENERIC
    ACRONYMS = sections._ACRONYMS
    LONG_NAME = sections._LONG_NAME
    TRAILING_TALL = sections._TRAILING_TALL
    OWN_PART_LABELS = sections._OWN_PART_LABELS
    RANGE_ROW = sections._RANGE_ROW
    LEADIN = sections._LEADIN
    ROW_LINE = sections._ROW_LINE
    DICE_HEADER = charcommon.DICE_HEADER
    SENTENCE_END = charcommon.SENTENCE_END
    SMALL_WORDS = charcommon.SMALL_WORDS


class Rule2014Layout(_SectionLayout):
    entity_type = EntityType.RULE
    _entries = staticmethod(rule.read_rules)
    RULES_CHAPTERS = rule._RULES_CHAPTERS  # the printed chapter titles holding the named rules
    DECLARES = rule._DECLARES  # "this optional rule", "is a rule": a section that calls itself a rule
    DECLARE_LINES = rule._DECLARE_LINES
    CHAPTER_TITLE = rule._CHAPTER_TITLE
    LABEL = rule._LABEL  # "Variant: Encumbrance", "Optional Rule: Mad Winds"
    DOWNTIME = rule._DOWNTIME
    OPTIONS = rule._OPTIONS  # "Combat Options"
    COMPLICATIONS = rule._COMPLICATIONS
    SIBLING_FACTOR = rule._SIBLING_FACTOR
    STAT_PARTS = rule._STAT_PARTS
    UNREAD_HEIGHT = rule._UNREAD_HEIGHT
    TALL = rule._TALL
    MAX_PAGES = rule._MAX_PAGES
    ACTIVITY_HEIGHT = rule._ACTIVITY_HEIGHT
    HEAD_LINES = rule._HEAD_LINES
    CAPTION_LINES = rule._CAPTION_LINES
    NAMED_WORD = rule._NAMED_WORD
    AC_LINE = rule._AC_LINE  # a stat block hosted inside a rule: its Armor Class line ...
    AC_REACH = rule._AC_REACH  # ... within this many lines under its size line
    RUNNING = rule._RUNNING  # a running head or foot the OCR joined
    PAGE_NOISE = rule._PAGE_NOISE
    BOX_GAP = rule._BOX_GAP
    BOX_HEIGHT = rule._BOX_HEIGHT
    BOX_GAP_WIDE = rule._BOX_GAP_WIDE
    LABEL_MAX_WORDS = rule._LABEL_MAX_WORDS
    FOOTNOTE = rule._FOOTNOTE
    SIBLING_MIN = rule._SIBLING_MIN
    SIBLING_LINES = rule._SIBLING_LINES
    ENTRY_LEVEL = rule._ENTRY_LEVEL
    OPTION_LEVEL = rule._OPTION_LEVEL


class _World2014Layout(_SectionLayout):
    SETTINGS = world.SETTINGS  # the setting books, by 5etools source key
    PLURAL_TYPES = world._PLURAL_TYPES  # a parent heading's plural head noun types its children
    TYPE_WORDS = world._TYPE_WORDS
    GAP = world._GAP
    STAT_HEADINGS = world._STAT_HEADINGS
    STAT_LINE = world._STAT_LINE  # a stat block's own forms, printed inside a section
    STAT_SPAN = world._STAT_SPAN
    CHAPTER_PREFIX = world._CHAPTER_PREFIX
    CONTAINER = world._CONTAINER
    CONTAINER_KIDS = world._CONTAINER_KIDS
    LISTING_PAGES = world._LISTING_PAGES
    CLAIMED = world._CLAIMED
    MAX_PAGES = world._MAX_PAGES
    PAGE_FACTOR = world._PAGE_FACTOR
    SIBLING_FACTOR = world._SIBLING_FACTOR
    DOUBT = world._DOUBT
    RECURRING = world._RECURRING
    RUN = world._RUN
    PEER = world._PEER
    PEER_SIZE = world._PEER_SIZE
    NAMED = world._NAMED
    TALL_LINE = world._TALL_LINE
    MIN_PROSE = world._MIN_PROSE
    HEAD_LINES = world._HEAD_LINES
    TOP_LEVEL = world._TOP_LEVEL
    HEAD_WORD = world._HEAD_WORD
    OF_SPLIT = world._OF_SPLIT
    GERUND = world._GERUND
    GERUND_MIN = world._GERUND_MIN
    DOMAINS_NOUN = world._DOMAINS_NOUN
    DIVINE_DOMAINS = world._DIVINE_DOMAINS
    ASIDE = world._ASIDE
    PROPER_MIN = world._PROPER_MIN
    MID_SENTENCE = world._MID_SENTENCE
    LEAD_MIN = world._LEAD_MIN
    LEFTOVER_HELD = world._LEFTOVER_HELD
    LEFTOVER_SHARE = world._LEFTOVER_SHARE
    LEFTOVER_PROSE = world._LEFTOVER_PROSE
    PLAIN_MIN = world._PLAIN_MIN
    ENTRY_TITLE_MIN = world._ENTRY_TITLE_MIN
    HEADING_WORDS = world._HEADING_WORDS
    HEADING_WORD_MIN = world._HEADING_WORD_MIN
    HEADING_ENDS = world._HEADING_ENDS
    APOSTROPHE_WORD = world._APOSTROPHE_WORD
    DOUBT_REACH = world._DOUBT_REACH
    PARALLEL_LAST_MIN = world._PARALLEL_LAST_MIN
    CAPS_SHARE = world._CAPS_SHARE
    TAIL_ENDS = world._TAIL_ENDS
    STRAY_MIN = world._STRAY_MIN
    SIBLING_MIN = world._SIBLING_MIN
    SIBLING_LINES = world._SIBLING_LINES
    TITLE_LINES = world._TITLE_LINES
    WORD_TOKEN = world._WORD_TOKEN
    NOISE_TOKEN = world._NOISE_TOKEN
    LOWER_WORD = world._LOWER_WORD
    GOD_ALIAS = world._GOD_ALIAS
    END_CLOSE = world._END_CLOSE
    END_HOLDS = world._END_HOLDS
    TITLE_OVER_PROSE = world._TITLE_OVER_PROSE
    PEER_STEPS = world._PEER_STEPS
    LEADIN_STEPS = world._LEADIN_STEPS
    BEFORE_MIN = world._BEFORE_MIN
    DISPLAY_PAGES = world._DISPLAY_PAGES
    LEVELLED = world._LEVELLED  # "(Levels 1-4)": a parenthetical with a number tells sibling tables apart
    SIGNED = world._SIGNED
    DIE_HEADER = world._DIE_HEADER
    TABLE_ROW = world._TABLE_ROW
    ROWS = world._ROWS
    CLOSE_MID = world._CLOSE_MID
    CLIPPED = world._CLIPPED
    HELD_SIBLING = world.HELD_SIBLING
    SENTENCE = world._SENTENCE


class Plane2014Layout(_World2014Layout):
    entity_type = EntityType.PLANE

    @staticmethod
    def _entries(body: list[Line], ctx: ParseContext) -> list[Parsed]:
        return [p for p in world.find_world(body, ctx) if p.type == EntityType.PLANE]


class Faction2014Layout(_World2014Layout):
    entity_type = EntityType.FACTION

    @staticmethod
    def _entries(body: list[Line], ctx: ParseContext) -> list[Parsed]:
        return [p for p in world.find_world(body, ctx) if p.type == EntityType.FACTION]


class Location2014Layout(_World2014Layout):
    entity_type = EntityType.LOCATION

    @staticmethod
    def _entries(body: list[Line], ctx: ParseContext) -> list[Parsed]:
        return [p for p in world.find_world(body, ctx) if p.type == EntityType.LOCATION]


class Lore2014Layout(_World2014Layout):
    entity_type = EntityType.LORE

    @staticmethod
    def _entries(body: list[Line], ctx: ParseContext) -> list[Parsed]:
        return [p for p in world.find_world(body, ctx) if p.type == EntityType.LORE]


register(Rule2014Layout())
register(Plane2014Layout())
register(Faction2014Layout())
register(Location2014Layout())
register(Lore2014Layout())
