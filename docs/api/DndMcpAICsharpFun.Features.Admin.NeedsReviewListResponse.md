# <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewListResponse"></a> Class NeedsReviewListResponse

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record NeedsReviewListResponse : IEquatable<NeedsReviewListResponse>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NeedsReviewListResponse](DndMcpAICsharpFun.Features.Admin.NeedsReviewListResponse.md)

#### Implements

[IEquatable<NeedsReviewListResponse\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewListResponse__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Admin_NeedsReviewItem__System_Int32_System_Collections_Generic_IReadOnlyList_System_String__"></a> NeedsReviewListResponse\(IReadOnlyList<NeedsReviewItem\>, int, IReadOnlyList<string\>\)

```csharp
public NeedsReviewListResponse(IReadOnlyList<NeedsReviewItem> Items, int Total, IReadOnlyList<string> Unreadable)
```

#### Parameters

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NeedsReviewItem](DndMcpAICsharpFun.Features.Admin.NeedsReviewItem.md)\>

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Unreadable` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

Books whose file can't be read, so their entries are missing from the list.

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewListResponse_Items"></a> Items

```csharp
public IReadOnlyList<NeedsReviewItem> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NeedsReviewItem](DndMcpAICsharpFun.Features.Admin.NeedsReviewItem.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewListResponse_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_NeedsReviewListResponse_Unreadable"></a> Unreadable

Books whose file can't be read, so their entries are missing from the list.

```csharp
public IReadOnlyList<string> Unreadable { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

