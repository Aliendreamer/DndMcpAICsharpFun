# <a id="DndMcpAICsharpFun_CompanionUI_Live_MapsPagePlan"></a> Struct MapsPagePlan

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the Maps tab reads again for one live change.

```csharp
public readonly record struct MapsPagePlan : IEquatable<MapsPagePlan>
```

#### Implements

[IEquatable<MapsPagePlan\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_MapsPagePlan__ctor_System_Boolean_System_Boolean_"></a> MapsPagePlan\(bool, bool\)

What the Maps tab reads again for one live change.

```csharp
public MapsPagePlan(bool Access, bool Maps)
```

#### Parameters

`Access` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Maps` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_MapsPagePlan_Access"></a> Access

```csharp
public bool Access { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_MapsPagePlan_Maps"></a> Maps

```csharp
public bool Maps { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_MapsPagePlan_For_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_"></a> For\(LiveChange\)

```csharp
public static MapsPagePlan For(LiveChange change)
```

#### Parameters

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

#### Returns

 [MapsPagePlan](DndMcpAICsharpFun.CompanionUI.Live.MapsPagePlan.md)

