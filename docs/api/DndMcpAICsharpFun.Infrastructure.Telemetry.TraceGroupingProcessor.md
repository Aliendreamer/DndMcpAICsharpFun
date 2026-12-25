# <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGroupingProcessor"></a> Class TraceGroupingProcessor

Namespace: [DndMcpAICsharpFun.Infrastructure.Telemetry](DndMcpAICsharpFun.Infrastructure.Telemetry.md)  
Assembly: DndMcpAICsharpFun.dll  

Copies the running turn's Langfuse grouping onto every span started inside it. A database query gets none, and one
that belongs to no request or turn (a health check, a background save) is not recorded at all: it would be a trace of
its own, thousands a day.

```csharp
public sealed class TraceGroupingProcessor : BaseProcessor<Activity>, IDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
BaseProcessor<Activity\> ← 
[TraceGroupingProcessor](DndMcpAICsharpFun.Infrastructure.Telemetry.TraceGroupingProcessor.md)

#### Implements

[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

#### Inherited Members

BaseProcessor<Activity\>.OnStart\(Activity\), 
BaseProcessor<Activity\>.OnEnd\(Activity\), 
BaseProcessor<Activity\>.ForceFlush\(int\), 
BaseProcessor<Activity\>.Shutdown\(int\), 
BaseProcessor<Activity\>.Dispose\(\), 
BaseProcessor<Activity\>.ToString\(\), 
BaseProcessor<Activity\>.ParentProvider, 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGroupingProcessor_QuerySource"></a> QuerySource

The name Npgsql gives its spans.

```csharp
public const string QuerySource = "Npgsql"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Telemetry_TraceGroupingProcessor_OnStart_System_Diagnostics_Activity_"></a> OnStart\(Activity\)

Called synchronously when a telemetry object is started.

```csharp
public override void OnStart(Activity data)
```

#### Parameters

`data` [Activity](https://learn.microsoft.com/dotnet/api/system.diagnostics.activity)

The started telemetry object.

#### Remarks

This function is called synchronously on the thread which started
the telemetry object. This function should be thread-safe, and
should not block indefinitely or throw exceptions.

