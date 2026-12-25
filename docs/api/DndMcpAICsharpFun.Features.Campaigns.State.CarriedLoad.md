# <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad"></a> Class CarriedLoad

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

What a hero carries: the known weight, the limit, the items without a known weight and how heavy that is.
`Variant` says that the 2014 variant Encumbrance counted.

```csharp
public sealed record CarriedLoad : IEquatable<CarriedLoad>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CarriedLoad](DndMcpAICsharpFun.Features.Campaigns.State.CarriedLoad.md)

#### Implements

[IEquatable<CarriedLoad\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad__ctor_System_Decimal_System_Int32_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Features_Campaigns_State_LoadBand_System_Boolean_"></a> CarriedLoad\(decimal, int, IReadOnlyList<string\>, LoadBand, bool\)

What a hero carries: the known weight, the limit, the items without a known weight and how heavy that is.
`Variant` says that the 2014 variant Encumbrance counted.

```csharp
public CarriedLoad(decimal Pounds, int Limit, IReadOnlyList<string> Unknown, LoadBand Band, bool Variant)
```

#### Parameters

`Pounds` [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)

`Limit` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Unknown` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Band` [LoadBand](DndMcpAICsharpFun.Features.Campaigns.State.LoadBand.md)

`Variant` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_AnimalUnnamed"></a> AnimalUnnamed

The hero has Aspect of the Beast and the sheet doesn't say which animal, so the limit may be too low.

```csharp
public bool AnimalUnnamed { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_Band"></a> Band

```csharp
public LoadBand Band { get; init; }
```

#### Property Value

 [LoadBand](DndMcpAICsharpFun.Features.Campaigns.State.LoadBand.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_Limit"></a> Limit

```csharp
public int Limit { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_Pounds"></a> Pounds

```csharp
public decimal Pounds { get; init; }
```

#### Property Value

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_Unknown"></a> Unknown

```csharp
public IReadOnlyList<string> Unknown { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_CarriedLoad_Variant"></a> Variant

```csharp
public bool Variant { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

