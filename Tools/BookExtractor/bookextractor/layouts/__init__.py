"""Layout strategies: one per (entity type, game system). A layout finds an entity's blocks in a book body and reads
each block into entity builders; `layout_for` picks the layout, `parse_with` runs it."""
from __future__ import annotations

from collections.abc import Callable
from dataclasses import dataclass, field
from typing import Protocol

from ..builder import EntityBuilder, IncompleteEntity
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, Parsed
from ..systems import GameSystem


@dataclass
class Block:
    """One entry's span in the body, plus whatever `find` already worked out."""
    start: int
    end: int
    lines: list[Line]
    meta: dict = field(default_factory=dict)


class Layout(Protocol):
    entity_type: EntityType
    system: GameSystem

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]: ...

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        """A block may yield variants."""
        ...


LAYOUTS: dict[tuple[EntityType, GameSystem], Layout] = {}


def register(layout: Layout) -> Layout:
    LAYOUTS[(layout.entity_type, layout.system)] = layout
    return layout


def layout_for(t: EntityType, system: GameSystem) -> Layout:
    """The layout of the type in the system, else its 2014 layout; KeyError when neither is registered."""
    layout = LAYOUTS.get((t, system))
    if layout is None:
        layout = LAYOUTS[(t, GameSystem.DND5E_2014)]
    return layout


def parse_with(layout: Layout, body: list[Line], ctx: ParseContext) -> list[Parsed]:
    """Every entity the layout reads from the body. An entry missing a field its type requires is left out and
    recorded in `ctx.cache["rejected"]` as (type, name, sorted missing fields); the run goes on."""
    out: list[Parsed] = []
    for blk in layout.find(body, ctx):
        for b in layout.read(blk, ctx):
            try:
                out.append(b.build())
            except IncompleteEntity as e:
                ctx.cache.setdefault("rejected", []).append((e.entity_type, e.name, sorted(e.missing)))
    return out


def _register_families() -> None:
    """The one import point of the layout family modules: each registers its layouts when imported."""
    from . import charclass, equipment, feat, monster, race, simple, spell, world  # noqa: F401


def parse_as(t: EntityType, body: list[Line], ctx: ParseContext | None = None) -> list[Parsed]:
    """Every entity of the type in the body, through its layout; a blank 2014 context when none is given."""
    _register_families()
    if ctx is None:
        ctx = ParseContext(slug="", source="", pages={})
    return parse_with(layout_for(t, ctx.system), body, ctx)


class FunctionLayout:
    """Transitional: wraps a parse function that still finds and reads in one pass. The whole body is one block."""

    def __init__(self, entity_type: EntityType, system: GameSystem,
                 fn: Callable[[list[Line], ParseContext], list[Parsed]]) -> None:
        self.entity_type, self.system, self._fn = entity_type, system, fn

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return [Block(0, len(body), body)]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        return [EntityBuilder.of(p) for p in self._fn(block.lines, ctx)]
