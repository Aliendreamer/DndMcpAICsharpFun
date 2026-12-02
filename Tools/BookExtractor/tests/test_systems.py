from bookextractor.assemble import SOURCE_BY_SLUG
from bookextractor.parsers import ParseContext
from bookextractor.systems import GameSystem, system_for


def test_2024_sources():
    assert {system_for(s) for s in ("XPHB", "XDMG", "XMM")} == {GameSystem.DND5E_2024}


def test_2014_source():
    assert system_for("PHB") is GameSystem.DND5E_2014


def test_unknown_source_is_2014():
    assert system_for(None) is system_for("HOMEBREW") is GameSystem.DND5E_2014


def test_2024_slugs_map_to_2024_sources():
    assert {SOURCE_BY_SLUG[s] for s in ("phb24", "dmg24", "mm24")} == {"XPHB", "XDMG", "XMM"}


def test_book_context_carries_the_real_system():
    from bookextractor.assemble import book_context
    ctx = book_context("phb24", {})
    assert (ctx.source, ctx.system) == ("XPHB", GameSystem.DND5E_2024)
    assert book_context("phb14", {}).system is GameSystem.DND5E_2014


def test_context_defaults_to_2014():
    assert ParseContext(slug="b", source="B", pages={}).system is GameSystem.DND5E_2014
