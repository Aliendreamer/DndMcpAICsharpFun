# <a id="DndMcpAICsharpFun_Features_Campaigns_Writes"></a> Namespace DndMcpAICsharpFun.Features.Campaigns.Writes

### Classes

 [CampaignWriter](DndMcpAICsharpFun.Features.Campaigns.Writes.CampaignWriter.md)

The steps every campaign write takes: run the change, read a database refusal as a result, and tell open pages about
a saved change once, after it is stored. Anything else (<code>LookOnlyException</code>, cancellation, other database errors)
reaches the caller unchanged.

 [Change](DndMcpAICsharpFun.Features.Campaigns.Writes.Change.md)

 [Conflict](DndMcpAICsharpFun.Features.Campaigns.Writes.Conflict.md)

A uniqueness rule stopped the write; <code class="paramref">Constraint</code> says which.

 [LiveSignal](DndMcpAICsharpFun.Features.Campaigns.Writes.LiveSignal.md)

Whom a saved write tells; `CampaignWriter` sends it after the commit.

 [NothingToChange](DndMcpAICsharpFun.Features.Campaigns.Writes.NothingToChange.md)

The write found nothing different from what is stored.

 [Refused](DndMcpAICsharpFun.Features.Campaigns.Writes.Refused.md)

The database refused the write, or the row is not there for this user. <code class="paramref">Constraint</code> is set when
a foreign key or a named guard stopped it, which tells it from a refusal by row-level security.

 [Saved<T\>](DndMcpAICsharpFun.Features.Campaigns.Writes.Saved\-1.md)

The write is stored.

 [WriteRejected](DndMcpAICsharpFun.Features.Campaigns.Writes.WriteRejected.md)

For a write that has no answer of its own to a broken foreign key or uniqueness rule: it fails.

### Structs

 [Change<T\>](DndMcpAICsharpFun.Features.Campaigns.Writes.Change\-1.md)

What a change reports to `CampaignWriter`; made by `Change`.

 [WriteResult<T\>](DndMcpAICsharpFun.Features.Campaigns.Writes.WriteResult\-1.md)

How a campaign write ended.

