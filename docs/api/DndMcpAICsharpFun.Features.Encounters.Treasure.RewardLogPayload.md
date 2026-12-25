# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogPayload"></a> Class RewardLogPayload

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

What a given reward leaves in the campaign's log; each item handed out is a gift entry of its own.

```csharp
public sealed record RewardLogPayload : IEquatable<RewardLogPayload>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardLogPayload](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardLogPayload.md)

#### Implements

[IEquatable<RewardLogPayload\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogPayload__ctor_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogHero__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardValuable__System_Collections_Generic_IReadOnlyList_System_String__"></a> RewardLogPayload\(string, IReadOnlyList<RewardLogHero\>, IReadOnlyList<RewardValuable\>, IReadOnlyList<string\>\)

What a given reward leaves in the campaign's log; each item handed out is a gift entry of its own.

```csharp
public RewardLogPayload(string Encounter, IReadOnlyList<RewardLogHero> Heroes, IReadOnlyList<RewardValuable> Valuables, IReadOnlyList<string> NotGiven)
```

#### Parameters

`Encounter` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Heroes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardLogHero](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardLogHero.md)\>

`Valuables` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardValuable](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardValuable.md)\>

`NotGiven` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

The items no hero got.

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogPayload_Encounter"></a> Encounter

```csharp
public string Encounter { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogPayload_Heroes"></a> Heroes

```csharp
public IReadOnlyList<RewardLogHero> Heroes { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardLogHero](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardLogHero.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogPayload_NotGiven"></a> NotGiven

The items no hero got.

```csharp
public IReadOnlyList<string> NotGiven { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardLogPayload_Valuables"></a> Valuables

```csharp
public IReadOnlyList<RewardValuable> Valuables { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RewardValuable](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardValuable.md)\>

