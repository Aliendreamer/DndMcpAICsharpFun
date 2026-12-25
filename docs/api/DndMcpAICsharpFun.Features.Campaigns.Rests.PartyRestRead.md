# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestRead"></a> Class PartyRestRead

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

One hero as the party card lists it.

```csharp
public sealed record PartyRestRead : IEquatable<PartyRestRead>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PartyRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.PartyRestRead.md)

#### Implements

[IEquatable<PartyRestRead\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestRead__ctor_System_Int64_System_String_DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_"></a> PartyRestRead\(long, string, HeroRestRead\)

One hero as the party card lists it.

```csharp
public PartyRestRead(long HeroId, string Name, HeroRestRead Rest)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Rest` [HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestRead_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestRead_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_PartyRestRead_Rest"></a> Rest

```csharp
public HeroRestRead Rest { get; init; }
```

#### Property Value

 [HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)

