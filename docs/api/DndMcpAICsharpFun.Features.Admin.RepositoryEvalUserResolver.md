# <a id="DndMcpAICsharpFun_Features_Admin_RepositoryEvalUserResolver"></a> Class RepositoryEvalUserResolver

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class RepositoryEvalUserResolver : IEvalUserResolver
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RepositoryEvalUserResolver](DndMcpAICsharpFun.Features.Admin.RepositoryEvalUserResolver.md)

#### Implements

[IEvalUserResolver](DndMcpAICsharpFun.Features.Admin.IEvalUserResolver.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_RepositoryEvalUserResolver__ctor_DndMcpAICsharpFun_Features_Auth_UserRepository_"></a> RepositoryEvalUserResolver\(UserRepository\)

```csharp
public RepositoryEvalUserResolver(UserRepository users)
```

#### Parameters

`users` [UserRepository](DndMcpAICsharpFun.Features.Auth.UserRepository.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_RepositoryEvalUserResolver_ResolveTestUserAsync_System_Threading_CancellationToken_"></a> ResolveTestUserAsync\(CancellationToken\)

```csharp
public Task<long?> ResolveTestUserAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)?\>

