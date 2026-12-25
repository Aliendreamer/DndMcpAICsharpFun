# <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Refused"></a> Class Refused

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Writes](DndMcpAICsharpFun.Features.Campaigns.Writes.md)  
Assembly: DndMcpAICsharpFun.dll  

The database refused the write, or the row is not there for this user. <code class="paramref">Constraint</code> is set when
a foreign key or a named guard stopped it, which tells it from a refusal by row-level security.

```csharp
public sealed record Refused : IEquatable<Refused>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Refused](DndMcpAICsharpFun.Features.Campaigns.Writes.Refused.md)

#### Implements

[IEquatable<Refused\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Refused__ctor_System_String_"></a> Refused\(string?\)

The database refused the write, or the row is not there for this user. <code class="paramref">Constraint</code> is set when
a foreign key or a named guard stopped it, which tells it from a refusal by row-level security.

```csharp
public Refused(string? Constraint = null)
```

#### Parameters

`Constraint` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Writes_Refused_Constraint"></a> Constraint

```csharp
public string? Constraint { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

