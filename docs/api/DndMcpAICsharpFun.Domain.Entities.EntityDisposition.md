# <a id="DndMcpAICsharpFun_Domain_Entities_EntityDisposition"></a> Enum EntityDisposition

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

Per-candidate extraction disposition — the trust signal that supersedes the legacy
<code>needsReview</code> boolean (parent prose-grounded-knowledge-model design.md §I,
capability <code>extraction-disposition</code>). <code>Accepted</code> is 0 so canonical entities
written before this change (which lack the field) deserialize as <code>Accepted</code>,
preserving prior human-reviewed output.

```csharp
public enum EntityDisposition
```

## Fields

`Accepted = 0` 

Typed, grounded, and not flagged — eligible for <code>dnd_entities</code>.



`Declined = 2` 

The model chose the <code>none</code> branch on clearly non-entity content. Recorded for audit, not ingested.



`Failed = 3` 

No valid output after the retry budget.



`NeedsReview = 1` 

Emitted but ungrounded, low/medium confidence, OCR-noisy name, or an ambiguous decline.



`Ungrounded = 4` 

A Tier-2-judge-confirmed ungrounded fabrication: the model emitted an entity but
its fields are not supported by the source prose. Excluded from <code>dnd_entities</code>,
retained in canonical for audit. Distinct from a model-chosen <code>Declined</code>.



