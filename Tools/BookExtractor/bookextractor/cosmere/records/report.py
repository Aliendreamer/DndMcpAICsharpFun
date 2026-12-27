"""What the records step made and could not place. Nothing here quotes the book."""
from __future__ import annotations

from collections import Counter

from .model import Check, Kind, LeftOut, Record


def build(records: list[Record], left_out: Counter, unclaimed: list[dict]) -> dict:
    kinds = Counter(r.kind for r in records)
    questions = Counter(q.check for r in records for q in r.questions)
    return {
        "kinds": {kind.value: kinds[kind] for kind in Kind if kinds[kind]},
        "leftOut": {reason.value: left_out[reason] for reason in LeftOut if left_out[reason]},
        "unclaimed": [{"page": b["page"], "block": b["id"]} for b in unclaimed],
        "questions": {check.value: questions[check] for check in Check if questions[check]},
    }
