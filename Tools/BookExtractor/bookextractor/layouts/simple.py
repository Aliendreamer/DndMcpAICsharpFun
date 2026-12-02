"""2014 layouts of the simple family: magic items, traps, gods, vehicles, objects, diseases and poisons, conditions.

Each layout owns, as class attributes, the printed labels, header patterns and thresholds that recognise its
entries (aliases of the module constants when a `*_checks` function shares them).

The magic item layout splits finding (each item's span, with the page's median line height and art captions in
`Block.meta`) from reading (one span into one builder). The others still find and read in one interleaved pass (their
entries come from tables, sections and prose together), so their `find` computes each entry's whole result into
`Block.meta["parsed"]` and `read` turns it into a builder (output identity outranks a purer split)."""
from __future__ import annotations

import statistics
from collections.abc import Callable

from ..builder import EntityBuilder
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, Parsed
from ..parsers import god, hazard_rules, item, trap, vehicle_object
from ..systems import GameSystem
from . import Block, register
from .sections import SectionConstants


class MagicItem2014Layout:
    entity_type = EntityType.MAGIC_ITEM
    system = GameSystem.DND5E_2014
    CATEGORIES = item.CATEGORIES  # the printed item categories opening a type line
    TYPE_LINE = item._TYPE_START  # a type line: category, subtype, then a rarity
    FURNITURE = item._FURNITURE  # running heads and page numbers, dropped before finding
    ROW_NUMBER = item._ROW_NUMBER  # a table row's number or range: the line above a type line is no name then
    MAX_NAME_NEIGHBOUR_WORDS = item.MAX_NAME_NEIGHBOUR_WORDS
    LOOKAHEAD = 250  # the last item's body is read for at most this many lines past its type line

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        L = [l for l in body if not self.FURNITURE.match(l.text)]
        if not L:
            return []
        med = statistics.median(l.height for l in L) or 1.0
        caps = item._captions(L, med)
        st = [s for s in item._starts(L) if s[0] not in caps and s[1] not in caps]
        blocks: list[Block] = []
        for k, (ns, ti, nxt) in enumerate(st):
            end = st[k + 1][0] if k + 1 < len(st) else min(len(L), nxt + self.LOOKAHEAD)
            blocks.append(Block(ns, end, L[ns:end], {"L": L, "med": med, "caps": caps, "ti": ti, "nxt": nxt}))
        return blocks

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        m = block.meta
        p = item._parse_item(m["L"], m["med"], m["caps"], block.start, m["ti"], m["nxt"], block.end)
        p.checks = item.item_checks(p)
        return [EntityBuilder.of(p)]


class _Interleaved2014Layout:
    """Finds and reads in one pass: one block per entry, its parsed result in `Block.meta["parsed"]`. A block's
    `start`/`end` are the entry's ordinal in the run (`i`, `i + 1`), not offsets into the body: an entry's lines
    can come from page tables and rebuilt lines, which have no place in the body."""
    entity_type: EntityType
    system = GameSystem.DND5E_2014
    _entries: Callable[[list[Line], ParseContext], list[Parsed]]

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return [Block(i, i + 1, p.lines, {"parsed": p}) for i, p in enumerate(self._entries(body, ctx))]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(block.meta["parsed"])]


class Trap2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.TRAP
    _entries = staticmethod(trap.read_traps)
    MECHANICAL = trap._MECH  # "Mechanical trap" / "Magic trap" under a DMG sample trap's name
    LEVELLED = trap._LEVELLED  # "Simple trap (level 1-4, dangerous threat)"
    HAUNT = trap._HAUNT  # "Haunt Bonus +4"
    HAZARD_SECTION = trap._SECTION  # a heading naming a section of hazards
    HAZARD_SECTION_CODE = trap._SECTION_CODE
    WEATHER_CODE = trap.WEATHER_CODE
    STORM_CODE = trap.STORM_CODE
    ABOUT_HAZARDS = trap._META  # a heading about hazards or traps themselves, not one of them
    CHAPTER = trap._CHAPTER
    LEAD = trap._LEAD  # "Name. text" lead-in paragraph of a hazard
    HEAD_WIDTH = trap._HEAD_WIDTH
    PROSE_LOWER_WORDS = trap.PROSE_LOWER_WORDS


class God2014Layout(_Interleaved2014Layout, SectionConstants):
    entity_type = EntityType.GOD
    _entries = staticmethod(god.read_gods)
    SYMBOL_HEADS = god._SYMBOL_HEADS  # deity-table header cells
    DOMAIN_HEADS = god._DOMAIN_HEADS
    MIDDLE_HEADS = god._MIDDLE_HEADS
    PLAIN_FIRST = god._PLAIN_FIRST  # a first header naming the column, not a group of gods
    HEAD_MATCH = god._HEAD_MATCH  # fuzz ratio a header cell needs to match a printed header
    MERGED_HEADS = god._MERGED
    EPITHET = god._EPITHET
    RANKS = god._RANKS
    DOMAINS = god.DOMAINS
    DISPLAY = god._DISPLAY
    SIBLING_FACTOR = god._SIBLING_FACTOR
    GROUP_OF_GODS = god._GROUP_OF_GODS  # a heading naming a group of gods ("The Dwarven Deities")
    NO_CLERICS = god._NO_CLERICS  # a domains cell reading "No clerics"
    ALIGNMENTS = god._ALIGNMENTS  # the alignment codes a table's alignment cell holds
    DISPLAY_MIN = god._DISPLAY_MIN  # lines a section needs for its median to tell display text from body text


class VehicleMount2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.VEHICLE_MOUNT
    _entries = staticmethod(vehicle_object.read_vehicles)
    SHIP_COLUMNS = vehicle_object._SHIP_COLUMNS  # ship table columns
    SHIP_STATS_LEAD = vehicle_object._SHIP_STATS_LEAD  # first line under a stat-line ship's heading
    SHIP_LINE = vehicle_object._SHIP_LINE
    CREW = vehicle_object._CREW
    PACE = vehicle_object._PACE
    PASSENGERS = vehicle_object._PASSENGERS
    VEHICLE_STAT = vehicle_object.VEHICLE_STAT  # a stat block with this line is a vehicle
    FIRST_STAT = vehicle_object.FIRST_STAT
    STATS_LEAD = vehicle_object._STATS_LEAD
    PROSE_MIN_LINES = vehicle_object.PROSE_VEHICLE_MIN_LINES
    PROSE_MAX_LINES = vehicle_object.PROSE_VEHICLE_MAX_LINES


class Object2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.OBJECT
    _entries = staticmethod(vehicle_object.read_objects)
    OBJECT_LINE = vehicle_object._OBJECT_LINE  # "Large object" under an object's name
    STATS_LEAD = vehicle_object._STATS_LEAD
    STAT_FIELDS = vehicle_object._STAT_FIELDS
    FIRST_STAT = vehicle_object.FIRST_STAT
    VEHICLE_STAT = vehicle_object.VEHICLE_STAT  # a stat block with this line is no object


class DiseasePoison2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.DISEASE_POISON
    _entries = staticmethod(hazard_rules.read_diseases_poisons)
    POISON_HEADERS = hazard_rules.POISON_HEADERS  # a poison table's header cells
    POISON_LABEL = hazard_rules._POISON_LABEL
    POISON_TYPES = hazard_rules.POISON_TYPES
    DISEASE_WORD = hazard_rules._DISEASE_WORD
    OFFER = hazard_rules._OFFER  # intro text offering diseases "described below"
    LEAD = hazard_rules._LEAD
    EVIDENCE = hazard_rules._EVIDENCE
    OTHER_TYPE = hazard_rules._OTHER_TYPE  # a poison or potion row: DiseasePoison and MagicItem rows


class Condition2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.CONDITION
    _entries = staticmethod(hazard_rules.read_conditions)
    CONDITIONS = hazard_rules.CONDITIONS
    APPENDIX = hazard_rules._APPENDIX  # "Appendix A: Conditions"
    SECTION_END = hazard_rules._SECTION_END  # the next appendix or chapter title
    TITLE_HEIGHT = hazard_rules._TITLE
    TITLE_WORDS_HEIGHT = hazard_rules.TITLE_WORDS_HEIGHT
    MAX_HEAD_WORDS = hazard_rules.MAX_HEAD_WORDS
    SIMILAR_CONDITION = hazard_rules.SIMILAR_CONDITION


for _layout in (MagicItem2014Layout, Trap2014Layout, God2014Layout, VehicleMount2014Layout, Object2014Layout,
                DiseasePoison2014Layout, Condition2014Layout):
    register(_layout())
