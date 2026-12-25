# <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFightViews"></a> Class PlayerFightViews

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class PlayerFightViews
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PlayerFightViews](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightViews.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFightViews_For_DndMcpAICsharpFun_Features_Combat_Live_FightState_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_System_Collections_Generic_IReadOnlyDictionary_System_Int64_System_Int32__"></a> For\(FightState, FightCaller, IReadOnlyDictionary<long, int\>?\)

What a player or viewer receives, whatever the caller's role (the DM's own view is the full state, not this).
Hidden fighters are left out entirely, monsters show numbers only with "show everything" on, and a fighter shows the
name the DM set for players.

```csharp
public static PlayerFightView For(FightState state, FightCaller caller, IReadOnlyDictionary<long, int>? exhaustion = null)
```

#### Parameters

`state` [FightState](DndMcpAICsharpFun.Features.Combat.Live.FightState.md)

`caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`exhaustion` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

#### Returns

 [PlayerFightView](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightView.md)

