# <a id="DndMcpAICsharpFun_Features_Library_BookSpread"></a> Class BookSpread

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

Page arithmetic for the reader: which PDF pages share a screen and where a turn lands.
Page 1 (the cover) is alone; otherwise the left page is the one whose printed number
(<code>pdfPage - offset</code>) is even, as in a printed book.

```csharp
public static class BookSpread
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookSpread](DndMcpAICsharpFun.Features.Library.BookSpread.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Library_BookSpread_Clamp_System_Int32_System_Int32_"></a> Clamp\(int, int\)

The page forced into 1..<code class="paramref">pageCount</code>.

```csharp
public static int Clamp(int pdfPage, int pageCount)
```

#### Parameters

`pdfPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`pageCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Library_BookSpread_Pages_System_Int32_System_Int32_System_Int32_"></a> Pages\(int, int, int\)

The 1 or 2 PDF pages shown together, left first. A partner that is the cover or past the end is left out.

```csharp
public static IReadOnlyList<int> Pages(int pdfPage, int pageCount, int offset)
```

#### Parameters

`pdfPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`pageCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`offset` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Library_BookSpread_Turn_System_Int32_System_Int32_System_Int32_System_Int32_System_Boolean_"></a> Turn\(int, int, int, int, bool\)

The first page of the spread (or the page, when <code class="paramref">single</code>) reached by turning
forward (<code class="paramref">direction</code> above 0) or back; the page itself when there is nowhere to go.

```csharp
public static int Turn(int pdfPage, int pageCount, int offset, int direction, bool single)
```

#### Parameters

`pdfPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`pageCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`offset` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`direction` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`single` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

