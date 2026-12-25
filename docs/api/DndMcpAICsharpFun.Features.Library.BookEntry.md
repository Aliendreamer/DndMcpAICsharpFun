# <a id="DndMcpAICsharpFun_Features_Library_BookEntry"></a> Class BookEntry

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BookEntry : IEquatable<BookEntry>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookEntry](DndMcpAICsharpFun.Features.Library.BookEntry.md)

#### Implements

[IEquatable<BookEntry\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Library_BookEntry__ctor_System_String_DndMcpAICsharpFun_Domain_Entities_EntityType_System_Int32_"></a> BookEntry\(string, EntityType, int\)

```csharp
public BookEntry(string Name, EntityType Type, int PdfPage)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`PdfPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Library_BookEntry_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Library_BookEntry_PdfPage"></a> PdfPage

```csharp
public int PdfPage { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Library_BookEntry_Type"></a> Type

```csharp
public EntityType Type { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

