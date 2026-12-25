# <a id="DndMcpAICsharpFun_Features_Library_LibraryBook"></a> Class LibraryBook

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record LibraryBook : IEquatable<LibraryBook>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LibraryBook](DndMcpAICsharpFun.Features.Library.LibraryBook.md)

#### Implements

[IEquatable<LibraryBook\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Library_LibraryBook__ctor_System_String_System_String_DndMcpAICsharpFun_Features_Library_LibraryGroup_"></a> LibraryBook\(string, string, LibraryGroup\)

```csharp
public LibraryBook(string Key, string Title, LibraryGroup Group)
```

#### Parameters

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Group` [LibraryGroup](DndMcpAICsharpFun.Features.Library.LibraryGroup.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Library_LibraryBook_Group"></a> Group

```csharp
public LibraryGroup Group { get; init; }
```

#### Property Value

 [LibraryGroup](DndMcpAICsharpFun.Features.Library.LibraryGroup.md)

### <a id="DndMcpAICsharpFun_Features_Library_LibraryBook_Key"></a> Key

```csharp
public string Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Library_LibraryBook_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

