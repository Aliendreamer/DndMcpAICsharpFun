# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor"></a> Class FightActor

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The live copy of one running fight. A change is decided by `FightRules`, stored as one event in Akka's
journal, then applied, answered and announced, in that order; the tables follow in the background. Slow work (the
table sync, adding fighters, ending) keeps the mailbox, so nothing interleaves. Logs ids only: the state holds secrets.

```csharp
public sealed class FightActor : ReceivePersistentActor, IInternalActor, IPersistentIdentity, IPersistenceStash, IWithUnboundedStash, IWithUnrestrictedStash, IActorStash, IRequiresMessageQueue<IUnboundedDequeBasedMessageQueueSemantics>, IPersistenceRecovery, IInitializableActor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
ActorBase ← 
Eventsourced ← 
UntypedPersistentActor ← 
ReceivePersistentActor ← 
[FightActor](DndMcpAICsharpFun.Features.Combat.Live.FightActor.md)

#### Implements

IInternalActor, 
IPersistentIdentity, 
IPersistenceStash, 
IWithUnboundedStash, 
IWithUnrestrictedStash, 
IActorStash, 
IRequiresMessageQueue<IUnboundedDequeBasedMessageQueueSemantics\>, 
IPersistenceRecovery, 
IInitializableActor

#### Inherited Members

Eventsourced.UnstashFilterPredicate, 
Eventsourced.LoadSnapshot\(string, SnapshotSelectionCriteria, long\), 
Eventsourced.SaveSnapshot\(object\), 
Eventsourced.DeleteSnapshot\(long\), 
Eventsourced.DeleteSnapshots\(SnapshotSelectionCriteria\), 
Eventsourced.Persist<TEvent\>\(TEvent, Action<TEvent\>\), 
Eventsourced.Persist<TEvent\>\(TEvent, Func<TEvent, Task\>\), 
Eventsourced.PersistAll<TEvent\>\(IEnumerable<TEvent\>, Action<TEvent\>\), 
Eventsourced.PersistAll<TEvent\>\(IEnumerable<TEvent\>, Action<TEvent\>, Action\), 
Eventsourced.PersistAll<TEvent\>\(IEnumerable<TEvent\>, Action<TEvent\>, Func<Task\>\), 
Eventsourced.PersistAll<TEvent\>\(IEnumerable<TEvent\>, Func<TEvent, Task\>\), 
Eventsourced.PersistAll<TEvent\>\(IEnumerable<TEvent\>, Func<TEvent, Task\>, Action\), 
Eventsourced.PersistAll<TEvent\>\(IEnumerable<TEvent\>, Func<TEvent, Task\>, Func<Task\>\), 
Eventsourced.PersistAsync<TEvent\>\(TEvent, Action<TEvent\>\), 
Eventsourced.PersistAsync<TEvent\>\(TEvent, Func<TEvent, Task\>\), 
Eventsourced.PersistAllAsync<TEvent\>\(IEnumerable<TEvent\>, Action<TEvent\>\), 
Eventsourced.PersistAllAsync<TEvent\>\(IEnumerable<TEvent\>, Action<TEvent\>, Action\), 
Eventsourced.PersistAllAsync<TEvent\>\(IEnumerable<TEvent\>, Action<TEvent\>, Func<Task\>\), 
Eventsourced.PersistAllAsync<TEvent\>\(IEnumerable<TEvent\>, Func<TEvent, Task\>\), 
Eventsourced.PersistAllAsync<TEvent\>\(IEnumerable<TEvent\>, Func<TEvent, Task\>, Action\), 
Eventsourced.PersistAllAsync<TEvent\>\(IEnumerable<TEvent\>, Func<TEvent, Task\>, Func<Task\>\), 
Eventsourced.DeferAsync<TEvent\>\(TEvent, Action<TEvent\>\), 
Eventsourced.DeferAsync<TEvent\>\(TEvent, Func<TEvent, Task\>\), 
Eventsourced.DeleteMessages\(long\), 
Eventsourced.AroundPreStart\(\), 
Eventsourced.AroundPreRestart\(Exception, object\), 
Eventsourced.AroundPostRestart\(Exception, object\), 
Eventsourced.AroundPostStop\(\), 
Eventsourced.PersistenceId, 
Eventsourced.Recovery, 
Eventsourced.InternalStashOverflowStrategy, 
Eventsourced.Stash, 
Eventsourced.JournalPluginId, 
Eventsourced.SnapshotPluginId, 
Eventsourced.Journal, 
Eventsourced.SnapshotStore, 
Eventsourced.SnapshotterId, 
Eventsourced.IsRecovering, 
Eventsourced.IsRecoveryFinished, 
Eventsourced.LastSequenceNr, 
Eventsourced.SnapshotSequenceNr, 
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

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor__ctor_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightServices_System_Boolean_"></a> FightActor\(long, long, FightServices, bool\)

```csharp
public FightActor(long combatId, long campaignId, FightServices svc, bool fallback)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`svc` [FightServices](DndMcpAICsharpFun.Features.Combat.Live.FightServices.md)

`fallback` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Fields

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor_SnapshotEvery"></a> SnapshotEvery

A snapshot is taken every this many events.

```csharp
public const int SnapshotEvery = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor_PersistenceId"></a> PersistenceId

Id of the persistent entity for which messages should be replayed.

```csharp
public override string PersistenceId { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor_Recovery"></a> Recovery

A fight whose journal cannot be read starts again from its rows: nothing is replayed.

```csharp
public override Recovery Recovery { get; }
```

#### Property Value

 Recovery

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor_OnPersistFailure_System_Exception_System_Object_System_Int64_"></a> OnPersistFailure\(Exception, object, long\)

Called when persist fails. By default it logs the error.
Subclass may override to customize logging and for example send negative
acknowledgment to sender.

The actor is always stopped after this method has been invoked.

Note that the event may or may not have been saved, depending on the type of
failure.

```csharp
protected override void OnPersistFailure(Exception cause, object @event, long sequenceNr)
```

#### Parameters

`cause` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

TBD

`event` [object](https://learn.microsoft.com/dotnet/api/system.object)

TBD

`sequenceNr` [long](https://learn.microsoft.com/dotnet/api/system.int64)

TBD

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor_OnPersistRejected_System_Exception_System_Object_System_Int64_"></a> OnPersistRejected\(Exception, object, long\)

Called when the journal rejected `Persist` of an event.
The event was not stored. By default this method logs the problem as an error, and the actor continues.
The callback handler that was passed to the `Persist`
method will not be invoked.

```csharp
protected override void OnPersistRejected(Exception cause, object @event, long sequenceNr)
```

#### Parameters

`cause` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

TBD

`event` [object](https://learn.microsoft.com/dotnet/api/system.object)

TBD

`sequenceNr` [long](https://learn.microsoft.com/dotnet/api/system.int64)

TBD

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor_OnRecoveryFailure_System_Exception_System_Object_"></a> OnRecoveryFailure\(Exception, object?\)

Called whenever a message replay fails. By default it log the errors.

```csharp
protected override void OnRecoveryFailure(Exception reason, object? message = null)
```

#### Parameters

`reason` [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

Reason of failure

`message` [object](https://learn.microsoft.com/dotnet/api/system.object)?

Message that caused a failure

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor_PostStop"></a> PostStop\(\)

User overridable callback.

<p></p>

Is called asynchronously after 'actor.stop()' is invoked.
Empty default implementation.

```csharp
protected override void PostStop()
```

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightActor_PreStart"></a> PreStart\(\)

User overridable callback.

<p></p>

Is called when an Actor is started.
Actors are automatically started asynchronously when created.
Empty default implementation.

```csharp
protected override void PreStart()
```

