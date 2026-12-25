# <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption"></a> Class OrderOption

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

One option of an order a facility takes. <code>CostFrom</code> names the table the price comes from
("Magic Item Crafting"), else null. <code>Rarities</code> lists the rarities the option may craft (null = any row of the table).

```csharp
public sealed record OrderOption : IEquatable<OrderOption>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OrderOption](DndMcpAICsharpFun.Features.Bastions.OrderOption.md)

#### Implements

[IEquatable<OrderOption\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption__ctor_DndMcpAICsharpFun_Features_Bastions_BastionOrder_System_String_System_Nullable_System_Int32__System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_System_String_System_Collections_Generic_IReadOnlyList_System_String__"></a> OrderOption\(BastionOrder, string, int?, int?, int?, string, string?, IReadOnlyList<string\>?\)

One option of an order a facility takes. <code>CostFrom</code> names the table the price comes from
("Magic Item Crafting"), else null. <code>Rarities</code> lists the rarities the option may craft (null = any row of the table).

```csharp
public OrderOption(BastionOrder Order, string Name, int? MinLevel, int? CostGp, int? Days, string Text, string? CostFrom = null, IReadOnlyList<string>? Rarities = null)
```

#### Parameters

`Order` [BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`MinLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`CostGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Days` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CostFrom` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Rarities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption_CostFrom"></a> CostFrom

```csharp
public string? CostFrom { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption_CostGp"></a> CostGp

```csharp
public int? CostGp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption_Days"></a> Days

```csharp
public int? Days { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption_MinLevel"></a> MinLevel

```csharp
public int? MinLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption_Order"></a> Order

```csharp
public BastionOrder Order { get; init; }
```

#### Property Value

 [BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption_Rarities"></a> Rarities

```csharp
public IReadOnlyList<string>? Rarities { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

### <a id="DndMcpAICsharpFun_Features_Bastions_OrderOption_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

