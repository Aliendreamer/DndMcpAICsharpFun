# <a id="DndMcpAICsharpFun_Features_Combat_Live_RerollsReply"></a> Class RerollsReply

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The entries with an unused allowance, and the entries the DM can still allow (the actor's latest player rolls).

```csharp
public sealed record RerollsReply : IEquatable<RerollsReply>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RerollsReply](DndMcpAICsharpFun.Features.Combat.Live.RerollsReply.md)

#### Implements

[IEquatable<RerollsReply\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RerollsReply__ctor_System_Collections_Generic_IReadOnlySet_System_Int64__System_Collections_Generic_IReadOnlySet_System_Int64__"></a> RerollsReply\(IReadOnlySet<long\>, IReadOnlySet<long\>\)

The entries with an unused allowance, and the entries the DM can still allow (the actor's latest player rolls).

```csharp
public RerollsReply(IReadOnlySet<long> Allowed, IReadOnlySet<long> Allowable)
```

#### Parameters

`Allowed` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`Allowable` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RerollsReply_Allowable"></a> Allowable

```csharp
public IReadOnlySet<long> Allowable { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RerollsReply_Allowed"></a> Allowed

```csharp
public IReadOnlySet<long> Allowed { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

