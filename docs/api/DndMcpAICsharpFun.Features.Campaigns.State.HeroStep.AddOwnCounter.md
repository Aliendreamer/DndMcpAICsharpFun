# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_AddOwnCounter"></a> Class HeroStep.AddOwnCounter

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HeroStep.AddOwnCounter : HeroStep, IEquatable<HeroStep>, IEquatable<HeroStep.AddOwnCounter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md) ← 
[HeroStep.AddOwnCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.AddOwnCounter.md)

#### Implements

[IEquatable<HeroStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<HeroStep.AddOwnCounter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[HeroStep.WaitsForFight](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md\#DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_WaitsForFight), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_AddOwnCounter__ctor_System_String_System_Int32_DndMcpAICsharpFun_Domain_Entities_UsesBack_DndMcpAICsharpFun_Domain_Entities_UsesBack_"></a> AddOwnCounter\(string, int, UsesBack, UsesBack\)

```csharp
public AddOwnCounter(string Name, int Max, UsesBack ShortRest, UsesBack LongRest)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Max` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ShortRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

`LongRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_AddOwnCounter_LongRest"></a> LongRest

```csharp
public UsesBack LongRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_AddOwnCounter_Max"></a> Max

```csharp
public int Max { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_AddOwnCounter_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_AddOwnCounter_ShortRest"></a> ShortRest

```csharp
public UsesBack ShortRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

