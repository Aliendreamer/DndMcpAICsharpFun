# <a id="DndMcpAICsharpFun_Features_Campaigns_CombatCombatantLog"></a> Class CombatCombatantLog

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

One fighter in an ended fight's log. HP is null for a monster (players never see its numbers); old entries carry numbers.

```csharp
public sealed record CombatCombatantLog : IEquatable<CombatCombatantLog>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CombatCombatantLog](DndMcpAICsharpFun.Features.Campaigns.CombatCombatantLog.md)

#### Implements

[IEquatable<CombatCombatantLog\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatCombatantLog__ctor_System_String_System_Boolean_System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__"></a> CombatCombatantLog\(string, bool, int?, int?, int?\)

One fighter in an ended fight's log. HP is null for a monster (players never see its numbers); old entries carry numbers.

```csharp
public CombatCombatantLog(string Name, bool IsPlayer, int? InitiativeRoll, int? CurrentHp, int? MaxHp)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`IsPlayer` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`InitiativeRoll` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`CurrentHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`MaxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatCombatantLog_CurrentHp"></a> CurrentHp

```csharp
public int? CurrentHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatCombatantLog_InitiativeRoll"></a> InitiativeRoll

```csharp
public int? InitiativeRoll { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatCombatantLog_IsPlayer"></a> IsPlayer

```csharp
public bool IsPlayer { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatCombatantLog_MaxHp"></a> MaxHp

```csharp
public int? MaxHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_CombatCombatantLog_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

