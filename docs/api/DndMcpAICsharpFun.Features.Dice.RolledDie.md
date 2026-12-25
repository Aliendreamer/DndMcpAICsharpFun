# <a id="DndMcpAICsharpFun_Features_Dice_RolledDie"></a> Class RolledDie

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

One die of a pool roll. <code>Kept</code> is false for the d20 that advantage or disadvantage dropped.

```csharp
public sealed record RolledDie : IEquatable<RolledDie>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RolledDie](DndMcpAICsharpFun.Features.Dice.RolledDie.md)

#### Implements

[IEquatable<RolledDie\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_RolledDie__ctor_System_Int32_System_Int32_System_Boolean_"></a> RolledDie\(int, int, bool\)

One die of a pool roll. <code>Kept</code> is false for the d20 that advantage or disadvantage dropped.

```csharp
public RolledDie(int Size, int Face, bool Kept)
```

#### Parameters

`Size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Face` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Kept` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_RolledDie_Face"></a> Face

```csharp
public int Face { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_RolledDie_Kept"></a> Kept

```csharp
public bool Kept { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Dice_RolledDie_Size"></a> Size

```csharp
public int Size { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

