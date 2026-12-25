# <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder"></a> Class FacilityOrder

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

One order given to a special facility on a turn. <code>Option</code> names the option of the book's order;
<code>TypedGp</code> is the price the user types when the book gives none; <code>Rarity</code> is needed for options priced from
the Magic Item Crafting table; <code>ProduceName</code>/<code>ProduceQuantity</code> name what reaches the Stores when the work
is done; <code>GoldIn</code> is typed income of an order that earns money; <code>HeroId</code> tells apart facilities of the same
name picked by different contributors.

```csharp
public sealed record FacilityOrder : IEquatable<FacilityOrder>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FacilityOrder](DndMcpAICsharpFun.Features.Bastions.FacilityOrder.md)

#### Implements

[IEquatable<FacilityOrder\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder__ctor_System_String_DndMcpAICsharpFun_Features_Bastions_BastionOrder_System_String_System_Nullable_System_Int32__System_String_System_String_System_Int32_System_Nullable_System_Int32__System_Nullable_System_Int64__"></a> FacilityOrder\(string, BastionOrder, string, int?, string?, string?, int, int?, long?\)

One order given to a special facility on a turn. <code>Option</code> names the option of the book's order;
<code>TypedGp</code> is the price the user types when the book gives none; <code>Rarity</code> is needed for options priced from
the Magic Item Crafting table; <code>ProduceName</code>/<code>ProduceQuantity</code> name what reaches the Stores when the work
is done; <code>GoldIn</code> is typed income of an order that earns money; <code>HeroId</code> tells apart facilities of the same
name picked by different contributors.

```csharp
public FacilityOrder(string Facility, BastionOrder Order, string Option, int? TypedGp = null, string? Rarity = null, string? ProduceName = null, int ProduceQuantity = 1, int? GoldIn = null, long? HeroId = null)
```

#### Parameters

`Facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Order` [BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)

`Option` [string](https://learn.microsoft.com/dotnet/api/system.string)

`TypedGp` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Rarity` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ProduceName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ProduceQuantity` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`GoldIn` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder_Facility"></a> Facility

```csharp
public string Facility { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder_GoldIn"></a> GoldIn

```csharp
public int? GoldIn { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder_HeroId"></a> HeroId

```csharp
public long? HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder_Option"></a> Option

```csharp
public string Option { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder_Order"></a> Order

```csharp
public BastionOrder Order { get; init; }
```

#### Property Value

 [BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder_ProduceName"></a> ProduceName

```csharp
public string? ProduceName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder_ProduceQuantity"></a> ProduceQuantity

```csharp
public int ProduceQuantity { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder_Rarity"></a> Rarity

```csharp
public string? Rarity { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_FacilityOrder_TypedGp"></a> TypedGp

```csharp
public int? TypedGp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

