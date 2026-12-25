# <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexJob"></a> Class ReviewReindexJob

Namespace: [DndMcpAICsharpFun.Features.Admin.Review](DndMcpAICsharpFun.Features.Admin.Review.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ReviewReindexJob : IEquatable<ReviewReindexJob>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ReviewReindexJob](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexJob.md)

#### Implements

[IEquatable<ReviewReindexJob\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexJob__ctor_System_String_System_Int32_System_String_System_String_"></a> ReviewReindexJob\(string, int, string, string\)

```csharp
public ReviewReindexJob(string BookSlug, int BookId, string EntityId, string EntityName)
```

#### Parameters

`BookSlug` [string](https://learn.microsoft.com/dotnet/api/system.string)

`BookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`EntityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`EntityName` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexJob_BookId"></a> BookId

```csharp
public int BookId { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexJob_BookSlug"></a> BookSlug

```csharp
public string BookSlug { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexJob_EntityId"></a> EntityId

```csharp
public string EntityId { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexJob_EntityName"></a> EntityName

```csharp
public string EntityName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

