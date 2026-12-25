# <a id="DndMcpAICsharpFun_Features_Mcp_EditionError"></a> Class EditionError

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

The edition is missing (required tool) or invalid; `Message` is the tool-error text.

```csharp
public sealed record EditionError : IEquatable<EditionError>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EditionError](DndMcpAICsharpFun.Features.Mcp.EditionError.md)

#### Implements

[IEquatable<EditionError\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Mcp_EditionError__ctor_System_String_"></a> EditionError\(string\)

The edition is missing (required tool) or invalid; `Message` is the tool-error text.

```csharp
public EditionError(string Message)
```

#### Parameters

`Message` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Mcp_EditionError_Message"></a> Message

```csharp
public string Message { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

