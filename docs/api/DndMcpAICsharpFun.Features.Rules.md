# <a id="DndMcpAICsharpFun_Features_Rules"></a> Namespace DndMcpAICsharpFun.Features.Rules

### Classes

 [CoreRuleEntities](DndMcpAICsharpFun.Features.Rules.CoreRuleEntities.md)

The best-scoring entities a question finds in the chat edition's core rulebooks. Headings the question names join
the entity search first, unscored ("attack rolls" in an exhaustion question), and the other edition's version often
ranks above the chat's own ("Two-Weapon Fighting": the 2024 feat over the 2014 rule): the best-SCORING hits from
the chat edition's core books are the rules the question is about. A runner-up within `NearTie` comes
too: the two rules a question touches score alike ("Modifiers to the Roll" 0.815 and "Two-Weapon Fighting" 0.81).

 [RuleSources](DndMcpAICsharpFun.Features.Rules.RuleSources.md)

The core rulebooks rules-adjudication retrieval is scoped to. VALUES are the stable
`dnd_blocks.source_key` payloads (see <code>BookCatalog</code>), not display names — a mismatch scopes to
nothing. Scoping to these excludes monster/lore prose (e.g. Monster Manual) that a naive semantic
query surfaces for a rules question.

 [RuleTopicPassages](DndMcpAICsharpFun.Features.Rules.RuleTopicPassages.md)

The passages grounding one named rule in a multi-hop rules query.

 [RulesAdjudicationService](DndMcpAICsharpFun.Features.Rules.RulesAdjudicationService.md)

Retrieves rule prose for a universal (non-campaign, non-user) rules question, scoped to the core
rulebooks so monster/lore prose is excluded, and returns cited passages for the chat persona to
frame into a ruling. Not ownership-gated. Does NOT call an LLM.

 [RulesRulingResult](DndMcpAICsharpFun.Features.Rules.RulesRulingResult.md)

