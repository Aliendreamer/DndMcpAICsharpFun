"""The game a job is for, and for D&D the rules edition that a book's 5etools source key decides."""
from __future__ import annotations

from enum import StrEnum


class Game(StrEnum):
    DND = "dnd"
    COSMERE = "cosmere"


class DndEdition(StrEnum):
    DND5E_2014 = "dnd5e-2014"
    DND5E_2024 = "dnd5e-2024"


# 5etools source keys printed in the 2024 rules; every other source (unknown or none included) is 2014
SYSTEM_BY_SOURCE: dict[str, DndEdition] = {
    "XPHB": DndEdition.DND5E_2024,
    "XDMG": DndEdition.DND5E_2024,
    "XMM": DndEdition.DND5E_2024,
}


def system_for(source: str | None) -> DndEdition:
    return SYSTEM_BY_SOURCE.get(source or "", DndEdition.DND5E_2014)
