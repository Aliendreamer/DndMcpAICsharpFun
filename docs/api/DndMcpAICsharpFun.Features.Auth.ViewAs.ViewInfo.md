# <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewInfo"></a> Class ViewInfo

Namespace: [DndMcpAICsharpFun.Features.Auth.ViewAs](DndMcpAICsharpFun.Features.Auth.ViewAs.md)  
Assembly: DndMcpAICsharpFun.dll  

Who and which record a look-only view belongs to, read from the viewing cookie.

```csharp
public sealed record ViewInfo : IEquatable<ViewInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ViewInfo](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewInfo.md)

#### Implements

[IEquatable<ViewInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewInfo__ctor_System_Int64_System_Int64_System_DateTimeOffset_"></a> ViewInfo\(long, long, DateTimeOffset\)

Who and which record a look-only view belongs to, read from the viewing cookie.

```csharp
public ViewInfo(long AdminId, long ViewId, DateTimeOffset Until)
```

#### Parameters

`AdminId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ViewId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Until` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewInfo_AdminId"></a> AdminId

```csharp
public long AdminId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewInfo_Until"></a> Until

```csharp
public DateTimeOffset Until { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewInfo_ViewId"></a> ViewId

```csharp
public long ViewId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

