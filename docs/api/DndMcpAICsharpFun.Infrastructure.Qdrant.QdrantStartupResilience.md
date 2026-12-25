# <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantStartupResilience"></a> Class QdrantStartupResilience

Namespace: [DndMcpAICsharpFun.Infrastructure.Qdrant](DndMcpAICsharpFun.Infrastructure.Qdrant.md)  
Assembly: DndMcpAICsharpFun.dll  

The "qdrant-startup" resilience pipeline: Qdrant may still be booting when the host starts.

```csharp
public static class QdrantStartupResilience
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantStartupResilience](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantStartupResilience.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantStartupResilience_MaxAttempts"></a> MaxAttempts

```csharp
public const int MaxAttempts = 10
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantStartupResilience_PipelineKey"></a> PipelineKey

```csharp
public const string PipelineKey = "qdrant-startup"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantStartupResilience_RetryDelay"></a> RetryDelay

```csharp
public static readonly TimeSpan RetryDelay
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantStartupResilience_Configure_Polly_ResiliencePipelineBuilder_System_TimeSpan_"></a> Configure\(ResiliencePipelineBuilder, TimeSpan\)

```csharp
public static void Configure(ResiliencePipelineBuilder builder, TimeSpan delay)
```

#### Parameters

`builder` [ResiliencePipelineBuilder](https://github.com/App\-vNext/Polly/blob/077cf388fc5a85a7f6cd0fdcb2b68d17a898019e/src/Polly.Core/ResiliencePipelineBuilder.cs)

`delay` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

