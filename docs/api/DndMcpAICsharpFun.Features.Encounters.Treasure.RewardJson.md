# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardJson"></a> Class RewardJson

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

A reward as its jsonb column holds it. JSON that can't be read becomes `Unreadable`, and that
is written as something that can't be read either, so it never turns into "No reward". Nothing is logged: a reward is
the DM's secret.

```csharp
public static class RewardJson
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardJson](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardJson.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardJson_Comparer"></a> Comparer

Compares rewards by what is stored.

```csharp
public static ValueComparer<EncounterReward?> Comparer { get; }
```

#### Property Value

 [ValueComparer](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.changetracking.valuecomparer\-1)<[EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)?\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardJson_Read_System_String_"></a> Read\(string\)

```csharp
public static EncounterReward Read(string json)
```

#### Parameters

`json` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardJson_Write_DndMcpAICsharpFun_Features_Encounters_Treasure_EncounterReward_"></a> Write\(EncounterReward\)

```csharp
public static string Write(EncounterReward reward)
```

#### Parameters

`reward` [EncounterReward](DndMcpAICsharpFun.Features.Encounters.Treasure.EncounterReward.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

