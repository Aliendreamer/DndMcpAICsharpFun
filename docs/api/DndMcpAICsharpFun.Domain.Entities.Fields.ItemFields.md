# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ItemFields"></a> Class ItemFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ItemFields : IEquatable<ItemFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ItemFields](DndMcpAICsharpFun.Domain.Entities.Fields.ItemFields.md)

#### Implements

[IEquatable<ItemFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ItemFields__ctor_System_Int32_System_Double_System_String_"></a> ItemFields\(int, double, string\)

```csharp
public ItemFields(int CostCp, double WeightLb, string Description)
```

#### Parameters

`CostCp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`WeightLb` [double](https://learn.microsoft.com/dotnet/api/system.double)

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ItemFields_CostCp"></a> CostCp

```csharp
public int CostCp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ItemFields_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ItemFields_WeightLb"></a> WeightLb

```csharp
public double WeightLb { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

