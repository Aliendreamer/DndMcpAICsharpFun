# <a id="DndMcpAICsharpFun_Features_Campaigns_OwnHeroRequest"></a> Class OwnHeroRequest

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The caller's own request, open or refused.

```csharp
public sealed record OwnHeroRequest : IEquatable<OwnHeroRequest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OwnHeroRequest](DndMcpAICsharpFun.Features.Campaigns.OwnHeroRequest.md)

#### Implements

[IEquatable<OwnHeroRequest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_OwnHeroRequest__ctor_System_Int64_System_String_DndMcpAICsharpFun_Domain_HeroRequestState_System_DateTime_"></a> OwnHeroRequest\(long, string, HeroRequestState, DateTime\)

The caller's own request, open or refused.

```csharp
public OwnHeroRequest(long HeroId, string Name, HeroRequestState State, DateTime CreatedAt)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`State` [HeroRequestState](DndMcpAICsharpFun.Domain.HeroRequestState.md)

`CreatedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_OwnHeroRequest_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Features_Campaigns_OwnHeroRequest_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_OwnHeroRequest_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_OwnHeroRequest_State"></a> State

```csharp
public HeroRequestState State { get; init; }
```

#### Property Value

 [HeroRequestState](DndMcpAICsharpFun.Domain.HeroRequestState.md)

