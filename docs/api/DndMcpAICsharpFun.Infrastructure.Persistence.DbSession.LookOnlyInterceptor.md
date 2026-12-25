# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyInterceptor"></a> Class LookOnlyInterceptor

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence.DbSession](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.md)  
Assembly: DndMcpAICsharpFun.dll  

Lets a `LookOnlyException` raised while saving reach the caller instead of a `DbUpdateException`.

```csharp
public sealed class LookOnlyInterceptor : SaveChangesInterceptor, ISaveChangesInterceptor, IInterceptor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SaveChangesInterceptor](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor) ← 
[LookOnlyInterceptor](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.LookOnlyInterceptor.md)

#### Implements

[ISaveChangesInterceptor](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.isavechangesinterceptor), 
[IInterceptor](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.iinterceptor)

#### Inherited Members

[SaveChangesInterceptor.SavingChanges\(DbContextEventData, InterceptionResult<int\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.savingchanges), 
[SaveChangesInterceptor.SavedChanges\(SaveChangesCompletedEventData, int\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.savedchanges), 
[SaveChangesInterceptor.SaveChangesFailed\(DbContextErrorEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.savechangesfailed), 
[SaveChangesInterceptor.SavingChangesAsync\(DbContextEventData, InterceptionResult<int\>, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.savingchangesasync), 
[SaveChangesInterceptor.SavedChangesAsync\(SaveChangesCompletedEventData, int, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.savedchangesasync), 
[SaveChangesInterceptor.SaveChangesFailedAsync\(DbContextErrorEventData, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.savechangesfailedasync), 
[SaveChangesInterceptor.SaveChangesCanceled\(DbContextEventData\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.savechangescanceled), 
[SaveChangesInterceptor.SaveChangesCanceledAsync\(DbContextEventData, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.savechangescanceledasync), 
[SaveChangesInterceptor.ThrowingConcurrencyException\(ConcurrencyExceptionEventData, InterceptionResult\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.throwingconcurrencyexception), 
[SaveChangesInterceptor.ThrowingConcurrencyExceptionAsync\(ConcurrencyExceptionEventData, InterceptionResult, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.savechangesinterceptor.throwingconcurrencyexceptionasync), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyInterceptor_SaveChangesFailed_Microsoft_EntityFrameworkCore_Diagnostics_DbContextErrorEventData_"></a> SaveChangesFailed\(DbContextErrorEventData\)

Throws the look-only refusal that made the save fail, if it was one.

```csharp
public override void SaveChangesFailed(DbContextErrorEventData eventData)
```

#### Parameters

`eventData` [DbContextErrorEventData](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcontexterroreventdata)

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_LookOnlyInterceptor_SaveChangesFailedAsync_Microsoft_EntityFrameworkCore_Diagnostics_DbContextErrorEventData_System_Threading_CancellationToken_"></a> SaveChangesFailedAsync\(DbContextErrorEventData, CancellationToken\)

Throws the look-only refusal that made the save fail, if it was one.

```csharp
public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
```

#### Parameters

`eventData` [DbContextErrorEventData](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcontexterroreventdata)

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

