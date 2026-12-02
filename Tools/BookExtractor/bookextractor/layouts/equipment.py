"""2014 layouts of the equipment family: weapons, armor, mundane items.

Each layout owns, as class attributes, the printed headers, labels and patterns that recognise its entries (aliases
of the module constants). Equipment entries come from page tables (`ctx.pages`) and prose in the body together, so
all three still find and read in one interleaved pass: `find` computes each entry's whole result into
`Block.meta["parsed"]` and `read` turns it into a builder (output identity outranks a purer split)."""
from __future__ import annotations

from ..entity_types import EntityType
from ..parsers import equipment, gear
from ..systems import GameSystem
from . import register
from .simple import _Interleaved2014Layout


class Weapon2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.WEAPON
    _entries = staticmethod(equipment.read_weapons)
    HEADERS = equipment.WEAPON_HEADERS  # a weapon table's header cells
    FIREARM_AGES = equipment.FIREARM_AGES  # a firearm table's first header is "<age> Item"
    FIREARMS_HEADING = equipment.FIREARMS_HEADING
    AMMUNITION_GROUP = equipment.AMMUNITION_GROUP  # rows under this sub-heading are items, not weapons
    FIRST_HEADERS = equipment._FIRST_HEADERS  # a table's first header cell
    WEAPON_GROUP = equipment._WEAPON_GROUP  # a sub-heading naming a weapon category
    PROSE_LEAD = equipment.PROSE_WEAPON_LEAD  # a weapon described in prose
    PROSE_WEAPON = equipment._PROSE_WEAPON
    PRICE_BRACKET = equipment._PRICE_BRACKET
    MONEY = equipment._MONEY


class Armor2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.ARMOR
    _entries = staticmethod(equipment.read_armor)
    HEADERS = equipment.ARMOR_HEADERS  # an armor table's header cells
    STAT_LINE = equipment._STAT  # "Cost: / AC: / Stealth: / Weight:" lines of armor printed outside a table
    ARMOR_KIND = equipment._ARMOR_KIND
    FIRST_HEADERS = equipment._FIRST_HEADERS
    ARMOR_GROUP = equipment._ARMOR_GROUP  # a sub-heading naming a kind of armor -> its type code
    SHIELD_GROUP = equipment.SHIELD_GROUP
    ANCHOR_STAT = equipment.ARMOR_ANCHOR_STAT
    REQUIRED_STAT = equipment.ARMOR_REQUIRED_STAT


class Item2014Layout(_Interleaved2014Layout):
    entity_type = EntityType.ITEM
    _entries = staticmethod(gear.read_items_mundane)
    TABLES = gear._TABLES  # (header cells, label column) of each item table, most specific first
    TITLES = gear._TITLES  # printed table title -> 5etools type code
    DRAWN_VEHICLES = gear._DRAWN
    GROUPS = gear._GROUPS  # a sub-heading naming a kind of gear -> its type code
    OTHER_TYPE = gear._OTHER_TYPE  # DiseasePoison and MagicItem rows
    PACK = gear._PACK
    GOODS = gear._GOODS
    RANGE_PRICE = gear._RANGE_PRICE
    COST_CELL = gear._COST_CELL
    TACK_TITLE = gear.TACK_TITLE
    PACK_INCLUDES = gear.PACK_INCLUDES
    CURRENCY_VALUE_HEAD = gear.CURRENCY_VALUE_HEAD
    CURRENCY_WORD = gear.CURRENCY_WORD
    FOOTNOTE_START = gear.FOOTNOTE_START
    FOOTNOTE_ONLY = gear._FOOTNOTE_ONLY
    CHAPTER_RUNNING_HEAD = gear.CHAPTER_RUNNING_HEAD
    CHAPTER = gear._CHAPTER
    TIER = gear._TIER  # "1,000 gp gemstones"
    STONE = gear._STONE
    LEAD = gear._LEAD
    COLON_LEAD = gear._COLON_LEAD
    METAL = gear._METAL
    WEIGHT_LEAD = gear._WEIGHT_LEAD
    PAGE_NUMBER = gear._PAGE_NUMBER
    GOODS_HEADERS = gear.GOODS_HEADERS


for _layout in (Weapon2014Layout, Armor2014Layout, Item2014Layout):
    register(_layout())
