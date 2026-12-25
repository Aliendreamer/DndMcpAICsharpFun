# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter"></a> Class HeroCounter

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

A counter as the page shows it. `Max` null is unlimited. The key of an own counter is its id.
`WaitRests` long rests or `WaitDays` days keep it empty; `CanWait` says that the
book gives a special use that starts such a wait.

```csharp
public sealed record HeroCounter : IEquatable<HeroCounter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroCounter.md)

#### Implements

[IEquatable<HeroCounter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter__ctor_System_String_System_String_System_String_System_Int32_System_Nullable_System_Int32__DndMcpAICsharpFun_Domain_Entities_UsesBack_DndMcpAICsharpFun_Domain_Entities_UsesBack_System_Boolean_System_Int32_System_Nullable_System_Int32__System_Boolean_"></a> HeroCounter\(string, string, string, int, int?, UsesBack, UsesBack, bool, int, int?, bool\)

A counter as the page shows it. `Max` null is unlimited. The key of an own counter is its id.
`WaitRests` long rests or `WaitDays` days keep it empty; `CanWait` says that the
book gives a special use that starts such a wait.

```csharp
public HeroCounter(string Key, string Name, string Source, int Left, int? Max, UsesBack ShortRest, UsesBack LongRest, bool Own, int WaitRests = 0, int? WaitDays = null, bool CanWait = false)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Source` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Left` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Max` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`ShortRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

`LongRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

`Own` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`WaitRests` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`WaitDays` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`CanWait` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_CanWait"></a> CanWait

```csharp
public bool CanWait { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_Left"></a> Left

```csharp
public int Left { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_LongRest"></a> LongRest

```csharp
public UsesBack LongRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_Max"></a> Max

```csharp
public int? Max { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_Own"></a> Own

```csharp
public bool Own { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_ShortRest"></a> ShortRest

```csharp
public UsesBack ShortRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_Source"></a> Source

```csharp
public string Source { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_WaitDays"></a> WaitDays

```csharp
public int? WaitDays { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter_WaitRests"></a> WaitRests

```csharp
public int WaitRests { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

