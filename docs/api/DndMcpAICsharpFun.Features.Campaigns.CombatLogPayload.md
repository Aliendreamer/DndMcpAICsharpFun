# <a id="DndMcpAICsharpFun_Features_Campaigns_CombatLogPayload"></a> Class CombatLogPayload

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record CombatLogPayload : IEquatable<CombatLogPayload>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CombatLogPayload](DndMcpAICsharpFun.Features.Campaigns.CombatLogPayload.md)

#### Implements

[IEquatable<CombatLogPayload\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatLogPayload__ctor_System_String_System_String_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_CombatCombatantLog__"></a> CombatLogPayload\(string, string, int, IReadOnlyList<CombatCombatantLog\>\)

```csharp
public CombatLogPayload(string CombatName, string Edition, int Rounds, IReadOnlyList<CombatCombatantLog> Combatants)
```

#### Parameters

`CombatName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Rounds` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Combatants` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CombatCombatantLog](DndMcpAICsharpFun.Features.Campaigns.CombatCombatantLog.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatLogPayload_CombatName"></a> CombatName

```csharp
public string CombatName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatLogPayload_Combatants"></a> Combatants

```csharp
public IReadOnlyList<CombatCombatantLog> Combatants { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CombatCombatantLog](DndMcpAICsharpFun.Features.Campaigns.CombatCombatantLog.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatLogPayload_Edition"></a> Edition

```csharp
public string Edition { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatLogPayload_Rounds"></a> Rounds

```csharp
public int Rounds { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

