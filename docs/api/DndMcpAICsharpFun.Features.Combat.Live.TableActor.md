# <a id="DndMcpAICsharpFun_Features_Combat_Live_TableActor"></a> Class TableActor

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

One campaign's table. It finds the running fight once, then tracks it through start and end. The fight actor is its
child: it is watched and made again on the next message. After `Idle` without a message it
stops the child (which syncs first) and itself. Holds no roles: callers send theirs with every message.

```csharp
public sealed class TableActor : ReceiveActor, IInternalActor, IInitializableActor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
ActorBase ← 
UntypedActor ← 
ReceiveActor ← 
[TableActor](DndMcpAICsharpFun.Features.Combat.Live.TableActor.md)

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

### <a id="DndMcpAICsharpFun_Features_Combat_Live_TableActor__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightServices_"></a> TableActor\(long, FightServices\)

```csharp
public TableActor(long campaignId, FightServices svc)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`svc` [FightServices](DndMcpAICsharpFun.Features.Combat.Live.FightServices.md)

