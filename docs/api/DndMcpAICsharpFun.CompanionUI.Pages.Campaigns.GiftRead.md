# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_GiftRead"></a> Class GiftRead

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

What the "Give magic item" form reads: the edition's magic items and the books' guide for the hero's level.

```csharp
public sealed record GiftRead : IEquatable<GiftRead>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GiftRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.GiftRead.md)

#### Implements

[IEquatable<GiftRead\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_GiftRead__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftItem__System_String_"></a> GiftRead\(IReadOnlyList<GiftItem\>, string\)

What the "Give magic item" form reads: the edition's magic items and the books' guide for the hero's level.

```csharp
public GiftRead(IReadOnlyList<GiftItem> Items, string Guide)
```

#### Parameters

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[GiftItem](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftItem.md)\>

`Guide` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_GiftRead_Guide"></a> Guide

```csharp
public string Guide { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_GiftRead_Items"></a> Items

```csharp
public IReadOnlyList<GiftItem> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[GiftItem](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftItem.md)\>

