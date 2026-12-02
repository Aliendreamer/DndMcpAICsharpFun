"""2014 layouts of feats and backgrounds.

Each layout owns, as class attributes, the printed labels, patterns and thresholds that recognise its entries
(aliases of the module constants). `find` works out each entry's span (a feat from its heading to the next; a
background from its name heading to the end of its feature) and keeps the body in `Block.meta`; `read` turns one
span into a builder."""
from __future__ import annotations

from ..builder import EntityBuilder
from ..entity_types import EntityType
from ..model import Line
from ..parsers import ParseContext, background, feat
from ..systems import GameSystem
from . import Block, register


class Feat2014Layout:
    entity_type = EntityType.FEAT
    system = GameSystem.DND5E_2014
    MAX_SECTION = feat._MAX_SECTION  # lines a feats section may span
    MAX_SINGLE = feat._MAX_SINGLE  # lines a feat printed on its own may span
    ONE_REACH = feat._ONE_REACH
    TALL = feat._TALL  # a title this close to the section heading's height ends the section
    CHAPTER = feat._CHAPTER
    NAMED = feat._NAMED  # "Feat: Revenant Blade"
    PREREQ = feat._PREREQ  # the "Prerequisite:" line
    SECTION_WORD = feat._SECTION_WORD
    SECTION_MAX_WORDS = feat._SECTION_MAX_WORDS
    ONE_FEAT_WORD = feat._ONE_FEAT_WORD
    ONE_FEAT_MIN_WORDS = feat._ONE_FEAT_MIN_WORDS
    ONE_FEAT_MAX_WORDS = feat._ONE_FEAT_MAX_WORDS
    ABOUT_FEATS = feat._ABOUT_FEATS
    ABOUT_FEATS_PREFIX = feat._ABOUT_FEATS_PREFIX
    PROSE_WORD = feat._PROSE_WORD
    PROSE_MIN_WORDS = feat._PROSE_MIN_WORDS
    CAPTION_MIN_WORDS = feat._CAPTION_MIN_WORDS
    PREREQ_JOINER = feat._PREREQ_JOINER
    PREREQ_SHORT_WORDS = feat._PREREQ_SHORT_WORDS
    ABILITY_CLAUSE = feat._ABILITY_CLAUSE
    SPELLCASTING_2020 = feat._SPELLCASTING_2020
    SPLIT = feat._SPLIT
    ARMOR = feat._ARMOR
    INCREASE = feat._INCREASE
    ANY_INCREASE = feat._ANY_INCREASE
    LEVEL_PREREQ = feat._LEVEL_PREREQ
    ARMOR_PREREQ = feat._ARMOR_PREREQ
    WEAPON_PREREQ = feat._WEAPON_PREREQ
    SPELLCASTING_PREREQ = feat._SPELLCASTING_PREREQ
    SPELLCASTING_FEATURE_PREREQ = feat._SPELLCASTING_FEATURE_PREREQ
    FEAT_PREREQ = feat._FEAT_PREREQ
    BACKGROUND_PREREQ = feat._BACKGROUND_PREREQ
    SMALL_RACE = feat._SMALL_RACE
    EITHER = feat._EITHER
    AND_GROUP_SPLIT = feat._AND_GROUP_SPLIT
    OR_SPLIT = feat._OR_SPLIT
    LIST_KEYS = feat._PROSE_JOIN_KEYS

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return [Block(h, end, body[h:end], {"L": body, "name": name}) for h, end, name in feat._feat_spans(body)]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        m = block.meta
        return [EntityBuilder.of(feat.read_feat(m["L"], block.start, block.end, m["name"]))]


class Background2014Layout:
    entity_type = EntityType.BACKGROUND
    system = GameSystem.DND5E_2014
    LABELS = background._LABELS  # squashed printed label -> its canonical label
    LABEL = background._LABEL  # a "Label: text" line
    SKILL_LABEL = background._SKILL_LABEL  # anchors a background
    TOOL_LABEL = background._TOOL_LABEL
    LANGUAGE_LABEL = background._LANGUAGE_LABEL
    MIN_LABELS = background._MIN_LABELS
    AS = background._AS
    FEATURE = background._FEATURE  # "Feature: Shelter of the Faithful"
    FEATURE_PREFIX = background._FEATURE_PREFIX
    NAME_PREFIX = background._NAME_PREFIX
    NAME_REACH = background._NAME_REACH
    FEATURE_REACH = background._FEATURE_REACH
    FEATURE_LINES = background._FEATURE_LINES
    HEAD_TWIN_TOLERANCE = background._HEAD_TWIN_TOLERANCE
    JOINER = background._JOINER
    NUMBERS = background._NUMBERS
    SPLIT = background._SPLIT
    ANY_SKILLS = background._ANY_SKILLS
    CHOOSE_SKILLS = background._CHOOSE_SKILLS
    ANY_TOOL = background._ANY_TOOL
    ANY_TOOL_PHRASE = background._ANY_TOOL_PHRASE
    ANY_TOOL_BARE = background._ANY_TOOL_BARE
    TOOL_CHOICE = background._TOOL_CHOICE
    TOOLS = background._TOOLS
    LANGUAGES = background._LANGUAGES
    SETTING_LANGUAGES = background._SETTING_LANGUAGES
    CHOOSE_LANGUAGE = background._CHOOSE_LANGUAGE
    LANGUAGE_NAME = background._LANGUAGE_NAME
    ANY_LANGUAGE = background._ANY_LANGUAGE
    AND = background._AND

    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]:
        return [Block(f["start"], f["end"], body[f["start"]:f["end"]], {"L": body, "found": f})
                for f in background.find_backgrounds(body)]

    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]:
        m = block.meta
        return [EntityBuilder.of(background.read_background(m["L"], m["found"]))]


register(Feat2014Layout())
register(Background2014Layout())
