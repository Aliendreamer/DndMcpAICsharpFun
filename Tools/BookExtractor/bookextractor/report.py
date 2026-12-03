"""Recognition report for one extraction run."""
from __future__ import annotations
from .entity_types import EntityType

THRESHOLD = 0.95
# the extractor's types, counted even when a run produced none of one; kept equal to assemble.ALL_TYPES by a
# test (assemble imports this module, so it cannot import ALL_TYPES back)
TYPES = (EntityType.MONSTER, EntityType.SPELL, EntityType.MAGIC_ITEM, EntityType.CLASS, EntityType.SUBCLASS, EntityType.RACE, EntityType.SUBRACE, EntityType.FEAT, EntityType.BACKGROUND,
         EntityType.WEAPON, EntityType.ARMOR, EntityType.ITEM, EntityType.VEHICLE_MOUNT, EntityType.OBJECT, EntityType.TRAP, EntityType.DISEASE_POISON, EntityType.CONDITION,
         EntityType.GOD, EntityType.RULE, EntityType.PLANE, EntityType.FACTION, EntityType.LOCATION, EntityType.LORE,
         EntityType.BASTION_FACILITY)


def build_report(book: str, pages_total: int, pages_rules: int, pages_covered: int,
                 entities: list[dict], rejected: list[tuple] | None = None) -> dict:
    counts = {t: sum(1 for e in entities if e["type"] == t) for t in TYPES}
    failed = [{"id": e["id"], "checks": [c["name"] for c in e["checks"] if not c["passed"]]}
              for e in entities if any(not c["passed"] for c in e["checks"])]
    passing = len(entities) - len(failed)
    passing_share = passing / len(entities) if entities else 0.0
    coverage_share = pages_covered / pages_rules if pages_rules else 0.0
    warnings: list[str] = []
    if passing_share < THRESHOLD:
        warnings.append(f"recognition {passing_share:.1%} is under 95%: entities passing all checks")
    if coverage_share < THRESHOLD:
        warnings.append(f"recognition {coverage_share:.1%} is under 95%: rules pages covered")
    report = {"book": book, "pagesTotal": pages_total, "pagesRules": pages_rules, "pagesCovered": pages_covered,
              "counts": counts, "passingShare": passing_share, "coverageShare": coverage_share,
              "warnings": warnings, "failed": failed}
    if rejected:  # entries left out for a missing required field; absent when there are none
        report["rejected"] = [{"type": str(t), "name": n, "missing": list(m)} for t, n, m in rejected]
    return report
