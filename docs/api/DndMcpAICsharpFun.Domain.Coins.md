# <a id="DndMcpAICsharpFun_Domain_Coins"></a> Class Coins

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero's money: how many pieces of each kind, each from 0 to `Max`.

```csharp
public sealed record Coins : IEquatable<Coins>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Coins](DndMcpAICsharpFun.Domain.Coins.md)

#### Implements

[IEquatable<Coins\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Coins__ctor_System_Int32_System_Int32_System_Int32_System_Int32_System_Int32_"></a> Coins\(int, int, int, int, int\)

A hero's money: how many pieces of each kind, each from 0 to `Max`.

```csharp
public Coins(int Copper = 0, int Silver = 0, int Electrum = 0, int Gold = 0, int Platinum = 0)
```

#### Parameters

`Copper` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Silver` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Electrum` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Gold` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Platinum` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Fields

### <a id="DndMcpAICsharpFun_Domain_Coins_Max"></a> Max

```csharp
public const int Max = 1000000
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Coins_PerPound"></a> PerPound

```csharp
public const int PerPound = 50
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Coins_Copper"></a> Copper

```csharp
[JsonPropertyName("copper")]
public int Copper { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Coins_Electrum"></a> Electrum

```csharp
[JsonPropertyName("electrum")]
public int Electrum { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Coins_Gold"></a> Gold

```csharp
[JsonPropertyName("gold")]
public int Gold { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Coins_Platinum"></a> Platinum

```csharp
[JsonPropertyName("platinum")]
public int Platinum { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Coins_Pounds"></a> Pounds

```csharp
[JsonIgnore]
public decimal Pounds { get; }
```

#### Property Value

 [decimal](https://learn.microsoft.com/dotnet/api/system.decimal)

### <a id="DndMcpAICsharpFun_Domain_Coins_Silver"></a> Silver

```csharp
[JsonPropertyName("silver")]
public int Silver { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Coins_Total"></a> Total

```csharp
[JsonIgnore]
public int Total { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Domain_Coins_Of_DndMcpAICsharpFun_Domain_Coin_"></a> Of\(Coin\)

```csharp
public int Of(Coin coin)
```

#### Parameters

`coin` [Coin](DndMcpAICsharpFun.Domain.Coin.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Coins_With_DndMcpAICsharpFun_Domain_Coin_System_Int32_"></a> With\(Coin, int\)

```csharp
public Coins With(Coin coin, int number)
```

#### Parameters

`coin` [Coin](DndMcpAICsharpFun.Domain.Coin.md)

`number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [Coins](DndMcpAICsharpFun.Domain.Coins.md)

