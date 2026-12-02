"""2014 layouts of the simple family: magic items, traps, gods, vehicles, objects, diseases and poisons, conditions.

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
from ..parsers.god import read_gods
from ..parsers.hazard_rules import read_conditions, read_diseases_poisons
from ..parsers.item import _FURNITURE, _captions, _parse_item, _starts, item_checks
from ..parsers.trap import read_traps
from ..parsers.vehicle_object import read_objects, read_vehicles
from ..systems import GameSystem
from . import Block, register


class MagicItem2014Layout:
    entity_type = EntityType.MAGIC_ITEM
    system = GameSystem.DND5E_2014
    LOOKAHEAD = 250  # the last item's body is read for at most this many lines past its type line

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        L = [l for l in body if not _FURNITURE.match(l.text)]
        if not L:
            return []
        med = statistics.median(l.height for l in L) or 1.0
        caps = _captions(L, med)
        st = [s for s in _starts(L) if s[0] not in caps and s[1] not in caps]
        blocks: list[Block] = []
        for k, (ns, ti, nxt) in enumerate(st):
            end = st[k + 1][0] if k + 1 < len(st) else min(len(L), nxt + self.LOOKAHEAD)
            blocks.append(Block(ns, end, L[ns:end], {"L": L, "med": med, "caps": caps, "ti": ti, "nxt": nxt}))
        return blocks

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        m = block.meta
        p = _parse_item(m["L"], m["med"], m["caps"], block.start, m["ti"], m["nxt"], block.end)
        p.checks = item_checks(p)
        return [EntityBuilder.of(p)]


class _Interleaved2014Layout:
    """Finds and reads in one pass: one block per entry, its parsed result in `Block.meta["parsed"]`."""
    entity_type: EntityType
    system = GameSystem.DND5E_2014
    _entries: Callable[[list[Line], ParseContext], list[Parsed]]

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return [Block(i, i + 1, p.lines, {"parsed": p}) for i, p in enumerate(type(self)._entries(body, ctx))]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(block.meta["parsed"])]


class Trap2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.TRAP
    _entries = staticmethod(read_traps)


class God2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.GOD
    _entries = staticmethod(read_gods)


class VehicleMount2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.VEHICLE_MOUNT
    _entries = staticmethod(read_vehicles)


class Object2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.OBJECT
    _entries = staticmethod(read_objects)


class DiseasePoison2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.DISEASE_POISON
    _entries = staticmethod(read_diseases_poisons)


class Condition2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.CONDITION
    _entries = staticmethod(read_conditions)


for _layout in (MagicItem2014Layout, Trap2014Layout, God2014Layout, VehicleMount2014Layout, Object2014Layout,
                DiseasePoison2014Layout, Condition2014Layout):
    register(_layout())
