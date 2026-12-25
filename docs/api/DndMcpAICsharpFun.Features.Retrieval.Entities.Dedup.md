# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_Dedup"></a> Namespace DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup

### Classes

 [BookTypeLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.BookTypeLookup.md)

 [DuplicateGroup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateGroup.md)

One dedup group: the surviving winner and the loser ids to be removed.

 [DuplicateReport](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateReport.md)

Corpus-wide duplicate scan result.

 [DuplicateResolver](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.DuplicateResolver.md)

Picks the single winner of a duplicate group by authority-first precedence.

 [EntityDuplicateService](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.EntityDuplicateService.md)

Scans the whole entity corpus for duplicates (by `EntityDedupKey`) and
can compact them by deleting the losers as chosen by `DuplicateResolver`.

 [EntityHitCollapser](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.EntityHitCollapser.md)

Collapses duplicate entity search hits by dedup key before fusion/rerank.

### Structs

 [EntityDedupKey](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.EntityDedupKey.md)

Identity of a real-world entity for corpus dedup: normalized name + type + edition.

### Interfaces

 [IBookTypeLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup.IBookTypeLookup.md)

