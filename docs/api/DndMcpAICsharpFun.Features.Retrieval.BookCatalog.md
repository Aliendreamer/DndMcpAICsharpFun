# <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog"></a> Class BookCatalog

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class BookCatalog
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookCatalog](DndMcpAICsharpFun.Features.Retrieval.BookCatalog.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_All"></a> All

```csharp
public static IReadOnlyList<BookInfo> All { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookInfo](DndMcpAICsharpFun.Features.Retrieval.BookInfo.md)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_DisplayNameToKey"></a> DisplayNameToKey

```csharp
public static IReadOnlyDictionary<string, string> DisplayNameToKey { get; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_DisplayNames"></a> DisplayNames

```csharp
public static IReadOnlySet<string> DisplayNames { get; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_KeyToDisplayName"></a> KeyToDisplayName

```csharp
public static IReadOnlyDictionary<string, string> KeyToDisplayName { get; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_Keys"></a> Keys

```csharp
public static IReadOnlySet<string> Keys { get; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_EditionOf_System_String_"></a> EditionOf\(string?\)

The edition of a book named by key or display name; null when the book is unknown.

```csharp
public static DndVersion? EditionOf(string? sourceBook)
```

#### Parameters

`sourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_PdfPage_System_String_System_Int32_"></a> PdfPage\(string, int\)

The stored (PDF) page for a printed page: the inverse of `PrintedPage`;
null when the book's offset is not known.

```csharp
public static int? PdfPage(string key, int printedPage)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`printedPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_PrintedPage_System_String_System_Nullable_System_Int32__"></a> PrintedPage\(string, int?\)

The page printed in the book for a stored page; null when the book's offset is not known.

```csharp
public static int? PrintedPage(string book, int? storedPage)
```

#### Parameters

`book` [string](https://learn.microsoft.com/dotnet/api/system.string)

A book's key (entities) or display name (prose blocks).

`storedPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_ResolveKey_System_String_"></a> ResolveKey\(string?\)

The catalog key for a book the model or user names: a key in any case ("mtf") or a book name, compared
on its letters with plural/possessive "s" dropped, so "Player's Handbook" finds "PlayerHandbook 2014".
Null for an empty or unknown book.

```csharp
public static string? ResolveKey(string? book)
```

#### Parameters

`book` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_StoredNames_System_String_"></a> StoredNames\(string\)

The names a book's entries may be stored under: its key, or its display name when it was registered without
a 5etools key (Elemental Evil). An unknown book is only itself.

```csharp
public static IReadOnlyList<string> StoredNames(string book)
```

#### Parameters

`book` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_Title_System_String_"></a> Title\(string?\)

The book's printed title for a citation, from a key or a stored display name;
the input itself when the book is unknown. Without it the model guesses titles from keys
(it cited MTF and MPMM as "Monster Manual").

```csharp
public static string? Title(string? book)
```

#### Parameters

`book` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_BookCatalog_ToDisplayNames_System_Collections_Generic_IEnumerable_System_String__"></a> ToDisplayNames\(IEnumerable<string\>\)

Maps stable source keys to their display names for citation/presentation. An unknown
key passes through unchanged (defensive — a scoped key should always be a catalog member).

```csharp
public static IReadOnlyList<string> ToDisplayNames(IEnumerable<string> keys)
```

#### Parameters

`keys` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

