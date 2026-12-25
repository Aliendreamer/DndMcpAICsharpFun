# <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView"></a> Class PlayerFightView

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record PlayerFightView : IEquatable<PlayerFightView>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PlayerFightView](DndMcpAICsharpFun.Features.Combat.Live.PlayerFightView.md)

#### Implements

[IEquatable<PlayerFightView\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView__ctor_System_String_System_Int32_System_Boolean_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Live_PlayerFighter__"></a> PlayerFightView\(string, int, bool, IReadOnlyList<PlayerFighter\>\)

```csharp
public PlayerFightView(string FightName, int Round, bool DmIsActing, IReadOnlyList<PlayerFighter> Fighters)
```

#### Parameters

`FightName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Round` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DmIsActing` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Fighters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView_DmIsActing"></a> DmIsActing

```csharp
public bool DmIsActing { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView_FightName"></a> FightName

```csharp
public string FightName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView_Fighters"></a> Fighters

```csharp
public IReadOnlyList<PlayerFighter> Fighters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PlayerFighter](DndMcpAICsharpFun.Features.Combat.Live.PlayerFighter.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_PlayerFightView_Round"></a> Round

```csharp
public int Round { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

