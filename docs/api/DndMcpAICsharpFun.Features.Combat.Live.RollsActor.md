# <a id="DndMcpAICsharpFun_Features_Combat_Live_RollsActor"></a> Class RollsActor

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The dice of one campaign's table: a plain child of `TableActor`. It takes one message at a time (the async
handlers hold the mailbox until they finish), so one allowance gives one reroll however the presses interleave. It
writes each roll's final result to the campaign log, then announces. The allowances and the pools to roll again live
only here: a restart, or the table's idle stop, ends them. It trusts the role in the message, which
<code>RollService</code> read just before. Never logs a face, a purpose or a name.

```csharp
public sealed class RollsActor : ReceiveActor, IInternalActor, IInitializableActor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
ActorBase ← 
UntypedActor ← 
ReceiveActor ← 
[RollsActor](DndMcpAICsharpFun.Features.Combat.Live.RollsActor.md)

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

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollsActor__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightServices_"></a> RollsActor\(long, FightServices\)

```csharp
public RollsActor(long campaignId, FightServices svc)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`svc` [FightServices](DndMcpAICsharpFun.Features.Combat.Live.FightServices.md)

