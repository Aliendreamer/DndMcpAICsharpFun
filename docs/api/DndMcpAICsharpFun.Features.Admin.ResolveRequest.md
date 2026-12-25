# <a id="DndMcpAICsharpFun_Features_Admin_ResolveRequest"></a> Class ResolveRequest

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ResolveRequest : IEquatable<ResolveRequest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ResolveRequest](DndMcpAICsharpFun.Features.Admin.ResolveRequest.md)

#### Implements

[IEquatable<ResolveRequest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_ResolveRequest__ctor_System_String_System_String_System_Nullable_System_Text_Json_JsonElement__"></a> ResolveRequest\(string, string?, JsonElement?\)

```csharp
public ResolveRequest(string Action, string? Name = null, JsonElement? Fields = null)
```

#### Parameters

`Action` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Fields` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_ResolveRequest_Action"></a> Action

```csharp
public string Action { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_ResolveRequest_Fields"></a> Fields

```csharp
public JsonElement? Fields { get; init; }
```

#### Property Value

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

### <a id="DndMcpAICsharpFun_Features_Admin_ResolveRequest_Name"></a> Name

```csharp
public string? Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

