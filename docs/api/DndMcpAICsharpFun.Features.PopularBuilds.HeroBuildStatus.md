# <a id="DndMcpAICsharpFun_Features_PopularBuilds_HeroBuildStatus"></a> Class HeroBuildStatus

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HeroBuildStatus : IEquatable<HeroBuildStatus>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroBuildStatus](DndMcpAICsharpFun.Features.PopularBuilds.HeroBuildStatus.md)

#### Implements

[IEquatable<HeroBuildStatus\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_HeroBuildStatus__ctor_DndMcpAICsharpFun_Domain_PopularBuild_DndMcpAICsharpFun_Features_PopularBuilds_BuildState_System_Nullable_System_Int32__"></a> HeroBuildStatus\(PopularBuild, BuildState, int?\)

```csharp
public HeroBuildStatus(PopularBuild Build, BuildState State, int? OffSince)
```

#### Parameters

`Build` [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

`State` [BuildState](DndMcpAICsharpFun.Features.PopularBuilds.BuildState.md)

`OffSince` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

Lowest character level off build; null when on build or the edition differs.

## Properties

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_HeroBuildStatus_Build"></a> Build

```csharp
public PopularBuild Build { get; init; }
```

#### Property Value

 [PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_HeroBuildStatus_OffSince"></a> OffSince

Lowest character level off build; null when on build or the edition differs.

```csharp
public int? OffSince { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_HeroBuildStatus_State"></a> State

```csharp
public BuildState State { get; init; }
```

#### Property Value

 [BuildState](DndMcpAICsharpFun.Features.PopularBuilds.BuildState.md)

