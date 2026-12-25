# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpOptionsInvalidatorStarter"></a> Class LevelUpOptionsInvalidatorStarter

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Takes the invalidator in its constructor so it exists from startup and its job-end subscription is made.

```csharp
public sealed class LevelUpOptionsInvalidatorStarter : IHostedService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelUpOptionsInvalidatorStarter](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpOptionsInvalidatorStarter.md)

#### Implements

[IHostedService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpOptionsInvalidatorStarter__ctor_DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpOptionsInvalidator_"></a> LevelUpOptionsInvalidatorStarter\(LevelUpOptionsInvalidator\)

Takes the invalidator in its constructor so it exists from startup and its job-end subscription is made.

```csharp
public LevelUpOptionsInvalidatorStarter(LevelUpOptionsInvalidator invalidator)
```

#### Parameters

`invalidator` [LevelUpOptionsInvalidator](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpOptionsInvalidator.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpOptionsInvalidatorStarter_StartAsync_System_Threading_CancellationToken_"></a> StartAsync\(CancellationToken\)

Triggered when the application host is ready to start the service.

```csharp
public Task StartAsync(CancellationToken cancellationToken)
```

#### Parameters

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Indicates that the start process has been aborted.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous Start operation.

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpOptionsInvalidatorStarter_StopAsync_System_Threading_CancellationToken_"></a> StopAsync\(CancellationToken\)

Triggered when the application host is performing a graceful shutdown.

```csharp
public Task StopAsync(CancellationToken cancellationToken)
```

#### Parameters

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Indicates that the shutdown process should no longer be graceful.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous Stop operation.

