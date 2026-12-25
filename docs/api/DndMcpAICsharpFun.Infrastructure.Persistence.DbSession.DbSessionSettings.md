# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionSettings"></a> Class DbSessionSettings

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

The session setting names and values the row-level security policies read. The only C# home of these strings.

```csharp
public static class DbSessionSettings
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DbSessionSettings](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionSettings.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionSettings_DefaultReadOnly"></a> DefaultReadOnly

The Postgres setting that makes every transaction on the connection refuse changes (SQLSTATE 25006).

```csharp
public const string DefaultReadOnly = "default_transaction_read_only"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionSettings_IsAdmin"></a> IsAdmin

```csharp
public const string IsAdmin = "app.is_admin"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionSettings_Mode"></a> Mode

```csharp
public const string Mode = "app.mode"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionSettings_UserId"></a> UserId

```csharp
public const string UserId = "app.user_id"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionSettings_ViewCheckReason"></a> ViewCheckReason

The system-mode reason of the read that asks whether a view's record is still open.

```csharp
public const string ViewCheckReason = "view-as-check"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionSettings_ViewEndReason"></a> ViewEndReason

The system-mode reason of the code that ends a view; the only caller allowed to write inside a view.

```csharp
public const string ViewEndReason = "view-as-end"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionSettings_ModeValue_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionMode_"></a> ModeValue\(DbSessionMode\)

```csharp
public static string ModeValue(DbSessionMode mode)
```

#### Parameters

`mode` [DbSessionMode](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionMode.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionSettings_OnOff_System_Boolean_"></a> OnOff\(bool\)

```csharp
public static string OnOff(bool value)
```

#### Parameters

`value` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

