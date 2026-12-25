# <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftLogPayload"></a> Class GiftLogPayload

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Gifts](DndMcpAICsharpFun.Features.Campaigns.Gifts.md)  
Assembly: DndMcpAICsharpFun.dll  

What a gift leaves in the campaign's log; who gave it is the entry's user.

```csharp
public sealed record GiftLogPayload : IEquatable<GiftLogPayload>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GiftLogPayload](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftLogPayload.md)

#### Implements

[IEquatable<GiftLogPayload\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftLogPayload__ctor_System_Int64_System_String_System_String_System_String_"></a> GiftLogPayload\(long, string, string, string?\)

What a gift leaves in the campaign's log; who gave it is the entry's user.

```csharp
public GiftLogPayload(long HeroId, string Hero, string Item, string? Encounter = null)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Hero` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Encounter` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The encounter whose reward it came from; null for a gift of the DM's own.

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftLogPayload_Encounter"></a> Encounter

The encounter whose reward it came from; null for a gift of the DM's own.

```csharp
public string? Encounter { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftLogPayload_Hero"></a> Hero

```csharp
public string Hero { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftLogPayload_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_GiftLogPayload_Item"></a> Item

```csharp
public string Item { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

