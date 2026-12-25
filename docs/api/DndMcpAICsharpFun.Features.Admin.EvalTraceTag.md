# <a id="DndMcpAICsharpFun_Features_Admin_EvalTraceTag"></a> Class EvalTraceTag

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

How an eval turn is grouped in Langfuse.

```csharp
public sealed record EvalTraceTag : IEquatable<EvalTraceTag>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EvalTraceTag](DndMcpAICsharpFun.Features.Admin.EvalTraceTag.md)

#### Implements

[IEquatable<EvalTraceTag\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTraceTag__ctor_System_String_System_String_System_String_System_String_"></a> EvalTraceTag\(string, string, string, string?\)

How an eval turn is grouped in Langfuse.

```csharp
public EvalTraceTag(string Session, string CaseId, string Set, string? Expected = null)
```

#### Parameters

`Session` [string](https://learn.microsoft.com/dotnet/api/system.string)

`CaseId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Set` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Expected` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTraceTag_CaseId"></a> CaseId

```csharp
public string CaseId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTraceTag_Expected"></a> Expected

```csharp
public string? Expected { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTraceTag_Session"></a> Session

```csharp
public string Session { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTraceTag_Set"></a> Set

```csharp
public string Set { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

