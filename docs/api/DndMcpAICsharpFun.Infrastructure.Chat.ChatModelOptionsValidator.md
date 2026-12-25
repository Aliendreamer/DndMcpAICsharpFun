# <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptionsValidator"></a> Class ChatModelOptionsValidator

Namespace: [DndMcpAICsharpFun.Infrastructure.Chat](DndMcpAICsharpFun.Infrastructure.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class ChatModelOptionsValidator : IValidateOptions<ChatModelOptions>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChatModelOptionsValidator](DndMcpAICsharpFun.Infrastructure.Chat.ChatModelOptionsValidator.md)

#### Implements

[IValidateOptions<ChatModelOptions\>](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ivalidateoptions\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptionsValidator_Validate_System_String_DndMcpAICsharpFun_Infrastructure_Chat_ChatModelOptions_"></a> Validate\(string?, ChatModelOptions\)

Validates a specified named options instance (or all if <code class="paramref">name</code> is <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a>).

```csharp
public ValidateOptionsResult Validate(string? name, ChatModelOptions options)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The name of the options instance being validated.

`options` [ChatModelOptions](DndMcpAICsharpFun.Infrastructure.Chat.ChatModelOptions.md)

The options instance.

#### Returns

 [ValidateOptionsResult](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.validateoptionsresult)

The `ValidateOptionsResult` result.

