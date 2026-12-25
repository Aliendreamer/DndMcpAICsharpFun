# <a id="DndMcpAICsharpFun_Features_LevelUp_ProgressionRow"></a> Class ProgressionRow

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

One row of a class progression table; a count the book leaves blank ("—") is null.

```csharp
public sealed record ProgressionRow : IEquatable<ProgressionRow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProgressionRow](DndMcpAICsharpFun.Features.LevelUp.ProgressionRow.md)

#### Implements

[IEquatable<ProgressionRow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_ProgressionRow__ctor_System_Int32_System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__"></a> ProgressionRow\(int, int?, int?, int?, int?, int?\)

One row of a class progression table; a count the book leaves blank ("—") is null.

```csharp
public ProgressionRow(int Level, int? Cantrips, int? SpellsKnown, int? Prepared, int? InvocationsKnown, int? WeaponMastery = null)
```

#### Parameters

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Cantrips` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`SpellsKnown` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Prepared` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`InvocationsKnown` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`WeaponMastery` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_ProgressionRow_Cantrips"></a> Cantrips

```csharp
public int? Cantrips { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_ProgressionRow_InvocationsKnown"></a> InvocationsKnown

```csharp
public int? InvocationsKnown { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_ProgressionRow_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_LevelUp_ProgressionRow_Prepared"></a> Prepared

```csharp
public int? Prepared { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_ProgressionRow_SpellsKnown"></a> SpellsKnown

```csharp
public int? SpellsKnown { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_LevelUp_ProgressionRow_WeaponMastery"></a> WeaponMastery

```csharp
public int? WeaponMastery { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

