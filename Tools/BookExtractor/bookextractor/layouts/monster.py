"""2014 layout of monsters (the Monster Manual stat block).

`find` anchors each stat block on its Armor Class line and works out its span (size line to the next block's name) and
name line; `read` turns one span into a monster, or one per colour a Challenge line lists. The printed labels,
patterns and thresholds that recognise a stat block are class attributes (aliases of the module constants)."""
from __future__ import annotations

from ..builder import EntityBuilder
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, monster
from ..systems import GameSystem
from . import Block, register


class Monster2014Layout:
    entity_type = EntityType.MONSTER
    system = GameSystem.DND5E_2014
    AC_LABEL = monster.AC_LABEL  # the line that anchors a stat block
    HP_LABEL = monster.HP_LABEL
    SPEED_LABEL = monster.SPEED_LABEL
    SAVES_LABEL = monster.SAVES_LABEL
    SKILLS_LABEL = monster.SKILLS_LABEL
    VULNERABLE_LABEL = monster.VULNERABLE_LABEL
    RESIST_LABEL = monster.RESIST_LABEL
    IMMUNE_LABEL = monster.IMMUNE_LABEL
    CONDITION_IMMUNE_LABEL = monster.CONDITION_IMMUNE_LABEL
    SENSES_LABEL = monster.SENSES_LABEL
    LANGUAGES_LABEL = monster.LANGUAGES_LABEL
    CHALLENGE_LABEL = monster.CHALLENGE_LABEL
    FIELDS = monster.FIELDS  # the header labels, in printed order
    SECTIONS = monster.SECTIONS  # "Legendary Actions" -> its body section
    TRAIT_SECTION = monster.TRAIT_SECTION
    LEGENDARY_SECTION = monster.LEGENDARY_SECTION
    LAIR_SECTION = monster.LAIR_SECTION
    BODY_SECTIONS = monster.BODY_SECTIONS
    SIZES = monster.SIZES
    SIZE_CODE = monster.SIZE_CODE
    CREATURE_TYPES = monster.CREATURE_TYPES
    ALIGN = monster.ALIGN  # a size line names an alignment
    ABILITIES = monster.ABILITIES
    ABILITY_HEADER = monster._HEADER  # "STR DEX CON INT WIS CHA"
    PAIR = monster._PAIR  # "13 (+1)"
    GARBLED = monster._GARBLED
    ABILITY_TOKEN = monster._ABILITY_TOKEN
    ENTRY = monster._ENTRY  # "Multiattack. " opens a trait or action
    SMALL = monster._SMALL
    SMALL_WORDS = monster._SMALL_WORDS
    SIZE_WORD = monster._SIZE_WORD
    BARE_SIZE_LINE = monster._BARE_SIZE_LINE  # "Large or Huge Undead"
    GLUED_SIZE = monster._GLUED_SIZE
    GLUED_TYPE = monster._GLUED_TYPE
    ALIGN_WORDS = monster._ALIGN_WORDS
    ALIGN_SEP = monster._ALIGN_SEP
    LEAD_IN = monster._LEAD_IN
    ATTACK = monster._ATTACK
    CHAPTER_FOOT = monster._CHAPTER_FOOT
    CHAPTER_HEAD = monster._CHAPTER_HEAD
    BAR_HEAD = monster._BAR_HEAD
    LABEL_MATCH = monster._LABEL_MATCH
    SIZE_MATCH = monster._SIZE_MATCH
    BARE_TYPE_MATCH = monster._BARE_TYPE_MATCH
    HEADER_STRIP = monster._HEADER_STRIP
    HEADER_MATCH = monster._HEADER_MATCH
    CAPS_RUN = monster._CAPS_RUN
    CAPS_MIN_LEN = monster._CAPS_MIN_LEN
    DIGIT = monster._DIGIT
    START_GAP = monster._START_GAP
    SIZE_LINE_BEFORE = monster._SIZE_LINE_BEFORE
    TOUCH_GAP_MIN = monster._TOUCH_GAP_MIN
    TOUCH_GAP_MAX = monster._TOUCH_GAP_MAX
    TOUCH_TALLER = monster._TOUCH_TALLER
    NAME_REL = monster._NAME_REL  # a name is this much taller than the page's median line
    NAME_SCAN = monster._NAME_SCAN
    NAME_GAP_MAX = monster._NAME_GAP_MAX
    NAME_FALLBACK = monster._NAME_FALLBACK
    HEADING_MAX_WORDS = monster._HEADING_MAX_WORDS
    CONT_LINES = monster._CONT_LINES
    CONT_HEIGHT = monster._CONT_HEIGHT
    CONT_GAP_MAX = monster._CONT_GAP_MAX
    HEADING_NO_END = monster._HEADING_NO_END
    SECTION_PAREN = monster._SECTION_PAREN
    SECTION_MAX_WORDS = monster._SECTION_MAX_WORDS
    SECTION_MATCH = monster._SECTION_MATCH
    PARA_GAP = monster._PARA_GAP
    SENTENCE_FINISH = monster._SENTENCE_FINISH
    PARA_CONT_MIN = monster._PARA_CONT_MIN
    PARA_CONT_MAX = monster._PARA_CONT_MAX
    LEAD_INDENT = monster._LEAD_INDENT
    NEXT_PAGE = monster._NEXT_PAGE
    FOOT_MAX_WORDS = monster._FOOT_MAX_WORDS
    FINISHED = monster._FINISHED
    THUMB_TAB = monster._THUMB_TAB
    FOOT_ROWS = monster._FOOT_ROWS
    FOOT_REL_MAX = monster._FOOT_REL_MAX
    PAGE_NUMBER = monster._PAGE_NUMBER
    FOOT_NUMBER = monster._FOOT_NUMBER
    TAB_GAP = monster._TAB_GAP
    EPIGRAPH_QUOTES = monster._EPIGRAPH_QUOTES
    MARGIN_GLYPH = monster._MARGIN_GLYPH
    NEXT_HEADING_MIN_WORDS = monster._NEXT_HEADING_MIN_WORDS
    HEADING_END_PUNCT = monster._HEADING_END_PUNCT
    NEXT_SIZE_LINES = monster._NEXT_SIZE_LINES
    BODY_HEADING_MAX_WORDS = monster._BODY_HEADING_MAX_WORDS
    HEADING_REL = monster._HEADING_REL
    AC_LINE = monster._AC_LINE
    NAME_SCRAP_LINES = monster._NAME_SCRAP_LINES
    NAME_REPEAT_MATCH = monster._NAME_REPEAT_MATCH
    CR_CONT = monster._CR_CONT
    CHALLENGE_LINES = monster._CHALLENGE_LINES
    CR_XP = monster._CR_XP
    CR_VALUE = monster._CR_VALUE
    VARIANT_SEGS = monster._VARIANT_SEGS
    VARIANT_SPLIT = monster._VARIANT_SPLIT
    PASSIVE = monster._PASSIVE
    SPEED_PART = monster._SPEED_PART
    HOVER = monster._HOVER
    CONDITIONAL_DAMAGE = monster._CONDITIONAL_DAMAGE
    UNALIGNED = monster._UNALIGNED
    ANY_ALIGNMENT = monster._ANY_ALIGNMENT
    ALIGN_CODES = monster._ALIGN_CODES
    AC_WITH = monster._AC_WITH
    DEFAULT_SPEED = monster._DEFAULT_SPEED
    DAMAGE_NOTE = monster._DAMAGE_NOTE
    OR_SIZE = monster._OR_SIZE
    SWARM = monster._SWARM

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        # `Block.start`, `end` and `lines` index the span's filtered line list `s.L`, not `body`
        return [Block(s.start, s.end, s.L[s.start:s.end], {"span": s}) for s in monster.find_monsters(body)]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(p) for p in monster.read_monster(block.meta["span"])]


register(Monster2014Layout())
