# <a id="DndMcpAICsharpFun_Features_Campaigns_State_SlotsLeft"></a> Class SlotsLeft

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

Slots of one level (1 to 9): how many are left of how many.

```csharp
public sealed record SlotsLeft : IEquatable<SlotsLeft>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SlotsLeft](DndMcpAICsharpFun.Features.Campaigns.State.SlotsLeft.md)

#### Implements

[IEquatable<SlotsLeft\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_SlotsLeft__ctor_System_Int32_System_Int32_System_Int32_"></a> SlotsLeft\(int, int, int\)

Slots of one level (1 to 9): how many are left of how many.

```csharp
public SlotsLeft(int SlotLevel, int Left, int Total)
```

#### Parameters

`SlotLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Left` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_SlotsLeft_Left"></a> Left

```csharp
public int Left { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_SlotsLeft_SlotLevel"></a> SlotLevel

```csharp
public int SlotLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_SlotsLeft_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

