# <a id="DndMcpAICsharpFun_Features_Chat_ToolCallTrace"></a> Class ToolCallTrace

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ToolCallTrace : IEquatable<ToolCallTrace>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ToolCallTrace](DndMcpAICsharpFun.Features.Chat.ToolCallTrace.md)

#### Implements

[IEquatable<ToolCallTrace\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_ToolCallTrace__ctor_System_String_System_String_System_String_System_String_System_Boolean_"></a> ToolCallTrace\(string, string, string?, string?, bool\)

```csharp
public ToolCallTrace(string Name, string ArgumentsJson, string? Result, string? Error, bool ByApp = false)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ArgumentsJson` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Result` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Error` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ByApp` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

The chat made this call itself, because the model answered a question without any.

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_ToolCallTrace_ArgumentsJson"></a> ArgumentsJson

```csharp
public string ArgumentsJson { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_ToolCallTrace_ByApp"></a> ByApp

The chat made this call itself, because the model answered a question without any.

```csharp
public bool ByApp { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Chat_ToolCallTrace_Error"></a> Error

```csharp
public string? Error { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Chat_ToolCallTrace_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_ToolCallTrace_Result"></a> Result

```csharp
public string? Result { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

