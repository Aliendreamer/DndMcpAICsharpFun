# <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewListItem"></a> Class ReviewListItem

Namespace: [DndMcpAICsharpFun.Features.Admin.Review](DndMcpAICsharpFun.Features.Admin.Review.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ReviewListItem : IEquatable<ReviewListItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ReviewListItem](DndMcpAICsharpFun.Features.Admin.Review.ReviewListItem.md)

#### Implements

[IEquatable<ReviewListItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewListItem__ctor_System_String_System_String_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_System_Nullable_System_Int32__System_Boolean_System_Collections_Generic_IReadOnlyList_System_String__"></a> ReviewListItem\(string, string, EntityType, string, int?, bool, IReadOnlyList<string\>\)

```csharp
public ReviewListItem(string Id, string Name, EntityType Type, string BookSlug, int? Page, bool Flagged, IReadOnlyList<string> FailedReasons)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`BookSlug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Flagged` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`FailedReasons` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewListItem_BookSlug"></a> BookSlug

```csharp
public string BookSlug { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewListItem_FailedReasons"></a> FailedReasons

```csharp
public IReadOnlyList<string> FailedReasons { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewListItem_Flagged"></a> Flagged

```csharp
public bool Flagged { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewListItem_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewListItem_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewListItem_Page"></a> Page

```csharp
public int? Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewListItem_Type"></a> Type

```csharp
public EntityType Type { get; init; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

