# <a id="DndMcpAICsharpFun_Features_Combat_Live_MoveFighter"></a> Class MoveFighter

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record MoveFighter : FightCommand, IEquatable<FightCommand>, IEquatable<MoveFighter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md) ← 
[MoveFighter](DndMcpAICsharpFun.Features.Combat.Live.MoveFighter.md)

#### Implements

[IEquatable<FightCommand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<MoveFighter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_MoveFighter__ctor_System_Int64_System_Boolean_"></a> MoveFighter\(long, bool\)

```csharp
public MoveFighter(long FighterId, bool Up)
```

#### Parameters

`FighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Up` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_MoveFighter_FighterId"></a> FighterId

```csharp
public long FighterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_MoveFighter_Up"></a> Up

```csharp
public bool Up { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

