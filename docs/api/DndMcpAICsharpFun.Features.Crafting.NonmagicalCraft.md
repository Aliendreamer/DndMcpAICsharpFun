# <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft"></a> Class NonmagicalCraft

Namespace: [DndMcpAICsharpFun.Features.Crafting](DndMcpAICsharpFun.Features.Crafting.md)  
Assembly: DndMcpAICsharpFun.dll  

Deterministic nonmagical crafting result (XGE downtime formula).

```csharp
public record NonmagicalCraft : IEquatable<NonmagicalCraft>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NonmagicalCraft](DndMcpAICsharpFun.Features.Crafting.NonmagicalCraft.md)

#### Implements

[IEquatable<NonmagicalCraft\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft__ctor_System_Int32_System_Double_System_Double_System_Int32_"></a> NonmagicalCraft\(int, double, double, int\)

Deterministic nonmagical crafting result (XGE downtime formula).

```csharp
public NonmagicalCraft(int MaterialsGp, double TotalWorkweeks, double PerCrafterWorkweeks, int Days)
```

#### Parameters

`MaterialsGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TotalWorkweeks` [double](https://learn.microsoft.com/dotnet/api/system.double)

`PerCrafterWorkweeks` [double](https://learn.microsoft.com/dotnet/api/system.double)

`Days` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft_Days"></a> Days

```csharp
public int Days { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft_MaterialsGp"></a> MaterialsGp

```csharp
public int MaterialsGp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft_PerCrafterWorkweeks"></a> PerCrafterWorkweeks

```csharp
public double PerCrafterWorkweeks { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Crafting_NonmagicalCraft_TotalWorkweeks"></a> TotalWorkweeks

```csharp
public double TotalWorkweeks { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

