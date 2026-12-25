# <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft2024"></a> Class NonmagicalCraft2024

Namespace: [DndMcpAICsharpFun.Features.Crafting](DndMcpAICsharpFun.Features.Crafting.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic 2024 nonmagical crafting result (PHB 2024 "Crafting Equipment").

```csharp
public record NonmagicalCraft2024 : IEquatable<NonmagicalCraft2024>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NonmagicalCraft2024](DndMcpAICsharpFun.Features.Crafting.NonmagicalCraft2024.md)

#### Implements

[IEquatable<NonmagicalCraft2024\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft2024__ctor_System_Int32_System_Int32_System_Int32_"></a> NonmagicalCraft2024\(int, int, int\)

Deterministic 2024 nonmagical crafting result (PHB 2024 "Crafting Equipment").

```csharp
public NonmagicalCraft2024(int MaterialsGp, int Days, int Crafters)
```

#### Parameters

`MaterialsGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Days` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Crafters` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft2024_Crafters"></a> Crafters

```csharp
public int Crafters { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft2024_Days"></a> Days

```csharp
public int Days { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft2024_MaterialsGp"></a> MaterialsGp

```csharp
public int MaterialsGp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

