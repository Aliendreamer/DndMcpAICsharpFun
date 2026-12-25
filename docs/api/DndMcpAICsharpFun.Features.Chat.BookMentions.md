# <a id="DndMcpAICsharpFun_Features_Chat_BookMentions"></a> Class BookMentions

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Recognises which catalog books a piece of text names: a book key as a whole word, a full display
name, or a common alias ("xanathars", "tome of foes"). Case-insensitive; apostrophes are ignored.

```csharp
public static class BookMentions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookMentions](DndMcpAICsharpFun.Features.Chat.BookMentions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_BookMentions_Find_System_String_"></a> Find\(string\)

Catalog books the text names, in catalog order, distinct.

```csharp
public static IReadOnlyList<BookInfo> Find(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookInfo](DndMcpAICsharpFun.Features.Retrieval.BookInfo.md)\>

### <a id="DndMcpAICsharpFun_Features_Chat_BookMentions_Resolve_System_String_"></a> Resolve\(string\)

The catalog entry whose key or display name equals the text, case-insensitive; null when none.

```csharp
public static BookInfo? Resolve(string sourceBook)
```

#### Parameters

`sourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [BookInfo](DndMcpAICsharpFun.Features.Retrieval.BookInfo.md)?

### <a id="DndMcpAICsharpFun_Features_Chat_BookMentions_Title_DndMcpAICsharpFun_Features_Retrieval_BookInfo_"></a> Title\(BookInfo\)

The book's human title.

```csharp
public static string Title(BookInfo book)
```

#### Parameters

`book` [BookInfo](DndMcpAICsharpFun.Features.Retrieval.BookInfo.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

