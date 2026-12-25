# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightCaller"></a> Class FightCaller

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Who sends a command: the signed-in user and their role in the fight's campaign (null when they have none).

```csharp
public sealed record FightCaller : IEquatable<FightCaller>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

#### Implements

[IEquatable<FightCaller\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightCaller__ctor_System_Int64_System_Nullable_DndMcpAICsharpFun_Domain_CampaignRole__"></a> FightCaller\(long, CampaignRole?\)

Who sends a command: the signed-in user and their role in the fight's campaign (null when they have none).

```csharp
public FightCaller(long UserId, CampaignRole? Role)
```

#### Parameters

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightCaller_Role"></a> Role

```csharp
public CampaignRole? Role { get; init; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightCaller_UserId"></a> UserId

```csharp
public long UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

