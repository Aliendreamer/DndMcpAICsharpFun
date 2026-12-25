# <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewBooks"></a> Class ReviewBooks

Namespace: [DndMcpAICsharpFun.Features.Admin.Review](DndMcpAICsharpFun.Features.Admin.Review.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ReviewBooks : IEquatable<ReviewBooks>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ReviewBooks](DndMcpAICsharpFun.Features.Admin.Review.ReviewBooks.md)

#### Implements

[IEquatable<ReviewBooks\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewBooks__ctor_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__"></a> ReviewBooks\(IReadOnlyList<string\>, IReadOnlyList<string\>\)

```csharp
public ReviewBooks(IReadOnlyList<string> Slugs, IReadOnlyList<string> Unreadable)
```

#### Parameters

`Slugs` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Unreadable` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

Books whose file can't be read, so their entries are missing from the review.

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewBooks_Slugs"></a> Slugs

```csharp
public IReadOnlyList<string> Slugs { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewBooks_Unreadable"></a> Unreadable

Books whose file can't be read, so their entries are missing from the review.

```csharp
public IReadOnlyList<string> Unreadable { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

