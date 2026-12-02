"""2014 layout of spells (the Player's Handbook layout).

The layout owns, as class attributes, the printed labels, patterns and thresholds that recognise a spell (aliases of
the module constants). `find` works out each spell's span (level line to the next spell) and the page's median line
height; `read` turns one span into a builder."""
from __future__ import annotations

import statistics

from ..builder import EntityBuilder
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, spell
from ..systems import GameSystem
from . import Block, register


class Spell2014Layout:
    entity_type = EntityType.SPELL
    system = GameSystem.DND5E_2014
    SCHOOLS = spell.SCHOOLS  # printed school -> its letter code
    LABELS = spell.LABELS  # the four labelled lines below a level line
    CASTING_TIME = spell.CASTING_TIME  # anchors a level line as a spell's
    WINDOW = spell._WINDOW  # lines a labelled value may wrap over
    LEVEL = spell._LEVEL  # "3rd-level evocation"
    CANTRIP = spell._CANTRIP  # "Evocation cantrip"
    TIME = spell._TIME
    TIME_UNITS = spell._TIME_UNITS
    PAGE_FURNITURE = spell._PAGE_FURNITURE  # running heads, dropped before finding
    HIGHER = spell._HIGHER  # "At Higher Levels."
    NAME_LABEL = spell._LABEL  # "Spell: Chaos Bolt" sidebar label
    ORDINAL = spell._ORD
    ATTRIBUTION = spell._ATTRIBUTION  # a pull-quote's "-Fizban" line
    STAT_ANCHOR = spell.STAT_ANCHOR
    START_LABEL_WINDOW = spell.START_LABEL_WINDOW
    MAX_BLOCK_LINES = spell.MAX_BLOCK_LINES
    FIRST_LABEL_SLACK = spell.FIRST_LABEL_SLACK
    SCHOOL_CUTOFF = spell.SCHOOL_CUTOFF
    RITUAL_CUTOFF = spell.RITUAL_CUTOFF
    STAT_SECTION_CUTOFF = spell.STAT_SECTION_CUTOFF
    STAT_SECTION_MAX_WORDS = spell.STAT_SECTION_MAX_WORDS
    STAT_SIZE_WINDOW = spell.STAT_SIZE_WINDOW
    STAT_ANCHOR_WINDOW = spell.STAT_ANCHOR_WINDOW
    TALL_LINE_FACTOR = spell.TALL_LINE_FACTOR
    OVERSIZE_FACTOR = spell.OVERSIZE_FACTOR
    QUOTE_END_FACTOR = spell.QUOTE_END_FACTOR
    SHORT_HEADING_MAX_WORDS = spell.SHORT_HEADING_MAX_WORDS
    QUOTE_MIN_WORDS = spell.QUOTE_MIN_WORDS
    QUOTE_MAX_LINES = spell.QUOTE_MAX_LINES
    ART_MAX_CHARS = spell.ART_MAX_CHARS
    RANGE_WORDS = spell.RANGE_WORDS
    RANGE_SHAPES = spell.RANGE_SHAPES
    HIGHER_MARK = spell._HIGHER_MARK
    STAT_END_GAP_FACTOR = spell.STAT_END_GAP_FACTOR

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        L = [l for l in body if not self.PAGE_FURNITURE.match(l.text)]
        if not L:
            return []
        med = statistics.median(l.height for l in L) or 1.0
        st = spell._starts(L)
        blocks: list[Block] = []
        for k, i in enumerate(st):
            end = st[k + 1] - 1 if k + 1 < len(st) else min(len(L), i + self.MAX_BLOCK_LINES)
            # `meta["L"]` is the one filtered line list every block shares: `read` only reads it, never mutates it
            blocks.append(Block(i, end, L[i:end], {"L": L, "med": med}))
        return blocks

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        m = block.meta
        return [EntityBuilder.of(spell.read_spell(m["L"], m["med"], block.start, block.end))]


register(Spell2014Layout())
