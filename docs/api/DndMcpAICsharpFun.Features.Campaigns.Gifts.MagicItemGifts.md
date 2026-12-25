# <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_MagicItemGifts"></a> Class MagicItemGifts

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Gifts](DndMcpAICsharpFun.Features.Campaigns.Gifts.md)  
Assembly: DndMcpAICsharpFun.dll  

Which items are gifts, and the books' guide in words. Pure.

```csharp
public static class MagicItemGifts
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagicItemGifts](DndMcpAICsharpFun.Features.Campaigns.Gifts.MagicItemGifts.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_MagicItemGifts_GuideText_System_Boolean_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_MagicItemGuideRow__"></a> GuideText\(bool, int, IReadOnlyList<MagicItemGuideRow\>\)

How many items the books suggest for a hero who starts at this level.

```csharp
public static string GuideText(bool booksHaveGuide, int level, IReadOnlyList<MagicItemGuideRow> rows)
```

#### Parameters

`booksHaveGuide` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`rows` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MagicItemGuideRow](DndMcpAICsharpFun.Domain.MagicItemGuideRow.md)\>

The rows for the level: none, one, or one for each kind of campaign that has any.

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_MagicItemGifts_Of_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Equipment_CatalogItem__"></a> Of\(IReadOnlyList<CatalogItem\>\)

The named magic items, and every ordinary weapon, armour and shield with each +N the books offer for it (the
books list those as one entry, "Weapon, +1, +2, or +3").

```csharp
public static IReadOnlyList<GiftItem> Of(IReadOnlyList<CatalogItem> catalog)
```

#### Parameters

`catalog` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[GiftItem](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftItem.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_MagicItemGifts_Read_System_String_"></a> Read\(string\)

The log's words; null when the entry can't be read.

```csharp
public static LogText? Read(string payloadJson)
```

#### Parameters

`payloadJson` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [LogText](DndMcpAICsharpFun.Features.Campaigns.LogText.md)?

