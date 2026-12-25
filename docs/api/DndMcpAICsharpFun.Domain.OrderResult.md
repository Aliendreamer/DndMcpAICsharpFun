# <a id="DndMcpAICsharpFun_Domain_OrderResult"></a> Class OrderResult

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

One order taken on a turn. `ReadyDay` is the day the work finishes.

```csharp
public sealed record OrderResult : IEquatable<OrderResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OrderResult](DndMcpAICsharpFun.Domain.OrderResult.md)

#### Implements

[IEquatable<OrderResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_OrderResult__ctor_System_String_DndMcpAICsharpFun_Features_Bastions_BastionOrder_System_String_System_Int32_System_Nullable_System_Int32__System_String_System_Int32_System_Int32_System_Int32_"></a> OrderResult\(string, BastionOrder, string, int, int?, string?, int, int, int\)

One order taken on a turn. `ReadyDay` is the day the work finishes.

```csharp
public OrderResult(string Facility, BastionOrder Order, string Option, int Gp, int? Days, string? ProduceName, int ProduceQuantity, int GoldIn, int ReadyDay)
```

#### Parameters

`Facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Order` [BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)

`Option` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Gp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Days` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`ProduceName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ProduceQuantity` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`GoldIn` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ReadyDay` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_OrderResult_Days"></a> Days

```csharp
public int? Days { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_OrderResult_Facility"></a> Facility

```csharp
public string Facility { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_OrderResult_GoldIn"></a> GoldIn

```csharp
public int GoldIn { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_OrderResult_Gp"></a> Gp

```csharp
public int Gp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_OrderResult_Option"></a> Option

```csharp
public string Option { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_OrderResult_Order"></a> Order

```csharp
public BastionOrder Order { get; init; }
```

#### Property Value

 [BastionOrder](DndMcpAICsharpFun.Features.Bastions.BastionOrder.md)

### <a id="DndMcpAICsharpFun_Domain_OrderResult_ProduceName"></a> ProduceName

```csharp
public string? ProduceName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_OrderResult_ProduceQuantity"></a> ProduceQuantity

```csharp
public int ProduceQuantity { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_OrderResult_ReadyDay"></a> ReadyDay

```csharp
public int ReadyDay { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

