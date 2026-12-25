# <a id="DndMcpAICsharpFun_Features_Chat_BookChoice"></a> Class BookChoice

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Writes the app's "which book?" question and, once the player answers, the note for the model.

```csharp
public static class BookChoice
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookChoice](DndMcpAICsharpFun.Features.Chat.BookChoice.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_Books_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_EntityVersion__"></a> Books\(IReadOnlyList<EntityVersion\>\)

The books of the versions, resolved from their source names, in catalog order; unknown ones dropped.

```csharp
public static IReadOnlyList<AskedBook> Books(IReadOnlyList<EntityVersion> versions)
```

#### Parameters

`versions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityVersion](DndMcpAICsharpFun.Features.Chat.EntityVersion.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AskedBook](DndMcpAICsharpFun.Features.Chat.AskedBook.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_ChoiceNote_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_ChatMessage__"></a> ChoiceNote\(IReadOnlyList<ChatMessage\>\)

The note for the model when the last user message answers an app book question; otherwise null.

```csharp
public static string? ChoiceNote(IReadOnlyList<ChatMessage> conversation)
```

#### Parameters

`conversation` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<ChatMessage\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_Choose_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_ChatMessage__"></a> Choose\(IReadOnlyList<ChatMessage\>\)

The player's pick when the last user message answers an app book question; otherwise null.

```csharp
public static BookChoice.Choice? Choose(IReadOnlyList<ChatMessage> conversation)
```

#### Parameters

`conversation` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<ChatMessage\>

#### Returns

 [BookChoice](DndMcpAICsharpFun.Features.Chat.BookChoice.md).[Choice](DndMcpAICsharpFun.Features.Chat.BookChoice.Choice.md)?

### <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_IsQuestion_System_String_"></a> IsQuestion\(string?\)

```csharp
public static bool IsQuestion(string? assistantText)
```

#### Parameters

`assistantText` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_Question_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Chat_AskedBook__"></a> Question\(string, IReadOnlyList<AskedBook\>\)

```csharp
public static string Question(string name, IReadOnlyList<AskedBook> books)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`books` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[AskedBook](DndMcpAICsharpFun.Features.Chat.AskedBook.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Chat_BookChoice_WithQuestionRestored_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_ChatMessage__"></a> WithQuestionRestored\(IReadOnlyList<ChatMessage\>\)

The conversation as the model pipeline should read it: when the last message picks a book, that message
becomes the question it answered plus the chosen title; otherwise the conversation itself.

```csharp
public static IReadOnlyList<ChatMessage> WithQuestionRestored(IReadOnlyList<ChatMessage> conversation)
```

#### Parameters

`conversation` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<ChatMessage\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<ChatMessage\>

