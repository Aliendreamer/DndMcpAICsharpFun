# <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts"></a> Namespace DndMcpAICsharpFun.Features.Campaigns.Gifts

### Classes

 [GiftItem](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftItem.md)

A magic item the DM can give.

 [GiftLogPayload](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftLogPayload.md)

What a gift leaves in the campaign's log; who gave it is the entry's user.

 [HeroGiftRepository](DndMcpAICsharpFun.Features.Campaigns.Gifts.HeroGiftRepository.md)

The Owner or a Co-DM gives a magic item to an active hero of the campaign: one line more in its equipment, saved as a
new version by a checked database function, and one entry in the campaign's log. A look-only session throws
<code>LookOnlyException</code>.

 [MagicItemGifts](DndMcpAICsharpFun.Features.Campaigns.Gifts.MagicItemGifts.md)

Which items are gifts, and the books' guide in words. Pure.

 [SecretItems](DndMcpAICsharpFun.Features.Campaigns.Gifts.SecretItems.md)

A sheet as someone may see it. Pure.

### Enums

 [GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)

How a gift ended. The database answers with these names, except `NotAnItem`.

