# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionState"></a> Class DbSessionState

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

Who the database session acts as: a signed-in user, or system mode (background work).

```csharp
public sealed record DbSessionState : IEquatable<DbSessionState>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DbSessionState](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionState.md)

#### Implements

[IEquatable<DbSessionState\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionState__ctor_System_Nullable_System_Int64__System_Boolean_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionMode_System_Boolean_"></a> DbSessionState\(long?, bool, DbSessionMode, bool\)

Who the database session acts as: a signed-in user, or system mode (background work).

```csharp
public DbSessionState(long? UserId, bool IsAdmin, DbSessionMode Mode, bool ReadOnly = false)
```

#### Parameters

`UserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`IsAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Mode` [DbSessionMode](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionMode.md)

`ReadOnly` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionState_IsAdmin"></a> IsAdmin

```csharp
public bool IsAdmin { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionState_Mode"></a> Mode

```csharp
public DbSessionMode Mode { get; init; }
```

#### Property Value

 [DbSessionMode](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionMode.md)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionState_ReadOnly"></a> ReadOnly

```csharp
public bool ReadOnly { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionState_UserId"></a> UserId

```csharp
public long? UserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

