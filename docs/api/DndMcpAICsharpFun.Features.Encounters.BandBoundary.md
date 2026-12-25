# <a id="DndMcpAICsharpFun_Features_Encounters_BandBoundary"></a> Class BandBoundary

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Where `Band` lies for a specific party. 2014 has `MinXp`: the least total monster XP (after the
multiplier) that reaches it. 2024 has `MaxXp`: the band's budget, the most (raw) XP it takes.

```csharp
public sealed record BandBoundary : IEquatable<BandBoundary>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BandBoundary](DndMcpAICsharpFun.Features.Encounters.BandBoundary.md)

#### Implements

[IEquatable<BandBoundary\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_BandBoundary__ctor_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Nullable_System_Int32__System_Nullable_System_Int32__"></a> BandBoundary\(Difficulty, int?, int?\)

Where `Band` lies for a specific party. 2014 has `MinXp`: the least total monster XP (after the
multiplier) that reaches it. 2024 has `MaxXp`: the band's budget, the most (raw) XP it takes.

```csharp
public BandBoundary(Difficulty Band, int? MinXp, int? MaxXp = null)
```

#### Parameters

`Band` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`MinXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`MaxXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_BandBoundary_Band"></a> Band

```csharp
public Difficulty Band { get; init; }
```

#### Property Value

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_BandBoundary_MaxXp"></a> MaxXp

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? MaxXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_BandBoundary_MinXp"></a> MinXp

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? MinXp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Encounters_BandBoundary_Xp"></a> Xp

The party's table number for the band, whichever end it is.

```csharp
[JsonIgnore]
public int Xp { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

