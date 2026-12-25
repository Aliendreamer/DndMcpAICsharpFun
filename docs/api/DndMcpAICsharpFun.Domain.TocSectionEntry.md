# <a id="DndMcpAICsharpFun_Domain_TocSectionEntry"></a> Class TocSectionEntry

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record TocSectionEntry : IEquatable<TocSectionEntry>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TocSectionEntry](DndMcpAICsharpFun.Domain.TocSectionEntry.md)

#### Implements

[IEquatable<TocSectionEntry\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_TocSectionEntry__ctor_System_String_System_Nullable_DndMcpAICsharpFun_Domain_ContentCategory__System_Int32_System_Nullable_System_Int32__"></a> TocSectionEntry\(string, ContentCategory?, int, int?\)

```csharp
public TocSectionEntry(string Title, ContentCategory? Category, int StartPage, int? EndPage = null)
```

#### Parameters

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Category` [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)?

`StartPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`EndPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_TocSectionEntry_Category"></a> Category

```csharp
public ContentCategory? Category { get; init; }
```

#### Property Value

 [ContentCategory](DndMcpAICsharpFun.Domain.ContentCategory.md)?

### <a id="DndMcpAICsharpFun_Domain_TocSectionEntry_EndPage"></a> EndPage

```csharp
public int? EndPage { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_TocSectionEntry_StartPage"></a> StartPage

```csharp
public int StartPage { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_TocSectionEntry_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

