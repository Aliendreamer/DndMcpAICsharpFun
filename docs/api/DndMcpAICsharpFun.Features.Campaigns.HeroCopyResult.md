# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroCopyResult"></a> Class HeroCopyResult

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The new hero's id, or why there is none.

```csharp
public sealed record HeroCopyResult : IEquatable<HeroCopyResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroCopyResult](DndMcpAICsharpFun.Features.Campaigns.HeroCopyResult.md)

#### Implements

[IEquatable<HeroCopyResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroCopyResult__ctor_System_Nullable_System_Int64__DndMcpAICsharpFun_Features_Campaigns_HeroCopyRefusal_"></a> HeroCopyResult\(long?, HeroCopyRefusal\)

The new hero's id, or why there is none.

```csharp
public HeroCopyResult(long? HeroId, HeroCopyRefusal Refusal)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Refusal` [HeroCopyRefusal](DndMcpAICsharpFun.Features.Campaigns.HeroCopyRefusal.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroCopyResult_HeroId"></a> HeroId

```csharp
public long? HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroCopyResult_Refusal"></a> Refusal

```csharp
public HeroCopyRefusal Refusal { get; init; }
```

#### Property Value

 [HeroCopyRefusal](DndMcpAICsharpFun.Features.Campaigns.HeroCopyRefusal.md)

