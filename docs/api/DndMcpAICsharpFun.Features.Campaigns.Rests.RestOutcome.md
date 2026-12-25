# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestOutcome"></a> Class RestOutcome

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

A refused rest has the state as it was and gains nothing.

```csharp
public sealed record RestOutcome : IEquatable<RestOutcome>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RestOutcome](DndMcpAICsharpFun.Features.Campaigns.Rests.RestOutcome.md)

#### Implements

[IEquatable<RestOutcome\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestOutcome__ctor_DndMcpAICsharpFun_Domain_HeroState_DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_DndMcpAICsharpFun_Features_Campaigns_Rests_RestRefusal_"></a> RestOutcome\(HeroState, RestGains, RestRefusal\)

A refused rest has the state as it was and gains nothing.

```csharp
public RestOutcome(HeroState Next, RestGains Gains, RestRefusal Refusal)
```

#### Parameters

`Next` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

`Gains` [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)

`Refusal` [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestOutcome_Gains"></a> Gains

```csharp
public RestGains Gains { get; init; }
```

#### Property Value

 [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestOutcome_Next"></a> Next

```csharp
public HeroState Next { get; init; }
```

#### Property Value

 [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestOutcome_Refusal"></a> Refusal

```csharp
public RestRefusal Refusal { get; init; }
```

#### Property Value

 [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

