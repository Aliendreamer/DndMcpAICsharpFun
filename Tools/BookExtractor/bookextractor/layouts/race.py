"""2014 layouts of races and subraces.

Races and subraces come out of one scan of the book (a race's section holds its subraces, and a subrace printed
elsewhere is told from a race by its heading and traits), so both layouts share `race.find_races`, computed once per
extraction in `ctx.cache`, and each keeps its own type's entries. Like the other interleaved layouts, `find` puts each
entry's whole result in `Block.meta["parsed"]` and `read` turns it into a builder (output identity outranks a purer
split). The printed labels, patterns and thresholds that recognise the entries are class attributes (aliases of the
module constants)."""
from __future__ import annotations

from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, Parsed, race
from . import register
from .simple import _Interleaved2014Layout


class _Race2014Layout(_Interleaved2014Layout):
    TRAIT = race._TRAIT  # "Size. Your size is Medium."
    TRAITS_HEADING = race._TRAITS_HEADING  # "<Name> (Racial|Subrace) Traits"
    TRAITS_MAX_WORDS = race._TRAITS_MAX_WORDS
    RACIAL_WORD = race._RACIAL_WORD
    LABEL_MAX_WORDS = race._LABEL_MAX_WORDS
    LABEL_MATCH = race._LABEL_MATCH  # fuzz ratio of a trait label to the printed one
    SIZE_LABEL = race._SIZE_LABEL
    SPEED_LABEL = race._SPEED_LABEL
    ASI_LABEL = race._ASI_LABEL
    ASI_NAME = race._ASI_NAME
    ANCHOR_REACH = race._ANCHOR_REACH  # an unnamed race's Size or Speed trait follows its Ability Score Increase
    FIRST_TRAIT = race._FIRST_TRAIT  # the first trait follows the Traits heading this closely
    SUB_REACH = race._SUB_REACH  # a subrace's Ability Score Increase follows its heading this closely
    LOOKAHEAD = race._LOOKAHEAD  # a heading inside a trait run has a trait after it this closely
    SUB_WINDOW = race._SUB_WINDOW  # lines after a race's traits searched for its subraces
    CHAPTER = race._CHAPTER  # a heading this much taller than the Traits heading ends the race
    FOOTER = race._FOOTER  # a line this much below its page's median height is a running header or footer
    HANGING_INDENT = race._HANGING_INDENT  # TCE Custom Lineage hanging indents
    HANGING_REACH = race._HANGING_REACH
    HANGING_GAP = race._HANGING_GAP
    HANGING_FLUSH = race._HANGING_FLUSH
    RULE_HEADING = race._RULE_HEADING  # the MPMM book-wide "Ability Score Increases" rule
    RULE_LINES = race._RULE_LINES
    CHOSEN = race._CHOSEN
    BY_SUBRACE = race._BY_SUBRACE
    VARIANT_KEEPS_ASI = race.VARIANT_KEEPS_ASI
    REPLACES = race._REPLACES  # "This trait replaces the Infernal Legacy trait."
    SECTION = race._SECTION  # a race's section heading ("DWARVES") is this much taller than a subrace heading
    SECTION_CLOSE = race._SECTION_CLOSE
    ENCLOSE = race._ENCLOSE  # a "<Race> Subraces" heading encloses the headings under it
    ENCLOSE_REACH = race._ENCLOSE_REACH
    PROSE_REACH = race._PROSE_REACH  # lines before a subrace heading searched for "an elf subrace: the eladrin"
    EXAMPLE_RACE = race._EXAMPLE_RACE  # DMG "Example Race: Aasimar"
    ART_CREDIT = race._ART_CREDIT
    CORE_RACES = race.CORE_RACES
    CORE_SOURCE = race._CORE_SOURCE
    SUBRACES_WORD = race._SUBRACES_WORD
    SUBRACES_HEADING = race._SUBRACES_HEADING  # "Elf Subraces"
    VARIANTS_HEADING = race._VARIANTS_HEADING  # "Tiefling Variants"
    VARIANT_TITLE = race._VARIANT_TITLE
    VARIANT_LINE = race._VARIANT_LINE
    RACE_JOIN = race._RACE_JOIN  # "Half-Orc Or Human"
    SUBRACE_PROSE = race._SUBRACE_PROSE
    PROSE_MATCH = race._PROSE_MATCH
    PLURALS = race._PLURALS
    PLURAL_F = race._PLURAL_F
    PLURAL_VES = race._PLURAL_VES
    REPLACED_MATCH = race._REPLACED_MATCH
    ABILITY_MATCH = race._ABILITY_MATCH
    IN_CREASES = race._IN_CREASES
    ALL_ABILITIES = race._ALL_ABILITIES
    FIXED_INCREASE = race._FIXED_INCREASE
    CHOSEN_INCREASE = race._CHOSEN_INCREASE
    ANY_INCREASE = race._ANY_INCREASE
    ANY_INCREASE_WRAPPED = race._ANY_INCREASE_WRAPPED
    SIZE_CLAUSE = race._SIZE_CLAUSE
    SIZE_MATCH = race._SIZE_MATCH
    WALK_SPEED = race._WALK_SPEED
    SPEED_IS = race._SPEED_IS
    SENTENCE_SPLIT = race._SENTENCE_SPLIT
    CONDITIONAL = race._CONDITIONAL
    OPTIONS = race._OPTIONS
    MODES = race._MODES
    MODE_EQUAL = race._MODE_EQUAL
    MODE_FEET = race._MODE_FEET
    DARKVISION_LABEL = race._DARKVISION_LABEL
    DARKVISION_RANGE = race._DARKVISION_RANGE
    NUMBER_WORDS = race._NUMBER_WORDS
    NPC_TITLE = race._NPC_TITLE  # the DMG "NPC Features" table
    NPC_RACE_HEAD = race._NPC_RACE_HEAD
    NPC_ABILITY_HEAD = race._NPC_ABILITY_HEAD
    NPC_FEATURES_HEAD = race._NPC_FEATURES_HEAD
    NPC_NONE = race._NPC_NONE
    NPC_FOOTNOTE = race._NPC_FOOTNOTE
    NPC_COLUMN_TOLERANCE = race._NPC_COLUMN_TOLERANCE
    NPC_MOD = race._NPC_MOD
    NPC_SPEED = race._NPC_SPEED
    NPC_MODE = race._NPC_MODE
    NPC_SIZE = race._NPC_SIZE
    NPC_DARKVISION = race._NPC_DARKVISION


class Race2014Layout(_Race2014Layout):
    entity_type = EntityType.RACE

    @staticmethod
    def _entries(body: list[Line], ctx: ParseContext) -> list[Parsed]:
        return [p for p in race.find_races(body, ctx) if p.type == EntityType.RACE]


class Subrace2014Layout(_Race2014Layout):
    entity_type = EntityType.SUBRACE

    @staticmethod
    def _entries(body: list[Line], ctx: ParseContext) -> list[Parsed]:
        return [p for p in race.find_races(body, ctx) if p.type == EntityType.SUBRACE]


register(Race2014Layout())
register(Subrace2014Layout())
