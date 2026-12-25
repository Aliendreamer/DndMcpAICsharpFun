# <a id="DndMcpAICsharpFun_Features_Combat_CombatantConditions"></a> Class CombatantConditions

Namespace: [DndMcpAICsharpFun.Features.Combat](DndMcpAICsharpFun.Features.Combat.md)  
Assembly: DndMcpAICsharpFun.dll  

Serializes a combatant's condition set as a JSON array of objects (`ConditionTimer`).
Also reads the legacy shape (a JSON array of enum names) as indefinite timers, for backward
compatibility with data written before rounds-based durations existed.

```csharp
public static class CombatantConditions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CombatantConditions](DndMcpAICsharpFun.Features.Combat.CombatantConditions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_CombatantConditions_Deserialize_System_String_"></a> Deserialize\(string\)

```csharp
public static IReadOnlyList<ConditionTimer> Deserialize(string json)
```

#### Parameters

`json` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_CombatantConditions_Serialize_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_ConditionTimer__"></a> Serialize\(IReadOnlyList<ConditionTimer\>\)

```csharp
public static string Serialize(IReadOnlyList<ConditionTimer> conditions)
```

#### Parameters

`conditions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

