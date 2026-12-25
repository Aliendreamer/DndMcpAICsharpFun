# <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext"></a> Class BastionContext

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

A loaded Bastion with its working copy: pages edit `Draft` through `BastionService`
and the plan follows; `Saved` is what the database holds.

```csharp
public sealed class BastionContext
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionContext](DndMcpAICsharpFun.Features.Bastions.BastionContext.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_CampaignName"></a> CampaignName

```csharp
public string? CampaignName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_Contributors"></a> Contributors

```csharp
public IReadOnlyList<ContributorFacts> Contributors { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ContributorFacts](DndMcpAICsharpFun.Features.Bastions.ContributorFacts.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_Dirty"></a> Dirty

True when the working copy differs from what is saved.

```csharp
public bool Dirty { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_Draft"></a> Draft

```csharp
public Bastion Draft { get; }
```

#### Property Value

 [Bastion](DndMcpAICsharpFun.Domain.Bastion.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_Facilities"></a> Facilities

```csharp
public IReadOnlyList<FacilityData> Facilities { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_FunMode"></a> FunMode

```csharp
public bool FunMode { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_Heroes"></a> Heroes

```csharp
public IReadOnlyList<LinkedHero> Heroes { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LinkedHero](DndMcpAICsharpFun.Features.Bastions.LinkedHero.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_Plan"></a> Plan

```csharp
public BastionPlan Plan { get; }
```

#### Property Value

 [BastionPlan](DndMcpAICsharpFun.Features.Bastions.BastionPlan.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_Rules"></a> Rules

```csharp
public BastionRules Rules { get; }
```

#### Property Value

 [BastionRules](DndMcpAICsharpFun.Features.Bastions.BastionRules.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_Saved"></a> Saved

```csharp
public Bastion Saved { get; }
```

#### Property Value

 [Bastion](DndMcpAICsharpFun.Domain.Bastion.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_TurnsEnabled"></a> TurnsEnabled

True only when the Bastion has a 2024 campaign ticked "uses Bastions" and at least one linked hero that
contributes (the Turns tab needs it).

```csharp
public bool TurnsEnabled { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_TurnsHint"></a> TurnsHint

Why turns are not available (null when they are, or when the Bastion has no campaign).

```csharp
public string? TurnsHint { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionContext_Facility_System_String_"></a> Facility\(string\)

```csharp
public FacilityData? Facility(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)?

