# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterOffence"></a> Class MonsterOffence

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

What a monster does in a round, read from its stat block: the attacks of its best routine.

```csharp
public sealed record MonsterOffence : IEquatable<MonsterOffence>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterOffence](DndMcpAICsharpFun.Features.Encounters.MonsterOffence.md)

#### Implements

[IEquatable<MonsterOffence\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterOffence__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterAttack__"></a> MonsterOffence\(IReadOnlyList<MonsterAttack\>\)

What a monster does in a round, read from its stat block: the attacks of its best routine.

```csharp
public MonsterOffence(IReadOnlyList<MonsterAttack> Attacks)
```

#### Parameters

`Attacks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterAttack](DndMcpAICsharpFun.Features.Encounters.MonsterAttack.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterOffence_Attacks"></a> Attacks

```csharp
public IReadOnlyList<MonsterAttack> Attacks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterAttack](DndMcpAICsharpFun.Features.Encounters.MonsterAttack.md)\>

