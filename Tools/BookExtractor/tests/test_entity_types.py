import ast
from pathlib import Path

from bookextractor.assemble import ALL_TYPES
from bookextractor.entity_types import EntityType

PKG = Path(__file__).resolve().parent.parent / "bookextractor"

# (file under bookextractor/, string, text of the source line): a string equal to a type name that is printed book
# text (a table header or label), not an entity type
PRINTED_TEXT = [
    ("parsers/charclass.py", "Armor", 'for label in ("Armor"'),  # the "Armor" proficiency label of a class table
    ("parsers/charclass.py", "Armor", '"Armor" in vals'),  # the same label looked up in the parsed values
    ("parsers/equipment.py", "Armor", "ARMOR_HEADERS = "),  # a column header
    ("parsers/equipment.py", "Armor", "_FIRST_HEADERS"),  # a column header
    ("parsers/gear.py", "Item", '(["Item", "Cost"'),  # a column header
    ("parsers/god.py", "God", "_PLAIN_FIRST"),  # the printed first-column header of a deity table
    ("parsers/hazard_rules.py", "Item", "POISON_HEADERS"),  # a column header
    ("parsers/item.py", "Armor", "CATEGORIES"),  # a magic item category as printed
    ("parsers/item.py", "Weapon", "CATEGORIES"),  # a magic item category as printed
]


def test_all_types_order_unchanged():
    assert [str(t) for t in ALL_TYPES] == [
        "Monster", "Spell", "MagicItem", "Class", "Subclass", "Race", "Subrace", "Feat", "Background", "Weapon",
        "Armor", "Item", "VehicleMount", "Object", "Trap", "DiseasePoison", "Condition", "God", "Rule", "Plane",
        "Faction", "Location", "Lore"]
    assert all(isinstance(t, EntityType) for t in ALL_TYPES)


def test_no_type_literals():
    values = {t.value for t in EntityType}
    found = []
    for path in sorted(PKG.rglob("*.py")):
        rel = path.relative_to(PKG).as_posix()
        if rel == "entity_types.py":
            continue
        src = path.read_text(encoding="utf-8")
        lines = src.split("\n")
        for n in ast.walk(ast.parse(src)):
            if isinstance(n, ast.Constant) and isinstance(n.value, str) and n.value in values:
                text = lines[n.lineno - 1]
                if any(rel == f and n.value == v and frag in text for f, v, frag in PRINTED_TEXT):
                    continue
                found.append(f"{rel}:{n.lineno}: {n.value!r}")
    assert not found, "type names must be EntityType members:\n" + "\n".join(found)
