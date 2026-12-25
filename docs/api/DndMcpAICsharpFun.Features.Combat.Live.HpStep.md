# <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep"></a> Class HpStep

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What one hit or heal changed, enough to take it back: `UndoHp`.

```csharp
public sealed record HpStep : IEquatable<HpStep>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HpStep](DndMcpAICsharpFun.Features.Combat.Live.HpStep.md)

#### Implements

[IEquatable<HpStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep__ctor_System_Int64_System_Int32_System_Int32_System_String_System_Int32_System_Int32_System_Int32_System_Int32_System_Int32_System_Int32_System_Boolean_"></a> HpStep\(long, int, int, string?, int, int, int, int, int, int, bool\)

What one hit or heal changed, enough to take it back: `UndoHp`.

```csharp
public HpStep(long FighterId, int Before, int After, string? ConcentrationBefore, int TempBefore = 0, int TempAfter = 0, int DeathSuccessesBefore = 0, int DeathFailuresBefore = 0, int DeathSuccessesAfter = 0, int DeathFailuresAfter = 0, bool ProneAdded = false)
```

#### Parameters

`FighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Before` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`After` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ConcentrationBefore` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`TempBefore` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TempAfter` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DeathSuccessesBefore` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DeathFailuresBefore` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DeathSuccessesAfter` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DeathFailuresAfter` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ProneAdded` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_After"></a> After

```csharp
public int After { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_Before"></a> Before

```csharp
public int Before { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_ConcentrationBefore"></a> ConcentrationBefore

```csharp
public string? ConcentrationBefore { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_DeathFailuresAfter"></a> DeathFailuresAfter

```csharp
public int DeathFailuresAfter { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_DeathFailuresBefore"></a> DeathFailuresBefore

```csharp
public int DeathFailuresBefore { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_DeathSuccessesAfter"></a> DeathSuccessesAfter

```csharp
public int DeathSuccessesAfter { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_DeathSuccessesBefore"></a> DeathSuccessesBefore

```csharp
public int DeathSuccessesBefore { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_FighterId"></a> FighterId

```csharp
public long FighterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_ProneAdded"></a> ProneAdded

```csharp
public bool ProneAdded { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_TempAfter"></a> TempAfter

```csharp
public int TempAfter { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HpStep_TempBefore"></a> TempBefore

```csharp
public int TempBefore { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

