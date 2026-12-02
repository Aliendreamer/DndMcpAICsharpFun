"""Game systems a book can belong to, and the 5etools source keys that decide it."""
from __future__ import annotations

from enum import StrEnum


class GameSystem(StrEnum):
    DND5E_2014 = "dnd5e-2014"
    DND5E_2024 = "dnd5e-2024"


# 5etools source keys printed in the 2024 rules; every other source (unknown or none included) is 2014
SYSTEM_BY_SOURCE: dict[str, GameSystem] = {
    "XPHB": GameSystem.DND5E_2024,
    "XDMG": GameSystem.DND5E_2024,
    "XMM": GameSystem.DND5E_2024,
}


def system_for(source: str | None) -> GameSystem:
    return SYSTEM_BY_SOURCE.get(source or "", GameSystem.DND5E_2014)
