# <a id="DndMcpAICsharpFun_Features_Admin_BulkAcceptRequest"></a> Class BulkAcceptRequest

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BulkAcceptRequest : IEquatable<BulkAcceptRequest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BulkAcceptRequest](DndMcpAICsharpFun.Features.Admin.BulkAcceptRequest.md)

#### Implements

[IEquatable<BulkAcceptRequest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_BulkAcceptRequest__ctor_System_String_System_String_"></a> BulkAcceptRequest\(string?, string?\)

```csharp
public BulkAcceptRequest(string? Book = null, string? Reason = null)
```

#### Parameters

`Book` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Admin_BulkAcceptRequest_Book"></a> Book

```csharp
public string? Book { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Admin_BulkAcceptRequest_Reason"></a> Reason

```csharp
public string? Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

