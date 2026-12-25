# <a id="DndMcpAICsharpFun_Features_Combat_Live_SetHidden"></a> Class SetHidden

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SetHidden : FightCommand, IEquatable<FightCommand>, IEquatable<SetHidden>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md) ← 
[SetHidden](DndMcpAICsharpFun.Features.Combat.Live.SetHidden.md)

#### Implements

[IEquatable<FightCommand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<SetHidden\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetHidden__ctor_System_Int64_System_Boolean_"></a> SetHidden\(long, bool\)

```csharp
public SetHidden(long FighterId, bool Hidden)
```

#### Parameters

`FighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetHidden_FighterId"></a> FighterId

```csharp
public long FighterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_SetHidden_Hidden"></a> Hidden

```csharp
public bool Hidden { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

