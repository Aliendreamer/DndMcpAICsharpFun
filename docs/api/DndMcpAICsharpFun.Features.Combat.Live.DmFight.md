# <a id="DndMcpAICsharpFun_Features_Combat_Live_DmFight"></a> Class DmFight

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The DM's view of the running fight: fresh copies, safe for a page to hold and change. The exhaustion is the
heroes' own, by hero id, and no part of the fight.

```csharp
public sealed record DmFight : IEquatable<DmFight>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DmFight](DndMcpAICsharpFun.Features.Combat.Live.DmFight.md)

#### Implements

[IEquatable<DmFight\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_DmFight__ctor_DndMcpAICsharpFun_Features_Combat_Combat_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Combatant__System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_Int32__"></a> DmFight\(Combat, IReadOnlyList<Combatant\>, IReadOnlyDictionary<long, int\>\)

The DM's view of the running fight: fresh copies, safe for a page to hold and change. The exhaustion is the
heroes' own, by hero id, and no part of the fight.

```csharp
public DmFight(Combat Combat, IReadOnlyList<Combatant> Combatants, IReadOnlyDictionary<long, int> Exhaustion)
```

#### Parameters

`Combat` [Combat](DndMcpAICsharpFun.Features.Combat.Combat.md)

`Combatants` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

`Exhaustion` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_DmFight_Combat"></a> Combat

```csharp
public Combat Combat { get; init; }
```

#### Property Value

 [Combat](DndMcpAICsharpFun.Features.Combat.Combat.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_DmFight_Combatants"></a> Combatants

```csharp
public IReadOnlyList<Combatant> Combatants { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_DmFight_Exhaustion"></a> Exhaustion

```csharp
public IReadOnlyDictionary<long, int> Exhaustion { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

