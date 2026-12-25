# <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing"></a> Class TurnTracing

Namespace: [DndMcpAICsharpFun.Infrastructure.Telemetry](DndMcpAICsharpFun.Infrastructure.Telemetry.md)  
Assembly: DndMcpAICsharpFun.dll  

One trace per question. `StartTurn` opens a new root span on the AI source and keeps its grouping in an
`AsyncLocal` until it is disposed, so `TraceGroupingProcessor` can stamp it on every child span.

```csharp
public static class TurnTracing
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TurnTracing](DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_ExperimentDatasetIdKey"></a> ExperimentDatasetIdKey

```csharp
public const string ExperimentDatasetIdKey = "langfuse.experiment.dataset.id"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_ExperimentIdKey"></a> ExperimentIdKey

```csharp
public const string ExperimentIdKey = "langfuse.experiment.id"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_ExperimentItemExpectedOutputKey"></a> ExperimentItemExpectedOutputKey

```csharp
public const string ExperimentItemExpectedOutputKey = "langfuse.experiment.item.expected_output"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_ExperimentItemIdKey"></a> ExperimentItemIdKey

```csharp
public const string ExperimentItemIdKey = "langfuse.experiment.item.id"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_ExperimentItemRootKey"></a> ExperimentItemRootKey

```csharp
public const string ExperimentItemRootKey = "langfuse.experiment.item.root_observation_id"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_ExperimentNameKey"></a> ExperimentNameKey

```csharp
public const string ExperimentNameKey = "langfuse.experiment.name"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_ObservationInputKey"></a> ObservationInputKey

```csharp
public const string ObservationInputKey = "langfuse.observation.input"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_ObservationOutputKey"></a> ObservationOutputKey

```csharp
public const string ObservationOutputKey = "langfuse.observation.output"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_ObservationTypeKey"></a> ObservationTypeKey

```csharp
public const string ObservationTypeKey = "langfuse.observation.type"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_SessionKey"></a> SessionKey

```csharp
public const string SessionKey = "langfuse.session.id"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_TagsKey"></a> TagsKey

```csharp
public const string TagsKey = "langfuse.trace.tags"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_TraceNameKey"></a> TraceNameKey

```csharp
public const string TraceNameKey = "langfuse.trace.name"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_UserKey"></a> UserKey

```csharp
public const string UserKey = "langfuse.user.id"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_Current"></a> Current

The grouping of the turn running in this async flow; null once the turn's root span has stopped.

```csharp
public static TraceGrouping? Current { get; }
```

#### Property Value

 [TraceGrouping](DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGrouping.md)?

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_CurrentTraceName"></a> CurrentTraceName

The trace name of the turn running in this async flow; null once its root span has stopped.

```csharp
public static string? CurrentTraceName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_Chat_System_Nullable_System_Int64__System_DateTimeOffset_"></a> Chat\(long?, DateTimeOffset\)

Chat grouping; a null user is <code>unknown</code>.

```csharp
public static TraceGrouping Chat(long? userId, DateTimeOffset now)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`now` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

#### Returns

 [TraceGrouping](DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGrouping.md)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_Eval_System_String_System_String_System_String_System_Int64_"></a> Eval\(string, string, string, long\)

```csharp
public static TraceGrouping Eval(string session, string caseId, string set, long userId)
```

#### Parameters

`session` [string](https://learn.microsoft.com/dotnet/api/system.string)

`caseId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`set` [string](https://learn.microsoft.com/dotnet/api/system.string)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [TraceGrouping](DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGrouping.md)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnTracing_StartTurn_System_String_System_String_DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGrouping_System_Boolean_"></a> StartTurn\(string, string, TraceGrouping, bool\)

Null when nothing listens to the AI source. Dispose the result to end the turn. The trace is named after the
question only when <code class="paramref">includeText</code> (the sensitive-data switch) is on; otherwise after the span.
The span is a true root: the ambient `Current` is set aside while it starts and put back on dispose.

```csharp
public static TurnScope? StartTurn(string spanName, string question, TraceGrouping grouping, bool includeText)
```

#### Parameters

`spanName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

`grouping` [TraceGrouping](DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGrouping.md)

`includeText` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [TurnScope](DndMcpAICsharpFun.Infrastructure.Telemetry.TurnScope.md)?

