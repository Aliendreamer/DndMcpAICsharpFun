# <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveChange"></a> Class LiveChange

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

One live update for a page. `Part` null means "catch up": reload everything.

```csharp
public sealed record LiveChange : IEquatable<LiveChange>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

#### Implements

[IEquatable<LiveChange\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveChange__ctor_System_Nullable_DndMcpAICsharpFun_Features_Live_CampaignPart__System_Nullable_System_Int64__"></a> LiveChange\(CampaignPart?, long?\)

One live update for a page. `Part` null means "catch up": reload everything.

```csharp
public LiveChange(CampaignPart? Part, long? ItemId)
```

#### Parameters

`Part` [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)?

`ItemId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveChange_ItemId"></a> ItemId

```csharp
public long? ItemId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveChange_Part"></a> Part

```csharp
public CampaignPart? Part { get; init; }
```

#### Property Value

 [CampaignPart](DndMcpAICsharpFun.Features.Live.CampaignPart.md)?

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveChange_TryParse_System_String_System_Nullable_System_Int64__DndMcpAICsharpFun_CompanionUI_Live_LiveChange__"></a> TryParse\(string?, long?, out LiveChange\)

The one place a part name from the browser becomes a `CampaignPart`. A name this build does not
know (a newer server, a mangled message) is refused here, not thrown.

```csharp
public static bool TryParse(string? part, long? itemId, out LiveChange change)
```

#### Parameters

`part` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`itemId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

