# <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope"></a> Class TurnScope

Namespace: [DndMcpAICsharpFun.Infrastructure.Telemetry](DndMcpAICsharpFun.Infrastructure.Telemetry.md)  
Assembly: DndMcpAICsharpFun.dll  

A running turn's root span. Disposing stops it and restores the `Current` from before the turn.

```csharp
public sealed class TurnScope : IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TurnScope](DndMcpAICsharpFun.Infrastructure.Telemetry.TurnScope.md)

#### Implements

[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope__ctor_System_Diagnostics_Activity_System_Diagnostics_Activity_"></a> TurnScope\(Activity, Activity?\)

A running turn's root span. Disposing stops it and restores the `Current` from before the turn.

```csharp
public TurnScope(Activity activity, Activity? outer)
```

#### Parameters

`activity` [Activity](https://learn.microsoft.com/dotnet/api/system.diagnostics.activity)

`outer` [Activity](https://learn.microsoft.com/dotnet/api/system.diagnostics.activity)?

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope_Activity"></a> Activity

```csharp
public Activity Activity { get; }
```

#### Property Value

 [Activity](https://learn.microsoft.com/dotnet/api/system.diagnostics.activity)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope_RootSpanId"></a> RootSpanId

The root span's id in hex, the id Langfuse's experiment item points at.

```csharp
public string RootSpanId { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope_TraceId"></a> TraceId

```csharp
public ActivityTraceId TraceId { get; }
```

#### Property Value

 [ActivityTraceId](https://learn.microsoft.com/dotnet/api/system.diagnostics.activitytraceid)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope_Dispose"></a> Dispose\(\)

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope_SetExpectedOutput_System_String_"></a> SetExpectedOutput\(string\)

Root span only: the case's expected answer.

```csharp
public void SetExpectedOutput(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope_SetInput_System_String_"></a> SetInput\(string\)

Root span only: the question, as the experiment item's input.

```csharp
public void SetInput(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope_SetOutput_System_String_"></a> SetOutput\(string\)

Root span only: the answer, as the experiment item's output.

```csharp
public void SetOutput(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TurnScope_SetStatus_System_Diagnostics_ActivityStatusCode_"></a> SetStatus\(ActivityStatusCode\)

```csharp
public void SetStatus(ActivityStatusCode code)
```

#### Parameters

`code` [ActivityStatusCode](https://learn.microsoft.com/dotnet/api/system.diagnostics.activitystatuscode)

