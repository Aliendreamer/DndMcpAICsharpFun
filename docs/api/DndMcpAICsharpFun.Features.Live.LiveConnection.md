# <a id="DndMcpAICsharpFun_Features_Live_LiveConnection"></a> Class LiveConnection

Namespace: [DndMcpAICsharpFun.Features.Live](DndMcpAICsharpFun.Features.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

One open hub connection: who it is, which campaigns it joined, and how to close it.

```csharp
public sealed class LiveConnection
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveConnection](DndMcpAICsharpFun.Features.Live.LiveConnection.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnection__ctor_System_String_System_Int64_System_Boolean_System_Action_DndMcpAICsharpFun_Features_Auth_ViewAs_ViewInfo_System_String_"></a> LiveConnection\(string, long, bool, Action, ViewInfo?, string?\)

One open hub connection: who it is, which campaigns it joined, and how to close it.

```csharp
public LiveConnection(string connectionId, long userId, bool isAdmin, Action abort, ViewInfo? view = null, string? subject = null)
```

#### Parameters

`connectionId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`isAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`abort` [Action](https://learn.microsoft.com/dotnet/api/system.action)

`view` [ViewInfo](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewInfo.md)?

`subject` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnection_ConnectionId"></a> ConnectionId

```csharp
public string ConnectionId { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnection_IsAdmin"></a> IsAdmin

```csharp
public bool IsAdmin { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnection_Subject"></a> Subject

The user's Keycloak subject, for checking that an admin still is one.

```csharp
public string? Subject { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnection_UserId"></a> UserId

```csharp
public long UserId { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnection_View"></a> View

The look-only view this connection belongs to (`UserId` is then the viewed user), or null.

```csharp
public ViewInfo? View { get; }
```

#### Property Value

 [ViewInfo](DndMcpAICsharpFun.Features.Auth.ViewAs.ViewInfo.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Live_LiveConnection_Abort"></a> Abort\(\)

```csharp
public void Abort()
```

