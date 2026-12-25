# <a id="DndMcpAICsharpFun_Features_Admin_EvalMessage"></a> Class EvalMessage

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

One prior chat message; Role is "user" or "assistant".

```csharp
public sealed record EvalMessage : IEquatable<EvalMessage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EvalMessage](DndMcpAICsharpFun.Features.Admin.EvalMessage.md)

#### Implements

[IEquatable<EvalMessage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_EvalMessage__ctor_System_String_System_String_"></a> EvalMessage\(string, string\)

One prior chat message; Role is "user" or "assistant".

```csharp
public EvalMessage(string Role, string Text)
```

#### Parameters

`Role` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_EvalMessage_Role"></a> Role

```csharp
public string Role { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_EvalMessage_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

