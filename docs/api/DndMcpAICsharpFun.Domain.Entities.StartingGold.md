# <a id="DndMcpAICsharpFun_Domain_Entities_StartingGold"></a> Class StartingGold

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

The gold a 2014 class rolls instead of every package: dice, sides, and what the sum is multiplied by.

```csharp
public sealed record StartingGold : IEquatable<StartingGold>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StartingGold](DndMcpAICsharpFun.Domain.Entities.StartingGold.md)

#### Implements

[IEquatable<StartingGold\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_StartingGold__ctor_System_Int32_System_Int32_System_Int32_"></a> StartingGold\(int, int, int\)

The gold a 2014 class rolls instead of every package: dice, sides, and what the sum is multiplied by.

```csharp
public StartingGold(int Dice, int Sides, int Times)
```

#### Parameters

`Dice` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Sides` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Times` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_StartingGold_Dice"></a> Dice

```csharp
public int Dice { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_StartingGold_Sides"></a> Sides

```csharp
public int Sides { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_StartingGold_Times"></a> Times

```csharp
public int Times { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

