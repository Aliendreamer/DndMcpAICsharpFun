# <a id="DndMcpAICsharpFun_Domain_EquipmentLine"></a> Class EquipmentLine

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

One line of a hero's equipment: what it is, how many, whether the hero carries it, and the weight in pounds
typed for it (null = none typed).

```csharp
public sealed record EquipmentLine : IEquatable<EquipmentLine>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EquipmentLine](DndMcpAICsharpFun.Domain.EquipmentLine.md)

#### Implements

[IEquatable<EquipmentLine\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_EquipmentLine__ctor_System_String_System_Int32_System_Boolean_System_Nullable_System_Decimal__System_Boolean_"></a> EquipmentLine\(string, int, bool, decimal?, bool\)

One line of a hero's equipment: what it is, how many, whether the hero carries it, and the weight in pounds
typed for it (null = none typed).

```csharp
public EquipmentLine(string Name, int Quantity = 1, bool Carried = true, decimal? Weight = null, bool Secret = false)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Quantity` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Carried` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Weight` [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?

`Secret` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Only the hero's owner and the campaign's DMs see it (and an admin).

## Fields

### <a id="DndMcpAICsharpFun_Domain_EquipmentLine_MaxQuantity"></a> MaxQuantity

```csharp
public const int MaxQuantity = 9999
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_EquipmentLine_MaxWeight"></a> MaxWeight

```csharp
public const decimal MaxWeight = 100000
```

#### Field Value

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)

## Properties

### <a id="DndMcpAICsharpFun_Domain_EquipmentLine_Carried"></a> Carried

```csharp
public bool Carried { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_EquipmentLine_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_EquipmentLine_Quantity"></a> Quantity

```csharp
public int Quantity { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_EquipmentLine_Secret"></a> Secret

Only the hero's owner and the campaign's DMs see it (and an admin).

```csharp
public bool Secret { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_EquipmentLine_Weight"></a> Weight

```csharp
public decimal? Weight { get; init; }
```

#### Property Value

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)?

## Operators

### <a id="DndMcpAICsharpFun_Domain_EquipmentLine_op_Implicit_System_String__DndMcpAICsharpFun_Domain_EquipmentLine"></a> implicit operator EquipmentLine\(string\)

```csharp
public static implicit operator EquipmentLine(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [EquipmentLine](DndMcpAICsharpFun.Domain.EquipmentLine.md)

