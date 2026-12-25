# <a id="DndMcpAICsharpFun_Features_Combat_Combat"></a> Class Combat

Namespace: [DndMcpAICsharpFun.Features.Combat](DndMcpAICsharpFun.Features.Combat.md)  
Assembly: DndMcpAICsharpFun.dll  

A tracked fight for a campaign: the parent aggregate of a set of `Combatant` rows.
Campaign- and user-scoped; at most one `Active` combat per campaign.

```csharp
public sealed class Combat
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Combat](DndMcpAICsharpFun.Features.Combat.Combat.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_CampaignEncounterId"></a> CampaignEncounterId

The campaign encounter the fight was started from; null without one, or once it is removed.

```csharp
public long? CampaignEncounterId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_CurrentTurnCombatantId"></a> CurrentTurnCombatantId

```csharp
public long? CurrentTurnCombatantId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_Defeated"></a> Defeated

The DM ended the fight with its encounter defeated.

```csharp
public bool Defeated { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_Edition"></a> Edition

```csharp
public DndVersion Edition { get; set; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_EndedAt"></a> EndedAt

```csharp
public DateTime? EndedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_FirstTurnPassed"></a> FirstTurnPassed

```csharp
public bool FirstTurnPassed { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_Round"></a> Round

```csharp
public int Round { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_ShowAllToPlayers"></a> ShowAllToPlayers

```csharp
public bool ShowAllToPlayers { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_Status"></a> Status

```csharp
public CombatStatus Status { get; set; }
```

#### Property Value

 [CombatStatus](DndMcpAICsharpFun.Features.Combat.CombatStatus.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Combat_UserId"></a> UserId

```csharp
public long UserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

