# <a id="DndMcpAICsharpFun_CompanionUI_Live_BastionPagePlan"></a> Struct BastionPagePlan

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What a Bastion page reads again. A Bastions change counts when it names this Bastion (or none).

```csharp
public readonly record struct BastionPagePlan : IEquatable<BastionPagePlan>
```

#### Implements

[IEquatable<BastionPagePlan\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Live_BastionPagePlan__ctor_System_Boolean_System_Boolean_"></a> BastionPagePlan\(bool, bool\)

What a Bastion page reads again. A Bastions change counts when it names this Bastion (or none).

```csharp
public BastionPagePlan(bool Access, bool Reload)
```

#### Parameters

`Access` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Reload` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Live_BastionPagePlan_Access"></a> Access

```csharp
public bool Access { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_BastionPagePlan_Reload"></a> Reload

```csharp
public bool Reload { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_BastionPagePlan_For_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_System_Int64_"></a> For\(LiveChange, long\)

```csharp
public static BastionPagePlan For(LiveChange change, long bastionId)
```

#### Parameters

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

`bastionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [BastionPagePlan](DndMcpAICsharpFun.CompanionUI.Live.BastionPagePlan.md)

