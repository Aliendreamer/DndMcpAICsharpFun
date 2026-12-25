# <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnRequest"></a> Class EvalTurnRequest

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record EvalTurnRequest : IEquatable<EvalTurnRequest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EvalTurnRequest](DndMcpAICsharpFun.Features.Admin.EvalTurnRequest.md)

#### Implements

[IEquatable<EvalTurnRequest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnRequest__ctor_System_String_System_Boolean_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Admin_EvalMessage__System_String_System_String_System_String_"></a> EvalTurnRequest\(string, bool, IReadOnlyList<EvalMessage\>?, string?, string?, string?\)

```csharp
public EvalTurnRequest(string Prompt, bool AllowWebSearch = false, IReadOnlyList<EvalMessage>? Messages = null, string? Session = null, string? CaseId = null, string? Set = null)
```

#### Parameters

`Prompt` [string](https://learn.microsoft.com/dotnet/api/system.string)

`AllowWebSearch` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Messages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EvalMessage](DndMcpAICsharpFun.Features.Admin.EvalMessage.md)\>?

`Session` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`CaseId` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Set` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnRequest_AllowWebSearch"></a> AllowWebSearch

```csharp
public bool AllowWebSearch { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnRequest_CaseId"></a> CaseId

```csharp
public string? CaseId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnRequest_Messages"></a> Messages

```csharp
public IReadOnlyList<EvalMessage>? Messages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EvalMessage](DndMcpAICsharpFun.Features.Admin.EvalMessage.md)\>?

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnRequest_Prompt"></a> Prompt

```csharp
public string Prompt { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnRequest_Session"></a> Session

```csharp
public string? Session { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_EvalTurnRequest_Set"></a> Set

```csharp
public string? Set { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

