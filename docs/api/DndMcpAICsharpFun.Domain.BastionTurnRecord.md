# <a id="DndMcpAICsharpFun_Domain_BastionTurnRecord"></a> Class BastionTurnRecord

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

What happened on one turn. Members added after the first version are optional in saved JSON.

```csharp
public sealed class BastionTurnRecord
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionTurnRecord](DndMcpAICsharpFun.Domain.BastionTurnRecord.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_BastionTurnRecord_Day"></a> Day

```csharp
public int Day { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_BastionTurnRecord_Event"></a> Event

```csharp
public EventResult? Event { get; set; }
```

#### Property Value

 [EventResult](DndMcpAICsharpFun.Domain.EventResult.md)?

### <a id="DndMcpAICsharpFun_Domain_BastionTurnRecord_GoldIn"></a> GoldIn

```csharp
public int GoldIn { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_BastionTurnRecord_GoldOut"></a> GoldOut

```csharp
public int GoldOut { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_BastionTurnRecord_Lines"></a> Lines

```csharp
public List<string> Lines { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_BastionTurnRecord_Number"></a> Number

```csharp
public int Number { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_BastionTurnRecord_Orders"></a> Orders

```csharp
public List<OrderResult> Orders { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[OrderResult](DndMcpAICsharpFun.Domain.OrderResult.md)\>

### <a id="DndMcpAICsharpFun_Domain_BastionTurnRecord_Produced"></a> Produced

Items that reached the Stores this turn (finished orders and released pending work).

```csharp
public List<StoreItem> Produced { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[StoreItem](DndMcpAICsharpFun.Domain.StoreItem.md)\>

