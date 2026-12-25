# <a id="DndMcpAICsharpFun_Features_Bastions_BastionTurnRequest"></a> Class BastionTurnRequest

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

A turn the user asks for: orders, or Maintain (which ignores the orders and rolls a Bastion event;
<code>EventRoll</code> null = roll for me).

```csharp
public sealed record BastionTurnRequest : IEquatable<BastionTurnRequest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionTurnRequest](DndMcpAICsharpFun.Features.Bastions.BastionTurnRequest.md)

#### Implements

[IEquatable<BastionTurnRequest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionTurnRequest__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_FacilityOrder__System_Boolean_System_Nullable_System_Int32__"></a> BastionTurnRequest\(IReadOnlyList<FacilityOrder\>, bool, int?\)

A turn the user asks for: orders, or Maintain (which ignores the orders and rolls a Bastion event;
<code>EventRoll</code> null = roll for me).

```csharp
public BastionTurnRequest(IReadOnlyList<FacilityOrder> Orders, bool Maintain, int? EventRoll)
```

#### Parameters

`Orders` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityOrder](DndMcpAICsharpFun.Features.Bastions.FacilityOrder.md)\>

`Maintain` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`EventRoll` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionTurnRequest_EventRoll"></a> EventRoll

```csharp
public int? EventRoll { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionTurnRequest_Maintain"></a> Maintain

```csharp
public bool Maintain { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionTurnRequest_Orders"></a> Orders

```csharp
public IReadOnlyList<FacilityOrder> Orders { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityOrder](DndMcpAICsharpFun.Features.Bastions.FacilityOrder.md)\>

