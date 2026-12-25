# <a id="DndMcpAICsharpFun_Features_Chat_ChatPersonaOptions"></a> Class ChatPersonaOptions

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class ChatPersonaOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatPersonaOptions](DndMcpAICsharpFun.Features.Chat.ChatPersonaOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Chat_ChatPersonaOptions_Persona"></a> Persona

Name of the active persona file (without extension). Corresponds to
<code>&lt;PersonasDirectory&gt;/&lt;Persona&gt;.md</code>. Defaults to "companion".

```csharp
public string Persona { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_ChatPersonaOptions_PersonasDirectory"></a> PersonasDirectory

Directory (relative to the working directory) that contains the persona
Markdown files. Defaults to "Config/personas".

```csharp
public string PersonasDirectory { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

