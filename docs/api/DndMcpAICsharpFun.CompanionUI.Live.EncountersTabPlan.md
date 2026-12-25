# <a id="DndMcpAICsharpFun_CompanionUI_Live_EncountersTabPlan"></a> Struct EncountersTabPlan

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the Encounters tab reads again for one live change.

```csharp
public readonly record struct EncountersTabPlan : IEquatable<EncountersTabPlan>
```

#### Implements

[IEquatable<EncountersTabPlan\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncountersTabPlan__ctor_System_Boolean_System_Boolean_"></a> EncountersTabPlan\(bool, bool\)

What the Encounters tab reads again for one live change.

```csharp
public EncountersTabPlan(bool Access, bool Encounters)
```

#### Parameters

`Access` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Encounters` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncountersTabPlan_Access"></a> Access

```csharp
public bool Access { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncountersTabPlan_Encounters"></a> Encounters

```csharp
public bool Encounters { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_EncountersTabPlan_For_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_"></a> For\(LiveChange\)

```csharp
public static EncountersTabPlan For(LiveChange change)
```

#### Parameters

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

#### Returns

 [EncountersTabPlan](DndMcpAICsharpFun.CompanionUI.Live.EncountersTabPlan.md)

