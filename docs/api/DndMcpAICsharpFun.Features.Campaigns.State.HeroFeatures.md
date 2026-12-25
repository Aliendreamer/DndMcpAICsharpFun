# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroFeatures"></a> Class HeroFeatures

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

`WithoutCount` names the limited features whose number the books do not give.

```csharp
public sealed record HeroFeatures : IEquatable<HeroFeatures>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroFeatures](DndMcpAICsharpFun.Features.Campaigns.State.HeroFeatures.md)

#### Implements

[IEquatable<HeroFeatures\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroFeatures__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_State_HeroCounter__System_Collections_Generic_IReadOnlyList_System_String__"></a> HeroFeatures\(IReadOnlyList<HeroCounter\>, IReadOnlyList<string\>\)

`WithoutCount` names the limited features whose number the books do not give.

```csharp
public HeroFeatures(IReadOnlyList<HeroCounter> Counters, IReadOnlyList<string> WithoutCount)
```

#### Parameters

`Counters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroCounter.md)\>

`WithoutCount` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroFeatures_Counters"></a> Counters

```csharp
public IReadOnlyList<HeroCounter> Counters { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroCounter](DndMcpAICsharpFun.Features.Campaigns.State.HeroCounter.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroFeatures_WithoutCount"></a> WithoutCount

```csharp
public IReadOnlyList<string> WithoutCount { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

