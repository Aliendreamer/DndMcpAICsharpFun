# <a id="DndMcpAICsharpFun_Features_Retrieval_EditionOrder"></a> Class EditionOrder

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

Edition helpers: the year a `DndVersion` is shown as, and parsing it back.

```csharp
public static class EditionOrder
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EditionOrder](DndMcpAICsharpFun.Features.Retrieval.EditionOrder.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Retrieval_EditionOrder_OtherEditionSlots"></a> OtherEditionSlots

The other edition keeps up to this many of the returned slots (min(2, max(1, topK / 3))).

```csharp
public const int OtherEditionSlots = 2
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_EditionOrder_Parse_System_String_"></a> Parse\(string?\)

Accepts "2014", "2024", "Edition2014", "Edition2024" in any case; null otherwise.

```csharp
public static DndVersion? Parse(string? value)
```

#### Parameters

`value` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

### <a id="DndMcpAICsharpFun_Features_Retrieval_EditionOrder_Prefer__1_System_Collections_Generic_IReadOnlyList___0__DndMcpAICsharpFun_Domain_DndVersion_System_Func___0_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion___System_Func___0_System_Boolean__System_Int32_"></a> Prefer<T\>\(IReadOnlyList<T\>, DndVersion, Func<T, DndVersion?\>, Func<T, bool\>, int\)

The first <code class="paramref">topK</code> hits with the preferred edition (or unknown edition) ahead. The other
edition keeps up to `OtherEditionSlots` of the slots, its best hits in relevance order after the
preferred ones; when it has fewer hits the preferred edition takes the rest. Lore hits keep their
positions but are ordered by edition among themselves (preferred or unknown first), with no reservation.

```csharp
public static IReadOnlyList<T> Prefer<T>(IReadOnlyList<T> hits, DndVersion preferred, Func<T, DndVersion?> edition, Func<T, bool> isLore, int topK)
```

#### Parameters

`hits` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<T\>

`preferred` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`edition` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<T, [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?\>

`isLore` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<T, [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

`topK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<T\>

#### Type Parameters

`T` 

### <a id="DndMcpAICsharpFun_Features_Retrieval_EditionOrder_Tag_System_Nullable_DndMcpAICsharpFun_Domain_DndVersion__System_String_"></a> Tag\(DndVersion?, string?\)

"[2014] text"; the text unchanged when the edition is unknown.

```csharp
public static string Tag(DndVersion? edition, string? text)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)?

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Retrieval_EditionOrder_Year_DndMcpAICsharpFun_Domain_DndVersion_"></a> Year\(DndVersion\)

"2014" or "2024".

```csharp
public static string Year(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

