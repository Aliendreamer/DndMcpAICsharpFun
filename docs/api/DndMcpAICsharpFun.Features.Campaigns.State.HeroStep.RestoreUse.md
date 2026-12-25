# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_RestoreUse"></a> Class HeroStep.RestoreUse

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HeroStep.RestoreUse : HeroStep, IEquatable<HeroStep>, IEquatable<HeroStep.RestoreUse>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md) ← 
[HeroStep.RestoreUse](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestoreUse.md)

#### Implements

[IEquatable<HeroStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<HeroStep.RestoreUse\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[HeroStep.WaitsForFight](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md\#DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_WaitsForFight), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_RestoreUse__ctor_System_String_System_Int32_"></a> RestoreUse\(string, int\)

```csharp
public RestoreUse(string Key, int Amount = 1)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Amount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_RestoreUse_Amount"></a> Amount

```csharp
public int Amount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_RestoreUse_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

