# <a id="DndMcpAICsharpFun_Features_Chat_PersonaProvider"></a> Class PersonaProvider

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Resolves and caches the active persona text from the configured personas directory.
Falls back to a built-in default when the configured persona file is absent or empty,
so chat never runs without a system prompt.

```csharp
public sealed class PersonaProvider
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PersonaProvider](DndMcpAICsharpFun.Features.Chat.PersonaProvider.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Chat_PersonaProvider__ctor_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Chat_ChatPersonaOptions__"></a> PersonaProvider\(IOptions<ChatPersonaOptions\>\)

```csharp
public PersonaProvider(IOptions<ChatPersonaOptions> options)
```

#### Parameters

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[ChatPersonaOptions](DndMcpAICsharpFun.Features.Chat.ChatPersonaOptions.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Chat_PersonaProvider_DefaultPersonaText"></a> DefaultPersonaText

Built-in fallback used when the persona file is missing or empty.

```csharp
public const string DefaultPersonaText = "You are a knowledgeable D&D 5e companion. Help the user with rules, lore, character building, and encounter advice. Always base rules answers on the official source books when possible, and clearly state when you are unsure."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_PersonaProvider_GetPersonaText"></a> GetPersonaText\(\)

Returns the active persona text. The result is cached after the first call.

```csharp
public string GetPersonaText()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

