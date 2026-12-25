# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine"></a> Class RestLine

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

What one hero got back, as counts.

```csharp
public sealed record RestLine : IEquatable<RestLine>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RestLine](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLine.md)

#### Implements

[IEquatable<RestLine\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine__ctor_System_Int32_System_Int32_System_Int32_System_Int32_System_Int32_System_Int32_System_Int32_"></a> RestLine\(int, int, int, int, int, int, int\)

What one hero got back, as counts.

```csharp
public RestLine(int Hp, int Slots, int PactSlots, int HitDice, int Exhaustion, int TempHpLost, int Uses = 0)
```

#### Parameters

`Hp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Slots` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`PactSlots` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`HitDice` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Exhaustion` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TempHpLost` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Uses` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_Exhaustion"></a> Exhaustion

```csharp
public int Exhaustion { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_HitDice"></a> HitDice

```csharp
public int HitDice { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_Hp"></a> Hp

```csharp
public int Hp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_PactSlots"></a> PactSlots

```csharp
public int PactSlots { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_Slots"></a> Slots

```csharp
public int Slots { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_TempHpLost"></a> TempHpLost

```csharp
public int TempHpLost { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_Uses"></a> Uses

```csharp
public int Uses { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_From_DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_"></a> From\(RestGains\)

```csharp
public static RestLine From(RestGains gains)
```

#### Parameters

`gains` [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)

#### Returns

 [RestLine](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLine.md)

