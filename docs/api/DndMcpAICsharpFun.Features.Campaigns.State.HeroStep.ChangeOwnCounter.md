# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_ChangeOwnCounter"></a> Class HeroStep.ChangeOwnCounter

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HeroStep.ChangeOwnCounter : HeroStep, IEquatable<HeroStep>, IEquatable<HeroStep.ChangeOwnCounter>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md) ← 
[HeroStep.ChangeOwnCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.ChangeOwnCounter.md)

#### Implements

[IEquatable<HeroStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<HeroStep.ChangeOwnCounter\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[HeroStep.WaitsForFight](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md\#DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_WaitsForFight), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_ChangeOwnCounter__ctor_System_String_System_String_System_Int32_DndMcpAICsharpFun_Domain_Entities_UsesBack_DndMcpAICsharpFun_Domain_Entities_UsesBack_"></a> ChangeOwnCounter\(string, string, int, UsesBack, UsesBack\)

```csharp
public ChangeOwnCounter(string Id, string Name, int Max, UsesBack ShortRest, UsesBack LongRest)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Max` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ShortRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

`LongRest` [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_ChangeOwnCounter_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_ChangeOwnCounter_LongRest"></a> LongRest

```csharp
public UsesBack LongRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_ChangeOwnCounter_Max"></a> Max

```csharp
public int Max { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_ChangeOwnCounter_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_ChangeOwnCounter_ShortRest"></a> ShortRest

```csharp
public UsesBack ShortRest { get; init; }
```

#### Property Value

 [UsesBack](DndMcpAICsharpFun.Domain.Entities.UsesBack.md)

