# <a id="DndMcpAICsharpFun_Domain_HeroWithCampaign"></a> Class HeroWithCampaign

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HeroWithCampaign : IEquatable<HeroWithCampaign>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroWithCampaign](DndMcpAICsharpFun.Domain.HeroWithCampaign.md)

#### Implements

[IEquatable<HeroWithCampaign\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_HeroWithCampaign__ctor_DndMcpAICsharpFun_Domain_Hero_System_String_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion__"></a> HeroWithCampaign\(Hero, string?, DndVersion?\)

```csharp
public HeroWithCampaign(Hero Hero, string? CampaignName, DndVersion? Edition = null)
```

#### Parameters

`Hero` [Hero](DndMcpAICsharpFun.Domain.Hero.md)

`CampaignName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_HeroWithCampaign_CampaignName"></a> CampaignName

```csharp
public string? CampaignName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_HeroWithCampaign_Edition"></a> Edition

```csharp
public DndVersion? Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

### <a id="DndMcpAICsharpFun_Domain_HeroWithCampaign_Hero"></a> Hero

```csharp
public Hero Hero { get; init; }
```

#### Property Value

 [Hero](DndMcpAICsharpFun.Domain.Hero.md)

