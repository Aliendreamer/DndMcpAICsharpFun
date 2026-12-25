# <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult"></a> Class EvalCaseResult

Namespace: [DndMcpAICsharpFun.Features.Eval](DndMcpAICsharpFun.Features.Eval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class EvalCaseResult
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EvalCaseResult](DndMcpAICsharpFun.Features.Eval.EvalCaseResult.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult_CaseId"></a> CaseId

```csharp
public string CaseId { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult_Category"></a> Category

```csharp
public string Category { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult_Detail"></a> Detail

Serialised, capped list of per-run details (see `EvalDetailCap`).

```csharp
public string? Detail { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult_Outcomes"></a> Outcomes

```csharp
public List<string> Outcomes { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult_Passed"></a> Passed

```csharp
public bool Passed { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult_RunId"></a> RunId

```csharp
public long RunId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult_Tag"></a> Tag

```csharp
public string Tag { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalCaseResult_TraceId"></a> TraceId

The Langfuse trace id (32 hex) of the case's first run; null when the run was not traced.

```csharp
public string? TraceId { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

