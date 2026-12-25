# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestResult"></a> Class RestResult

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

The outcome of one hero's rest step. `Now` is null only when the change is not allowed.

```csharp
public sealed record RestResult : IEquatable<RestResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RestResult](DndMcpAICsharpFun.Features.Campaigns.Rests.RestResult.md)

#### Implements

[IEquatable<RestResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestResult__ctor_DndMcpAICsharpFun_Features_Campaigns_State_HeroNow_DndMcpAICsharpFun_Features_Campaigns_Rests_RestRefusal_DndMcpAICsharpFun_Domain_RolledHitDie_DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_"></a> RestResult\(HeroNow?, RestRefusal, RolledHitDie?, RestGains?\)

The outcome of one hero's rest step. `Now` is null only when the change is not allowed.

```csharp
public RestResult(HeroNow? Now, RestRefusal Refusal, RolledHitDie? Roll = null, RestGains? Gains = null)
```

#### Parameters

`Now` [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)?

`Refusal` [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

`Roll` [RolledHitDie](DndMcpAICsharpFun.Domain.RolledHitDie.md)?

`Gains` [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestResult_Gains"></a> Gains

```csharp
public RestGains? Gains { get; init; }
```

#### Property Value

 [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestResult_Now"></a> Now

```csharp
public HeroNow? Now { get; init; }
```

#### Property Value

 [HeroNow](DndMcpAICsharpFun.Features.Campaigns.State.HeroNow.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestResult_Refusal"></a> Refusal

```csharp
public RestRefusal Refusal { get; init; }
```

#### Property Value

 [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestResult_Roll"></a> Roll

```csharp
public RolledHitDie? Roll { get; init; }
```

#### Property Value

 [RolledHitDie](DndMcpAICsharpFun.Domain.RolledHitDie.md)?

