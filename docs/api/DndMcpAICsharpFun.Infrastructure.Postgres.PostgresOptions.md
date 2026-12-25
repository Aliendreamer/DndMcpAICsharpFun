# <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions"></a> Class PostgresOptions

Namespace: [DndMcpAICsharpFun.Infrastructure.Postgres](DndMcpAICsharpFun.Infrastructure.Postgres.md)  
Assembly: DndMcpAICsharpFun.dll  

PostgreSQL connection settings, bound from the "Postgres" configuration section.

```csharp
public sealed class PostgresOptions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PostgresOptions](DndMcpAICsharpFun.Infrastructure.Postgres.PostgresOptions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_AppPassword"></a> AppPassword

```csharp
public string AppPassword { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_AppUser"></a> AppUser

The runtime login (row-level security applies to it). Uses the same password as the owner login
unless `AppPassword` is set.

```csharp
public string AppUser { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_Database"></a> Database

```csharp
public string Database { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_EffectiveAppPassword"></a> EffectiveAppPassword

```csharp
public string EffectiveAppPassword { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_Host"></a> Host

```csharp
public string Host { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_Password"></a> Password

```csharp
public string Password { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_Port"></a> Port

```csharp
public int Port { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_Username"></a> Username

The owner login: migrations only.

```csharp
public string Username { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_AppConnectionString"></a> AppConnectionString\(\)

```csharp
public string AppConnectionString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Infrastructure_Postgres_PostgresOptions_ConnectionString"></a> ConnectionString\(\)

```csharp
public string ConnectionString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

