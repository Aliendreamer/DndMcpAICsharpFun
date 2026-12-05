# Design

## Decisions

1. **Signature.** `plan_level_up(long? heroSnapshotId = null, string? className = null, int? currentLevel = null,
   string? subclass = null, string? targetClass = null, bool? considerDip = null)`. A hero id wins when given. Without
   one, `className` and `currentLevel` (1–19) are required; otherwise the tool returns a plain error message naming
   what is missing (no exception text).
2. **Heroless sheet.** The service builds a one-class sheet (class, level, subclass) with every ability score 10, and
   runs the same planner, option provider and grounding as for a hero. The result's `heroSnapshotId` is null and the
   hero name empty.
3. **Notes.** Without a hero, the advice always carries: "HP gain shown without your Constitution modifier: add it." If
   `considerDip` is true, it also carries: "Multiclass options need your ability scores: save a hero to see them", and
   no dip candidates are built.
4. **Edition.** Without a hero there is no campaign: the chat passes its edition (the toolset already knows it); an MCP
   caller must pass `edition` (the existing required-edition rule applies, since no hero supplies it).
5. **Tool description** gains one sentence: without a hero, pass `className` and `currentLevel`.
