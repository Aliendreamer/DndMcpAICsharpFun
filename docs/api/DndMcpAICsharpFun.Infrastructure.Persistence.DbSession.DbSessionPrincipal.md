# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionPrincipal"></a> Class DbSessionPrincipal

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class DbSessionPrincipal
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DbSessionPrincipal](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionPrincipal.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionPrincipal_From_System_Security_Claims_ClaimsPrincipal_"></a> From\(ClaimsPrincipal\)

The signed-in user's id (NameIdentifier), whether they hold the admin realm role, and whether it is a look-only
view (then the id is the viewed user, never admin, and the session is read-only).

```csharp
public static (long? UserId, bool IsAdmin, bool ReadOnly) From(ClaimsPrincipal user)
```

#### Parameters

`user` [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal)

#### Returns

 \([long](https://learn.microsoft.com/dotnet/api/system.int64)? [UserId](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.nullable\-system.int64\-,system.boolean,system.boolean\-.userid), [bool](https://learn.microsoft.com/dotnet/api/system.boolean) [IsAdmin](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.nullable\-system.int64\-,system.boolean,system.boolean\-.isadmin), [bool](https://learn.microsoft.com/dotnet/api/system.boolean) [ReadOnly](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.nullable\-system.int64\-,system.boolean,system.boolean\-.readonly)\)

