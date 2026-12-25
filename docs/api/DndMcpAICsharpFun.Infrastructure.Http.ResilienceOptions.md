# <a id="DndMcpAICsharpFun_Infrastructure_Http_ResilienceOptions"></a> Class ResilienceOptions

Namespace: [DndMcpAICsharpFun.Infrastructure.Http](DndMcpAICsharpFun.Infrastructure.Http.md)  
Assembly: DndMcpAICsharpFun.dll  

Shared retry and circuit-breaker values for every outgoing HTTP client (see `DndResilience`).

```csharp
public sealed class ResilienceOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ResilienceOptions](DndMcpAICsharpFun.Infrastructure.Http.ResilienceOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Http_ResilienceOptions_Section"></a> Section

```csharp
public const string Section = "Resilience"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Http_ResilienceOptions_BaseDelayMilliseconds"></a> BaseDelayMilliseconds

First retry delay in milliseconds; it doubles on each retry, with jitter.

```csharp
[Range(0, 10000)]
public int BaseDelayMilliseconds { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Http_ResilienceOptions_BreakSeconds"></a> BreakSeconds

```csharp
[Range(0.5, 3600)]
public double BreakSeconds { get; set; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Infrastructure_Http_ResilienceOptions_FailureRatio"></a> FailureRatio

Share of failed calls in the sampling window that opens the breaker.

```csharp
[Range(0.01, 1)]
public double FailureRatio { get; set; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Infrastructure_Http_ResilienceOptions_MaxRetryAttempts"></a> MaxRetryAttempts

Retries after the first try (2 means 3 tries in all).

```csharp
[Range(0, 5)]
public int MaxRetryAttempts { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Http_ResilienceOptions_MinimumThroughput"></a> MinimumThroughput

Calls needed in the sampling window before the breaker can open.

```csharp
[Range(2, 1000)]
public int MinimumThroughput { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Http_ResilienceOptions_SamplingSeconds"></a> SamplingSeconds

```csharp
[Range(0.5, 3600)]
public double SamplingSeconds { get; set; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

