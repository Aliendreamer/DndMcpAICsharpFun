# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogHero"></a> Class RewardLogHero

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

What one hero got in coins.

```csharp
public sealed record RewardLogHero : IEquatable<RewardLogHero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardLogHero](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardLogHero.md)

#### Implements

[IEquatable<RewardLogHero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogHero__ctor_System_Int64_System_String_DndMcpAICsharpFun_Domain_Coins_"></a> RewardLogHero\(long, string, Coins\)

What one hero got in coins.

```csharp
public RewardLogHero(long HeroId, string Hero, Coins Coins)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Hero` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Coins` [Coins](DndMcpAICsharpFun.Domain.Coins.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogHero_Coins"></a> Coins

```csharp
public Coins Coins { get; init; }
```

#### Property Value

 [Coins](DndMcpAICsharpFun.Domain.Coins.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogHero_Hero"></a> Hero

```csharp
public string Hero { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogHero_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

