# <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsListItem"></a> Class ViewAsListItem

Namespace: [DndMcpAICsharpFun.Features.Auth.ViewAs](DndMcpAICsharpFun.Features.Auth.ViewAs.md)  
Assembly: DndMcpAICsharpFun.dll  

One row of the admin's recent-views list. An open view past the limit is shown as ended by the time limit.

```csharp
public sealed record ViewAsListItem : IEquatable<ViewAsListItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ViewAsListItem](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewAsListItem.md)

#### Implements

[IEquatable<ViewAsListItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsListItem__ctor_System_Int64_System_String_System_String_System_DateTimeOffset_System_Nullable_System_DateTimeOffset__System_Nullable_DndMcpAICsharpFun_Domain_ViewEndReason__"></a> ViewAsListItem\(long, string, string, DateTimeOffset, DateTimeOffset?, ViewEndReason?\)

One row of the admin's recent-views list. An open view past the limit is shown as ended by the time limit.

```csharp
public ViewAsListItem(long Id, string Admin, string Target, DateTimeOffset StartedAt, DateTimeOffset? EndedAt, ViewEndReason? Reason)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Admin` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Target` [string](https://learn.microsoft.com/dotnet/api/system.string)

`StartedAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

`EndedAt` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

`Reason` [ViewEndReason](DndMcpAICsharpFun.Domain.ViewEndReason.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsListItem_Admin"></a> Admin

```csharp
public string Admin { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsListItem_EndedAt"></a> EndedAt

```csharp
public DateTimeOffset? EndedAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsListItem_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsListItem_Reason"></a> Reason

```csharp
public ViewEndReason? Reason { get; init; }
```

#### Property Value

 [ViewEndReason](DndMcpAICsharpFun.Domain.ViewEndReason.md)?

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsListItem_StartedAt"></a> StartedAt

```csharp
public DateTimeOffset StartedAt { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)

### <a id="DndMcpAICsharpFun_Features_Auth_ViewAs_ViewAsListItem_Target"></a> Target

```csharp
public string Target { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

