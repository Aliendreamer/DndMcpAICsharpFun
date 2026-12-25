# <a id="DndMcpAICsharpFun_Domain_BastionHero"></a> Class BastionHero

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

Link between a Bastion and a contributing hero.

```csharp
public sealed record BastionHero : IEquatable<BastionHero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionHero](DndMcpAICsharpFun.Domain.BastionHero.md)

#### Implements

[IEquatable<BastionHero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_BastionHero__ctor_System_Int64_System_Int64_"></a> BastionHero\(long, long\)

Link between a Bastion and a contributing hero.

```csharp
public BastionHero(long BastionId, long HeroId)
```

#### Parameters

`BastionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Properties

### <a id="DndMcpAICsharpFun_Domain_BastionHero_BastionId"></a> BastionId

```csharp
public long BastionId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_BastionHero_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

