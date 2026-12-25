# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightChanged"></a> Class FightChanged

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What a command changed, as results and not intents: null means unchanged. A command stores at most one of these.
<code class="paramref">Set</code> holds whole fighters (replaced by id, or added); <code class="paramref">Removed</code> holds ids.

```csharp
public sealed record FightChanged : IEquatable<FightChanged>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightChanged](DndMcpAICsharpFun.Features.Combat.Live.FightChanged.md)

#### Implements

[IEquatable<FightChanged\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightChanged__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Live_Fighter__System_Collections_Generic_IReadOnlyList_System_Int64__DndMcpAICsharpFun_Features_Combat_Live_FightTurn_System_Nullable_System_Boolean__"></a> FightChanged\(IReadOnlyList<Fighter\>?, IReadOnlyList<long\>?, FightTurn?, bool?\)

What a command changed, as results and not intents: null means unchanged. A command stores at most one of these.
<code class="paramref">Set</code> holds whole fighters (replaced by id, or added); <code class="paramref">Removed</code> holds ids.

```csharp
public FightChanged(IReadOnlyList<Fighter>? Set, IReadOnlyList<long>? Removed, FightTurn? Turn, bool? ShowAll)
```

#### Parameters

`Set` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)\>?

`Removed` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>?

`Turn` [FightTurn](DndMcpAICsharpFun.Features.Combat.Live.FightTurn.md)?

`ShowAll` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightChanged_Removed"></a> Removed

```csharp
public IReadOnlyList<long>? Removed { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightChanged_Set"></a> Set

```csharp
public IReadOnlyList<Fighter>? Set { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Fighter](DndMcpAICsharpFun.Features.Combat.Live.Fighter.md)\>?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightChanged_ShowAll"></a> ShowAll

```csharp
public bool? ShowAll { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightChanged_Turn"></a> Turn

```csharp
public FightTurn? Turn { get; init; }
```

#### Property Value

 [FightTurn](DndMcpAICsharpFun.Features.Combat.Live.FightTurn.md)?

