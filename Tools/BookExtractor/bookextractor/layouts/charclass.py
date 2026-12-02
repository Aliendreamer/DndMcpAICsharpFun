"""2014 layouts of classes and subclasses.

Both split finding from reading. A class chapter is anchored on its "Hit Dice:" line (the TCE sidekick classes on a
sentence naming their table); `find` gives each chapter's span, level table and source in `Block.meta["span"]`, and
`read` builds the class from it. A subclass is found in a subclass group ("Primal Paths"), under a "Cleric: Death
Domain" label or a bare class heading; `find` gives each subclass's span and features, `read` builds its feature refs
and entries. The printed labels, patterns and thresholds that recognise the entries are class attributes (aliases of
the module constants); the sidebar and heading constants of `charcommon`, which both read through, sit on the shared
base."""
from __future__ import annotations

from ..builder import EntityBuilder
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, charclass, charcommon, subclass
from ..systems import GameSystem
from . import Block, register


class _Character2014Layout:
    system = GameSystem.DND5E_2014
    SUBCLASS_GROUPS = charcommon.SUBCLASS_GROUPS  # class -> (singular title, plural heading)
    SUBCLASS_LEVELS = charcommon.SUBCLASS_LEVELS  # the levels a class gains subclass features at
    ABILITIES = charcommon.ABILITIES
    SKILLS = charcommon.SKILLS
    CLASS_SOURCE = charcommon.CLASS_SOURCE
    ORDINAL = charcommon._ORDINAL  # "3rd", tolerant of OCR digit noise
    MIN_LEVEL = charcommon._MIN_LEVEL
    MAX_LEVEL = charcommon._MAX_LEVEL
    SMALL_WORDS = charcommon.SMALL_WORDS
    HEADING_MAX_WORDS = charcommon.HEADING_MAX_WORDS
    HAS_DIGIT = charcommon.HAS_DIGIT
    CREDIT_LETTERS = charcommon._CREDIT_LETTERS  # a sideways art credit
    SIDEBAR_INSET = charcommon._SIDEBAR_INSET  # sidebar boxes are read out of the lines first
    SIDEBAR_MAX_INSET = charcommon._SIDEBAR_MAX_INSET
    SIDEBAR_MIN_LINES = charcommon._SIDEBAR_MIN_LINES
    PROSE_WORDS = charcommon._PROSE_WORDS
    ROW_START = charcommon._ROW_START
    CUE_START = charcommon._CUE_START
    DICE_HEADER = charcommon.DICE_HEADER
    EDGE_PROSE_LEN = charcommon._EDGE_PROSE_LEN
    EDGE_LINES = charcommon._EDGE_LINES
    EDGE_TOLERANCE = charcommon._EDGE_TOLERANCE
    BODY_PROSE_LEN = charcommon._BODY_PROSE_LEN
    ROW_SHARE = charcommon._ROW_SHARE
    CUE_SCAN = charcommon._CUE_SCAN
    AROUND_LINES = charcommon._AROUND_LINES
    PROSE_SHARE = charcommon._PROSE_SHARE
    LEVEL_WORD = charcommon._LEVEL_WORD


class Class2014Layout(_Character2014Layout):
    entity_type = EntityType.CLASS
    MAX_SECTION = charclass._MAX_SECTION  # lines a class section may span before the subclass-group heading
    SECTION_HEADS = charclass._SECTION_HEADS  # headings inside a class's text that open no feature
    NUMBER_WORDS = charclass._NUMBER_WORDS
    FIRST_GRANT = charclass._FIRST_GRANT  # "Action Surge (one use)"
    SIDEKICK = charclass._SIDEKICK  # "A sidekick gains the following class features ... summarized on the X table"
    PAREN = charclass._PAREN
    ARMOR = charclass._ARMOR  # "light armor" -> ["light"]
    WEAPONS = charclass._WEAPONS
    HEAD_CUE = charclass._HEAD_CUE  # a feature's text opens with the level it is gained at
    LABEL_CUE = charclass._LABEL_CUE  # "11th-level Expert feature"
    SPELL_FEATURES = charclass._SPELL_FEATURES
    MINOR = charclass._MINOR
    HEADING_MAX_WORDS = charclass._HEADING_MAX_WORDS
    HEADING_MATCH = charclass._HEADING_MATCH  # fuzz ratio of a heading to the printed one
    CLASS_FEATURES = charclass._CLASS_FEATURES  # "Class Features"
    LABEL_LINE = charclass._LABEL_LINE  # "Armor: Light armor"
    LABEL_MATCH = charclass._LABEL_MATCH
    NEXT_LABEL = charclass._NEXT_LABEL
    LABEL_WRAP = charclass._LABEL_WRAP
    SAME_COLUMN = charclass._SAME_COLUMN
    LABEL_FLUSH = charclass._LABEL_FLUSH
    CONTINUES = charclass._CONTINUES
    CONTINUED_ENDS = charclass._CONTINUED_ENDS
    HIT_DICE = charclass._HIT_DICE  # "Hit Dice"
    HIT_DICE_LINE = charclass._HIT_DICE_LINE
    HIT_DICE_MATCH = charclass._HIT_DICE_MATCH
    HIT_DICE_VALUE = charclass._HIT_DICE_VALUE
    DICE = charclass._DICE
    HIT_POINTS = charclass._HIT_POINTS  # "Hit Points at 1st Level"
    HIT_POINTS_PREFIX = charclass._HIT_POINTS_PREFIX
    HIT_POINTS_MATCH = charclass._HIT_POINTS_MATCH
    HIT_POINTS_BEFORE = charclass._HIT_POINTS_BEFORE
    PAGE_REACH = charclass._PAGE_REACH
    HEADING_PAGES = charclass._HEADING_PAGES
    CLASS_NAME_MAX_WORDS = charclass._CLASS_NAME_MAX_WORDS
    MIN_LETTERS = charclass._MIN_LETTERS
    HEADING_HEIGHT = charclass._HEADING_HEIGHT  # a chapter heading is this much taller than the median line
    GROUP_MAX_WORDS = charclass._GROUP_MAX_WORDS
    GROUP_MATCH = charclass._GROUP_MATCH
    PLURAL_END = charclass._PLURAL_END
    LIST_SPLIT = charclass._LIST_SPLIT
    NAME_MATCH = charclass._NAME_MATCH
    NONE = charclass._NONE
    ITEM_SPLIT = charclass._ITEM_SPLIT
    CHOOSE_FROM = charclass._CHOOSE_FROM
    CHOOSE_ANY = charclass._CHOOSE_ANY
    ARMOR_LABEL = charclass._ARMOR_LABEL
    WEAPONS_LABEL = charclass._WEAPONS_LABEL
    TOOLS_LABEL = charclass._TOOLS_LABEL
    SAVES_LABEL = charclass._SAVES_LABEL
    SKILLS_LABEL = charclass._SKILLS_LABEL
    PROFICIENCY_LABELS = charclass._PROFICIENCY_LABELS
    PROFICIENCY_REACH = charclass._PROFICIENCY_REACH
    MULTI_MINIMUM = charclass._MULTI_MINIMUM  # "Ability Score Minimum" of the multiclassing rules
    MULTI_REQUIREMENT = charclass._MULTI_REQUIREMENT
    MULTI_GAINED = charclass._MULTI_GAINED
    TOOL_WORDS = charclass._TOOL_WORDS
    FEATURES_HEADER = charclass._FEATURES_HEADER
    EMPTY_CELLS = charclass._EMPTY_CELLS
    GAIN_SUFFIXES = charclass._GAIN_SUFFIXES
    REPEATED = charclass._REPEATED
    MISREAD_MATCH = charclass._MISREAD_MATCH
    IMPROVEMENT = charclass._IMPROVEMENT
    ASI_NAME = charclass._ASI_NAME
    SECTION_MATCH = charclass._SECTION_MATCH
    SECTION_HEAD_MATCH = charclass._SECTION_HEAD_MATCH
    KICK_MAX_WORDS = charclass._KICK_MAX_WORDS
    KICK_HEIGHT = charclass._KICK_HEIGHT
    KICK_WINDOW = charclass._KICK_WINDOW
    KICK_END_MIN = charclass._KICK_END_MIN
    KICK_END_MAX = charclass._KICK_END_MAX
    CUE_HEADING_LINES = charclass._CUE_HEADING_LINES
    CUE_TEXT_LINES = charclass._CUE_TEXT_LINES
    SPELL_FEATURE_MATCH = charclass._SPELL_FEATURE_MATCH
    SPELL_CUE_LEVEL = charclass._SPELL_CUE_LEVEL
    LEVEL_HEADER = charclass._LEVEL_HEADER  # the level table's first header

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return [Block(s.start, s.end, s.L[s.start:s.end], {"span": s}) for s in charclass.find_classes(body, ctx)]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(charclass.read_class(block.meta["span"], ctx))]


class Subclass2014Layout(_Character2014Layout):
    entity_type = EntityType.SUBCLASS
    PREFIXES = subclass._PREFIXES  # "Path of the Zealot" -> "Zealot"
    CLASS_PREFIXES = subclass._CLASS_PREFIXES
    CLASS_SUFFIXES = subclass._CLASS_SUFFIXES
    NAMING = subclass._NAMING  # a class's subclass naming pattern
    NOT_SUBCLASS = subclass._NOT_SUBCLASS
    FEATURES_TABLE = subclass._FEATURES_TABLE  # XGE: "Divine Soul Features" table caption
    TALLER = subclass._TALLER
    CUE_LINES = subclass._CUE_LINES
    LEVEL_CUE = subclass._LEVEL_CUE
    AT_LEVEL = subclass._AT_LEVEL  # DMG: "At 20th-level, the paladin can ..."
    TAGGED_CUE = subclass._TAGGED_CUE  # TCE: "3rd-level Alchemist feature"
    GROUP_HEIGHT = subclass._GROUP_HEIGHT  # a group heading is this much above the page's median line
    RANK = subclass._RANK
    CHAPTER_TITLE = subclass._CHAPTER_TITLE
    GROUP_MAX_WORDS = subclass._GROUP_MAX_WORDS
    PLURAL_MATCH = subclass._PLURAL_MATCH
    SINGLE_MATCH = subclass._SINGLE_MATCH
    PLURAL_END = subclass._PLURAL_END
    ELEVENTH = subclass._ELEVENTH
    HIT_DICE_LINE = subclass._HIT_DICE_LINE
    WRAPPED_COMMA = subclass._WRAPPED_COMMA
    CLASS_HEADING_HEIGHT = subclass._CLASS_HEADING_HEIGHT
    WRAP_MAX_WORDS = subclass._WRAP_MAX_WORDS
    SPLIT_LABEL = subclass._SPLIT_LABEL
    SAME_NAME = subclass._SAME_NAME
    CLASS_MATCH = subclass._CLASS_MATCH
    SUBJECT_CLASS_MATCH = subclass._SUBJECT_CLASS_MATCH
    BARE_CLASS_MATCH = subclass._BARE_CLASS_MATCH
    BARE_WORDS = subclass._BARE_WORDS
    REPAIR_CUES = subclass._REPAIR_CUES
    LABEL = subclass._LABEL  # "Cleric: Death Domain"
    SECTION_HEIGHT = subclass._SECTION_HEIGHT  # a heading this much above the median line ends an options section
    OPTIONS_FOR = subclass._OPTIONS_FOR  # "you have access to the options presented here"

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return [Block(s.start, s.end, s.L[s.start:s.end], {"span": s}) for s in subclass.find_subclasses(body, ctx)]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(subclass.read_subclass(block.meta["span"], ctx))]


register(Class2014Layout())
register(Subclass2014Layout())
