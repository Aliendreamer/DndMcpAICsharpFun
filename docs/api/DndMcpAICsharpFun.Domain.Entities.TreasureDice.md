# <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDice"></a> Class TreasureDice

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

<code class="paramref">Count</code>d<code class="paramref">Size</code> less <code class="paramref">Minus</code>, times <code class="paramref">Times</code>.
A die of one side is a printed fixed number ("roll once").

```csharp
public sealed record TreasureDice : IEquatable<TreasureDice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TreasureDice](DndMcpAICsharpFun.Domain.Entities.TreasureDice.md)

#### Implements

[IEquatable<TreasureDice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDice__ctor_System_Int32_System_Int32_System_Int32_System_Nullable_DndMcpAICsharpFun_Domain_Coin__System_Int32_"></a> TreasureDice\(int, int, int, Coin?, int\)

<code class="paramref">Count</code>d<code class="paramref">Size</code> less <code class="paramref">Minus</code>, times <code class="paramref">Times</code>.
A die of one side is a printed fixed number ("roll once").

```csharp
public TreasureDice(int Count, int Size, int Times, Coin? Coin = null, int Minus = 0)
```

#### Parameters

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Times` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Coin` [Coin](DndMcpAICsharpFun.Domain.Coin.md)?

The kind of coin, when the dice give money.

`Minus` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDice_Coin"></a> Coin

The kind of coin, when the dice give money.

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public Coin? Coin { get; init; }
```

#### Property Value

 [Coin](DndMcpAICsharpFun.Domain.Coin.md)?

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDice_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDice_Minus"></a> Minus

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
public int Minus { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDice_Size"></a> Size

```csharp
public int Size { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_TreasureDice_Times"></a> Times

```csharp
public int Times { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

