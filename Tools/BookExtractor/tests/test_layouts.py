import pytest

from bookextractor import assemble  # noqa: F401  (registers every type's layout)
from bookextractor import layouts
from bookextractor.builder import EntityBuilder
from bookextractor.entity_types import EntityType
from bookextractor.layouts import Block, layout_for, parse_with, register
from bookextractor.parsers import ParseContext
from bookextractor.systems import GameSystem


class Stub:
    def __init__(self, t, system):
        self.entity_type, self.system = t, system

    def find(self, body, ctx):
        return [Block(0, len(body), body)]

    def read(self, block, ctx):
        return [EntityBuilder(self.entity_type).named("S")]


@pytest.fixture(autouse=True)
def fresh_registry():
    saved = dict(layouts.LAYOUTS)
    yield
    layouts.LAYOUTS.clear()
    layouts.LAYOUTS.update(saved)


def test_exact_layout_wins():
    stub = register(Stub(EntityType.SPELL, GameSystem.DND5E_2024))
    assert layout_for(EntityType.SPELL, GameSystem.DND5E_2024) is stub
    assert layout_for(EntityType.SPELL, GameSystem.DND5E_2014) is not stub


def test_fallback_to_2014():
    assert layout_for(EntityType.BACKGROUND, GameSystem.DND5E_2024).system is GameSystem.DND5E_2014


def test_unregistered_type_raises():
    layouts.LAYOUTS.clear()
    with pytest.raises(KeyError):
        layout_for(EntityType.SPELL, GameSystem.DND5E_2014)


TYPES_2024_ONLY = (EntityType.BASTION_FACILITY,)  # printed only in the 2024 books: no 2014 layout


def test_every_type_registered_for_2014():
    for t in EntityType:
        if t in TYPES_2024_ONLY:
            continue
        assert layout_for(t, GameSystem.DND5E_2014).entity_type is t


def test_parse_with_builds_every_block_entry():
    ctx = ParseContext(slug="x", source="PHB", pages={})
    out = parse_with(Stub(EntityType.ITEM, GameSystem.DND5E_2014), [], ctx)
    assert [p.name for p in out] == ["S"]


def test_every_2014_layout_is_a_real_layout_module():
    for t in EntityType:
        if t in TYPES_2024_ONLY:
            continue
        assert type(layout_for(t, GameSystem.DND5E_2014)).__module__.startswith("bookextractor.layouts.")
    assert not hasattr(layouts, "FunctionLayout")


def test_parse_with_rejects_an_incomplete_entry_and_goes_on():
    class Two(Stub):
        def read(self, block, ctx):
            return [EntityBuilder(EntityType.TRAP).named("Whole").field("entries", ["x"]),
                    EntityBuilder(EntityType.TRAP).named("Hollow")]

    ctx = ParseContext(slug="x", source="PHB", pages={})
    out = parse_with(Two(EntityType.TRAP, GameSystem.DND5E_2014), [], ctx)
    assert [p.name for p in out] == ["Whole"]
    assert ctx.cache["rejected"] == [(EntityType.TRAP, "Hollow", ["entries"])]


def test_report_lists_rejected_only_when_there_are_some():
    from bookextractor.report import build_report
    assert "rejected" not in build_report("b", 1, 1, 1, [])
    r = build_report("b", 1, 1, 1, [], [(EntityType.TRAP, "Hollow", ["entries"])])
    assert r["rejected"] == [{"type": "Trap", "name": "Hollow", "missing": ["entries"]}]


def test_2024_layouts_import_no_private_2014_names():
    import re
    from pathlib import Path
    dotted = re.compile(r"\b(spell|race|feat|charclass|charcommon|subclass|monster|background|equipment|gear)\._[A-Za-z]")
    imported = re.compile(r"from \.\.parsers\.\w+ import [^\n]*\b_[A-Za-z]")
    bad = []
    # parsers/world.py reads the 2024 stat block's heads: it holds no private 2014 name either
    for f in [*sorted(Path(layouts.__file__).parent.glob("*2024.py")), Path(layouts.__file__).parents[1] / "parsers" / "world.py"]:
        src = f.read_text()
        bad += [f"{f.name}: {m.group(0)}" for m in dotted.finditer(src)]
        bad += [f"{f.name}: {m.group(0)}" for m in imported.finditer(src)]
    assert not bad, bad
