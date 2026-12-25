# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogHero"></a> Class RestLogHero

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero of a rest's log entry; `Gains` is null until it finishes, and stays so when cancelled.

```csharp
public sealed record RestLogHero : IEquatable<RestLogHero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RestLogHero](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLogHero.md)

#### Implements

[IEquatable<RestLogHero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogHero__ctor_System_Int64_System_String_DndMcpAICsharpFun_Features_Campaigns_Rests_RestLine_"></a> RestLogHero\(long, string, RestLine?\)

A hero of a rest's log entry; `Gains` is null until it finishes, and stays so when cancelled.

```csharp
public RestLogHero(long HeroId, string Name, RestLine? Gains)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Gains` [RestLine](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLine.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogHero_Gains"></a> Gains

```csharp
public RestLine? Gains { get; init; }
```

#### Property Value

 [RestLine](DndMcpAICsharpFun.Features.Campaigns.Rests.RestLine.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogHero_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestLogHero_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

