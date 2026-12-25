# <a id="DndMcpAICsharpFun_Features_Combat_Live_TablesActor"></a> Class TablesActor

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The one door to the fights: routes each message to the table actor of its campaign, starting it when needed.

```csharp
public sealed class TablesActor : ReceiveActor, IInternalActor, IInitializableActor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
ActorBase ← 
UntypedActor ← 
ReceiveActor ← 
[TablesActor](DndMcpAICsharpFun.Features.Combat.Live.TablesActor.md)

#### Implements

IInternalActor, 
IInitializableActor

#### Inherited Members

ActorBase.AroundPreRestart\(Exception, object\), 
ActorBase.AroundPreStart\(\), 
ActorBase.AroundPostRestart\(Exception, object\), 
ActorBase.AroundPostStop\(\), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_TablesActor__ctor_System_IServiceProvider_"></a> TablesActor\(IServiceProvider\)

```csharp
public TablesActor(IServiceProvider sp)
```

#### Parameters

`sp` [IServiceProvider](https://learn.microsoft.com/dotnet/api/system.iserviceprovider)

