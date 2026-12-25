# <a id="DndMcpAICsharpFun_Features_Maps_MapPage"></a> Class MapPage

Namespace: [DndMcpAICsharpFun.Features.Maps](DndMcpAICsharpFun.Features.Maps.md)  
Assembly: DndMcpAICsharpFun.dll  

One page of a campaign's maps, newest link first; <code class="paramref">HasOlder</code> says another page follows.

```csharp
public sealed record MapPage : IEquatable<MapPage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapPage](DndMcpAICsharpFun.Features.Maps.MapPage.md)

#### Implements

[IEquatable<MapPage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Maps_MapPage__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Maps_CampaignMapView__System_Boolean_"></a> MapPage\(IReadOnlyList<CampaignMapView\>, bool\)

One page of a campaign's maps, newest link first; <code class="paramref">HasOlder</code> says another page follows.

```csharp
public MapPage(IReadOnlyList<CampaignMapView> Maps, bool HasOlder)
```

#### Parameters

`Maps` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignMapView](DndMcpAICsharpFun.Features.Maps.CampaignMapView.md)\>

`HasOlder` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Maps_MapPage_HasOlder"></a> HasOlder

```csharp
public bool HasOlder { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Maps_MapPage_Maps"></a> Maps

```csharp
public IReadOnlyList<CampaignMapView> Maps { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignMapView](DndMcpAICsharpFun.Features.Maps.CampaignMapView.md)\>

