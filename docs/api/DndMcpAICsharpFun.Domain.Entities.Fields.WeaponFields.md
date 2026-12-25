# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_WeaponFields"></a> Class WeaponFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record WeaponFields : IEquatable<WeaponFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[WeaponFields](DndMcpAICsharpFun.Domain.Entities.Fields.WeaponFields.md)

#### Implements

[IEquatable<WeaponFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_WeaponFields__ctor_System_String_System_String_System_Int32_System_Double_DndMcpAICsharpFun_Domain_Entities_Fields_DamagePart_DndMcpAICsharpFun_Domain_Entities_Fields_AttackRange_System_Collections_Generic_IReadOnlyList_System_String__"></a> WeaponFields\(string, string, int, double, DamagePart, AttackRange?, IReadOnlyList<string\>\)

```csharp
public WeaponFields(string Category, string WeaponType, int CostCp, double WeightLb, DamagePart Damage, AttackRange? Range, IReadOnlyList<string> Properties)
```

#### Parameters

`Category` [string](https://learn.microsoft.com/dotnet/api/system.string)

`WeaponType` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CostCp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`WeightLb` [double](https://learn.microsoft.com/dotnet/api/system.double)

`Damage` [DamagePart](DndMcpAICsharpFun.Domain.Entities.Fields.DamagePart.md)

`Range` [AttackRange](DndMcpAICsharpFun.Domain.Entities.Fields.AttackRange.md)?

`Properties` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_WeaponFields_Category"></a> Category

```csharp
public string Category { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_WeaponFields_CostCp"></a> CostCp

```csharp
public int CostCp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_WeaponFields_Damage"></a> Damage

```csharp
public DamagePart Damage { get; init; }
```

#### Property Value

 [DamagePart](DndMcpAICsharpFun.Domain.Entities.Fields.DamagePart.md)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_WeaponFields_Properties"></a> Properties

```csharp
public IReadOnlyList<string> Properties { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_WeaponFields_Range"></a> Range

```csharp
public AttackRange? Range { get; init; }
```

#### Property Value

 [AttackRange](DndMcpAICsharpFun.Domain.Entities.Fields.AttackRange.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_WeaponFields_WeaponType"></a> WeaponType

```csharp
public string WeaponType { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_WeaponFields_WeightLb"></a> WeightLb

```csharp
public double WeightLb { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

