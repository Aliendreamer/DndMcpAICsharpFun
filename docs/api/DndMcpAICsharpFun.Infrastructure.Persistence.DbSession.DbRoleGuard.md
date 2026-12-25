# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbRoleGuard"></a> Class DbRoleGuard

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

Startup check: the runtime login must be a plain role, or row-level security would not apply to it.

```csharp
public static class DbRoleGuard
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DbRoleGuard](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbRoleGuard.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbRoleGuard_EnsureSafeAsync_DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_System_Threading_CancellationToken_"></a> EnsureSafeAsync\(PostgresOptions, CancellationToken\)

Settings checks plus the <code>pg_roles</code> checks; run after migrating.

```csharp
public static Task EnsureSafeAsync(PostgresOptions options, CancellationToken ct)
```

#### Parameters

`options` [PostgresOptions](DndMcpAICsharpFun.Infrastructure.Postgres.PostgresOptions.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbRoleGuard_EnsureSettings_DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_"></a> EnsureSettings\(PostgresOptions\)

The settings checks that need no database; run them before migrating so bad settings fail clearly.

```csharp
public static void EnsureSettings(PostgresOptions options)
```

#### Parameters

`options` [PostgresOptions](DndMcpAICsharpFun.Infrastructure.Postgres.PostgresOptions.md)

