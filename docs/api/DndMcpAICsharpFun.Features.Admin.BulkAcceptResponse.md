# <a id="DndMcpAICsharpFun_Features_Admin_BulkAcceptResponse"></a> Class BulkAcceptResponse

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BulkAcceptResponse : IEquatable<BulkAcceptResponse>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BulkAcceptResponse](DndMcpAICsharpFun.Features.Admin.BulkAcceptResponse.md)

#### Implements

[IEquatable<BulkAcceptResponse\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_BulkAcceptResponse__ctor_System_Int32_System_Int32_"></a> BulkAcceptResponse\(int, int\)

```csharp
public BulkAcceptResponse(int Cleared, int Skipped = 0)
```

#### Parameters

`Cleared` [int](https://learn.microsoft.com/dotnet/api/system.int32)

Entities accepted.

`Skipped` [int](https://learn.microsoft.com/dotnet/api/system.int32)

Programmatic entities left untouched — they are reviewed only on the /admin/review page.

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_BulkAcceptResponse_Cleared"></a> Cleared

Entities accepted.

```csharp
public int Cleared { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Admin_BulkAcceptResponse_Skipped"></a> Skipped

Programmatic entities left untouched — they are reviewed only on the /admin/review page.

```csharp
public int Skipped { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

