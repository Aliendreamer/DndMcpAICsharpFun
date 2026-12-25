# <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearResult"></a> Class StartingGearResult

Namespace: [DndMcpAICsharpFun.Features.StartingGear](DndMcpAICsharpFun.Features.StartingGear.md)  
Assembly: DndMcpAICsharpFun.dll  

What a choice comes to. All money is in copper pieces.

```csharp
public sealed record StartingGearResult : IEquatable<StartingGearResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StartingGearResult](DndMcpAICsharpFun.Features.StartingGear.StartingGearResult.md)

#### Implements

[IEquatable<StartingGearResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearResult__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_EquipmentLine__System_Int64_System_Int64_System_String_"></a> StartingGearResult\(IReadOnlyList<EquipmentLine\>, long, long, string?\)

What a choice comes to. All money is in copper pieces.

```csharp
public StartingGearResult(IReadOnlyList<EquipmentLine> Items, long Money, long Cost, string? Problem)
```

#### Parameters

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EquipmentLine](DndMcpAICsharpFun.Domain.EquipmentLine.md)\>

`Money` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Cost` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Problem` [string](https://learn.microsoft.com/dotnet/api/system.string)?

Why a hero can't be made with it, the first thing still open included; null when it can.

## Properties

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearResult_Coins"></a> Coins

What is left, in gold, silver and copper.

```csharp
public Coins Coins { get; }
```

#### Property Value

 [Coins](DndMcpAICsharpFun.Domain.Coins.md)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearResult_Cost"></a> Cost

```csharp
public long Cost { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearResult_Items"></a> Items

```csharp
public IReadOnlyList<EquipmentLine> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EquipmentLine](DndMcpAICsharpFun.Domain.EquipmentLine.md)\>

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearResult_Left"></a> Left

```csharp
public long Left { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearResult_Money"></a> Money

```csharp
public long Money { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearResult_Problem"></a> Problem

Why a hero can't be made with it, the first thing still open included; null when it can.

```csharp
public string? Problem { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

