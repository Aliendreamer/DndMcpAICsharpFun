# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ArmorFields"></a> Class ArmorFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ArmorFields : IEquatable<ArmorFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ArmorFields](DndMcpAICsharpFun.Domain.Entities.Fields.ArmorFields.md)

#### Implements

[IEquatable<ArmorFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ArmorFields__ctor_System_String_System_Int32_System_Double_System_String_System_Nullable_System_Int32__System_Boolean_"></a> ArmorFields\(string, int, double, string, int?, bool\)

```csharp
public ArmorFields(string Category, int CostGp, double WeightLb, string AcFormula, int? StrengthRequirement, bool StealthDisadvantage)
```

#### Parameters

`Category` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CostGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`WeightLb` [double](https://learn.microsoft.com/dotnet/api/system.double)

`AcFormula` [string](https://learn.microsoft.com/dotnet/api/system.string)

`StrengthRequirement` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`StealthDisadvantage` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ArmorFields_AcFormula"></a> AcFormula

```csharp
public string AcFormula { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ArmorFields_Category"></a> Category

```csharp
public string Category { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ArmorFields_CostGp"></a> CostGp

```csharp
public int CostGp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ArmorFields_StealthDisadvantage"></a> StealthDisadvantage

```csharp
public bool StealthDisadvantage { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ArmorFields_StrengthRequirement"></a> StrengthRequirement

```csharp
public int? StrengthRequirement { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ArmorFields_WeightLb"></a> WeightLb

```csharp
public double WeightLb { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

