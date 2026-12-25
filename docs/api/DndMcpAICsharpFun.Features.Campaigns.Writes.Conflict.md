# <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Conflict"></a> Class Conflict

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Writes](DndMcpAICsharpFun.Features.Campaigns.Writes.md)  
Assembly: DndMcpAICsharpFun.dll  

A uniqueness rule stopped the write; <code class="paramref">Constraint</code> says which.

```csharp
public sealed record Conflict : IEquatable<Conflict>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Conflict](DndMcpAICsharpFun.Features.Campaigns.Writes.Conflict.md)

#### Implements

[IEquatable<Conflict\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Conflict__ctor_System_String_"></a> Conflict\(string?\)

A uniqueness rule stopped the write; <code class="paramref">Constraint</code> says which.

```csharp
public Conflict(string? Constraint)
```

#### Parameters

`Constraint` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Conflict_Constraint"></a> Constraint

```csharp
public string? Constraint { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

