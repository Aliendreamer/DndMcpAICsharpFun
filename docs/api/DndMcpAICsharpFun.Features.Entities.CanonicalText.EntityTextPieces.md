# <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityTextPieces"></a> Class EntityTextPieces

Namespace: [DndMcpAICsharpFun.Features.Entities.CanonicalText](DndMcpAICsharpFun.Features.Entities.CanonicalText.md)  
Assembly: DndMcpAICsharpFun.dll  

Cuts an entity's text into pieces the embedding model (512 tokens) and the reranker can read whole.

```csharp
public static class EntityTextPieces
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityTextPieces](DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityTextPieces.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityTextPieces_MaxChars"></a> MaxChars

```csharp
public const int MaxChars = 1500
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityTextPieces_ForEmbedding_System_String_System_String_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityNote__System_Collections_Generic_IEnumerable_System_String__"></a> ForEmbedding\(string, string, string, IReadOnlyList<EntityNote\>?, IEnumerable<string\>\)

What is embedded for an entity: the pieces of its text (with its margin notes) and of every extra text
(a monster's same-named lore). Every piece but the first is headed by the entity's name and type.

```csharp
public static IReadOnlyList<string> ForEmbedding(string name, string type, string canonicalText, IReadOnlyList<EntityNote>? notes, IEnumerable<string> extra)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`type` [string](https://learn.microsoft.com/dotnet/api/system.string)

`canonicalText` [string](https://learn.microsoft.com/dotnet/api/system.string)

`notes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityNote](DndMcpAICsharpFun.Domain.Entities.EntityNote.md)\>?

`extra` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityTextPieces_Matching_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_EntityNote__System_Collections_Generic_IReadOnlyList_System_Single____System_Single___System_Int32_DndMcpAICsharpFun_Features_Entities_CanonicalText_TextPiece_System_Nullable_System_Int32__"></a> Matching\(string, IReadOnlyList<EntityNote\>?, IReadOnlyList<float\[\]\>?, float\[\], int, TextPiece, int?\)

What to show of an entity's text: the pieces whose stored vectors match the question best (the search's own
comparison, piece by piece), best first, then the opening, then the next best, while they fit in
<code class="paramref">maxChars</code>; shown in book order, a gap marked "…". Without piece vectors, a window around
<code class="paramref">fallback</code>.

```csharp
public static string Matching(string text, IReadOnlyList<EntityNote>? notes, IReadOnlyList<float[]>? pieceVectors, float[] question, int maxChars, TextPiece fallback, int? namedAt = null)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`notes` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityNote](DndMcpAICsharpFun.Domain.Entities.EntityNote.md)\>?

`pieceVectors` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\[\]\>?

`question` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`maxChars` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`fallback` [TextPiece](DndMcpAICsharpFun.Features.Entities.CanonicalText.TextPiece.md)

`namedAt` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityTextPieces_Outline_System_String_"></a> Outline\(string\)

One line per piece of <code class="paramref">text</code>, numbered from 1: the headings that start in it,
else its opening words. Lets the model choose the part it needs.

```csharp
public static IReadOnlyList<string> Outline(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityTextPieces_Part_System_String_System_Int32_"></a> Part\(string, int\)

Piece <code class="paramref">number</code> (from 1) of <code class="paramref">text</code>, or null when there is none.

```csharp
public static string? Part(string text, int number)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityTextPieces_Split_System_String_"></a> Split\(string\)

```csharp
public static IReadOnlyList<TextPiece> Split(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[TextPiece](DndMcpAICsharpFun.Features.Entities.CanonicalText.TextPiece.md)\>

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalText_EntityTextPieces_Window_System_String_DndMcpAICsharpFun_Features_Entities_CanonicalText_TextPiece_System_Int32_"></a> Window\(string, TextPiece, int\)

The text itself when it fits, else a run of at most <code class="paramref">maxChars</code> that holds the piece.

```csharp
public static string Window(string text, TextPiece piece, int maxChars)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`piece` [TextPiece](DndMcpAICsharpFun.Features.Entities.CanonicalText.TextPiece.md)

`maxChars` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

