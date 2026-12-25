# <a id="DndMcpAICsharpFun_Features_Mcp_ResolvedEdition"></a> Class ResolvedEdition

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

An edition was resolved for the call.

```csharp
public sealed record ResolvedEdition : IEquatable<ResolvedEdition>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ResolvedEdition](DndMcpAICsharpFun.Features.Mcp.ResolvedEdition.md)

#### Implements

[IEquatable<ResolvedEdition\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Mcp_ResolvedEdition__ctor_DndMcpAICsharpFun_Domain_DndVersion_"></a> ResolvedEdition\(DndVersion\)

An edition was resolved for the call.

```csharp
public ResolvedEdition(DndVersion Edition)
```

#### Parameters

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Mcp_ResolvedEdition_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

