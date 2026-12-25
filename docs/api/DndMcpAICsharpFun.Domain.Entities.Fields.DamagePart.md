# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DamagePart"></a> Class DamagePart

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record DamagePart : IEquatable<DamagePart>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DamagePart](DndMcpAICsharpFun.Domain.Entities.Fields.DamagePart.md)

#### Implements

[IEquatable<DamagePart\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DamagePart__ctor_System_String_System_Int32_System_String_System_String_"></a> DamagePart\(string, int, string, string?\)

```csharp
public DamagePart(string Dice, int Average, string Type, string? Versatile = null)
```

#### Parameters

`Dice` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Average` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Type` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Versatile` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DamagePart_Average"></a> Average

```csharp
public int Average { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DamagePart_Dice"></a> Dice

```csharp
public string Dice { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DamagePart_Type"></a> Type

```csharp
public string Type { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DamagePart_Versatile"></a> Versatile

```csharp
public string? Versatile { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

