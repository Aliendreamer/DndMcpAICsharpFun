# <a id="DndMcpAICsharpFun_Features_Library_ReaderStart"></a> Class ReaderStart

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

Picks the PDF page the reader opens on.

```csharp
public static class ReaderStart
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ReaderStart](DndMcpAICsharpFun.Features.Library.ReaderStart.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Library_ReaderStart_Page_System_String_System_Nullable_System_Int32__System_Nullable_System_Int32__System_Func_System_Int32_System_Nullable_System_Int32___"></a> Page\(string?, int?, int?, Func<int, int?\>\)

A valid requested printed page wins, then the saved PDF page (clamped to the count when known), then 1.

```csharp
public static int Page(string? requested, int? saved, int? pageCount, Func<int, int?> toPdfPage)
```

#### Parameters

`requested` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The <code>?page=</code> value, a printed page.

`saved` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

The user's saved PDF page.

`pageCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

The PDF's page count; null when unknown.

`toPdfPage` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)?\>

Maps a printed page to a PDF page; null when the book's offset is unknown.

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

