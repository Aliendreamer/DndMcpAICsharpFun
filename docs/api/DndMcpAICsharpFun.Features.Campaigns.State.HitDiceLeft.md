# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HitDiceLeft"></a> Class HitDiceLeft

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

Hit Dice of one size: how many are left of how many.

```csharp
public sealed record HitDiceLeft : IEquatable<HitDiceLeft>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HitDiceLeft](DndMcpAICsharpFun.Features.Campaigns.State.HitDiceLeft.md)

#### Implements

[IEquatable<HitDiceLeft\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HitDiceLeft__ctor_System_Int32_System_Int32_System_Int32_"></a> HitDiceLeft\(int, int, int\)

Hit Dice of one size: how many are left of how many.

```csharp
public HitDiceLeft(int Size, int Left, int Total)
```

#### Parameters

`Size` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Left` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HitDiceLeft_Left"></a> Left

```csharp
public int Left { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HitDiceLeft_Size"></a> Size

```csharp
public int Size { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HitDiceLeft_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

