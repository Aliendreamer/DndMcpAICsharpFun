# <a id="DndMcpAICsharpFun_Features_Eval_EvalRun"></a> Class EvalRun

Namespace: [DndMcpAICsharpFun.Features.Eval](DndMcpAICsharpFun.Features.Eval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class EvalRun
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EvalRun](DndMcpAICsharpFun.Features.Eval.EvalRun.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_CaseSetHash"></a> CaseSetHash

```csharp
public string? CaseSetHash { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_Cases"></a> Cases

```csharp
public List<EvalCaseResult> Cases { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[EvalCaseResult](DndMcpAICsharpFun.Features.Eval.EvalCaseResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_Error"></a> Error

```csharp
public string? Error { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_FinishedAt"></a> FinishedAt

```csharp
public DateTimeOffset? FinishedAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_InfraErrors"></a> InfraErrors

```csharp
public int InfraErrors { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_Model"></a> Model

```csharp
public string Model { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_Passed"></a> Passed

```csharp
public int Passed { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_ReportFileName"></a> ReportFileName

```csharp
public string? ReportFileName { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_Set"></a> Set

```csharp
public EvalSet Set { get; set; }
```

#### Property Value

 [EvalSet](DndMcpAICsharpFun.Features.Eval.EvalSet.md)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_Source"></a> Source

```csharp
public EvalRunSource Source { get; set; }
```

#### Property Value

 [EvalRunSource](DndMcpAICsharpFun.Features.Eval.EvalRunSource.md)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_StartedAt"></a> StartedAt

```csharp
public DateTimeOffset StartedAt { get; set; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_StartedByUserId"></a> StartedByUserId

```csharp
public long? StartedByUserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_Status"></a> Status

```csharp
public EvalRunStatus Status { get; set; }
```

#### Property Value

 [EvalRunStatus](DndMcpAICsharpFun.Features.Eval.EvalRunStatus.md)

### <a id="DndMcpAICsharpFun_Features_Eval_EvalRun_Total"></a> Total

```csharp
public int Total { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

