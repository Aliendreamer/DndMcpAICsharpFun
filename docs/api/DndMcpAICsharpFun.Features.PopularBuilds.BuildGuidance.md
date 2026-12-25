# <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildGuidance"></a> Class BuildGuidance

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BuildGuidance : IEquatable<BuildGuidance>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildGuidance](DndMcpAICsharpFun.Features.PopularBuilds.BuildGuidance.md)

#### Implements

[IEquatable<BuildGuidance\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildGuidance__ctor_DndMcpAICsharpFun_Domain_PopularBuild_DndMcpAICsharpFun_Domain_ProgressionStep_"></a> BuildGuidance\(PopularBuild, ProgressionStep?\)

```csharp
public BuildGuidance(PopularBuild Build, ProgressionStep? Row)
```

#### Parameters

`Build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`Row` [ProgressionStep](DndMcpAICsharpFun.Domain.ProgressionStep.md)?

Null means the build has no guidance for this level.

## Properties

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildGuidance_Build"></a> Build

```csharp
public PopularBuild Build { get; init; }
```

#### Property Value

 [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildGuidance_Row"></a> Row

Null means the build has no guidance for this level.

```csharp
public ProgressionStep? Row { get; init; }
```

#### Property Value

 [ProgressionStep](DndMcpAICsharpFun.Domain.ProgressionStep.md)?

