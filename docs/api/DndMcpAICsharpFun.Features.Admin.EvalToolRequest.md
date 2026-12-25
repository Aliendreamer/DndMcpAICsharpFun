# <a id="DndMcpAICsharpFun_Features_Admin_EvalToolRequest"></a> Class EvalToolRequest

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

One chat tool call: the tool's name and its arguments, as the model would send them.

```csharp
public sealed record EvalToolRequest : IEquatable<EvalToolRequest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EvalToolRequest](DndMcpAICsharpFun.Features.Admin.EvalToolRequest.md)

#### Implements

[IEquatable<EvalToolRequest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_EvalToolRequest__ctor_System_String_System_Collections_Generic_Dictionary_System_String_System_Text_Json_JsonElement__"></a> EvalToolRequest\(string, Dictionary<string, JsonElement\>?\)

One chat tool call: the tool's name and its arguments, as the model would send them.

```csharp
public EvalToolRequest(string Name, Dictionary<string, JsonElement>? Arguments = null)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Arguments` [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_EvalToolRequest_Arguments"></a> Arguments

```csharp
public Dictionary<string, JsonElement>? Arguments { get; init; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>?

### <a id="DndMcpAICsharpFun_Features_Admin_EvalToolRequest_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

