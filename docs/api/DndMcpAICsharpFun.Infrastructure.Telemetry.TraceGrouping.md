# <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGrouping"></a> Class TraceGrouping

Namespace: [DndMcpAICsharpFun.Infrastructure.Telemetry](DndMcpAICsharpFun.Infrastructure.Telemetry.md)  
Assembly: DndMcpAICsharpFun.dll  

How Langfuse groups a trace: the session, the user and the tags.

```csharp
public sealed record TraceGrouping : IEquatable<TraceGrouping>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TraceGrouping](DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGrouping.md)

#### Implements

[IEquatable<TraceGrouping\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGrouping__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Infrastructure_Telemetry_ExperimentContext_"></a> TraceGrouping\(string, string, IReadOnlyList<string\>, ExperimentContext?\)

How Langfuse groups a trace: the session, the user and the tags.

```csharp
public TraceGrouping(string SessionId, string UserId, IReadOnlyList<string> Tags, ExperimentContext? Experiment = null)
```

#### Parameters

`SessionId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`UserId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Tags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Experiment` [ExperimentContext](DndMcpAICsharpFun.Infrastructure.Telemetry.ExperimentContext.md)?

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGrouping_Experiment"></a> Experiment

```csharp
public ExperimentContext? Experiment { get; init; }
```

#### Property Value

 [ExperimentContext](DndMcpAICsharpFun.Infrastructure.Telemetry.ExperimentContext.md)?

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGrouping_SessionId"></a> SessionId

```csharp
public string SessionId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGrouping_Tags"></a> Tags

```csharp
public IReadOnlyList<string> Tags { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGrouping_UserId"></a> UserId

```csharp
public string UserId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

