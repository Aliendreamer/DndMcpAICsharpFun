# <a id="DndMcpAICsharpFun_Features_Combat_Live_RollReply"></a> Class RollReply

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

<code class="paramref">Result</code> is what a `RollDice` rolled.

```csharp
public sealed record RollReply : IEquatable<RollReply>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollReply](DndMcpAICsharpFun.Features.Combat.Live.RollReply.md)

#### Implements

[IEquatable<RollReply\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollReply__ctor_DndMcpAICsharpFun_Features_Dice_RollRefusal_System_Nullable_System_Int64__DndMcpAICsharpFun_Features_Dice_PoolResult_"></a> RollReply\(RollRefusal, long?, PoolResult?\)

<code class="paramref">Result</code> is what a `RollDice` rolled.

```csharp
public RollReply(RollRefusal Refusal, long? EntryId, PoolResult? Result = null)
```

#### Parameters

`Refusal` [RollRefusal](DndMcpAICsharpFun.Features.Dice.RollRefusal.md)

`EntryId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Result` [PoolResult](DndMcpAICsharpFun.Features.Dice.PoolResult.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollReply_EntryId"></a> EntryId

```csharp
public long? EntryId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollReply_Refusal"></a> Refusal

```csharp
public RollRefusal Refusal { get; init; }
```

#### Property Value

 [RollRefusal](DndMcpAICsharpFun.Features.Dice.RollRefusal.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollReply_Result"></a> Result

```csharp
public PoolResult? Result { get; init; }
```

#### Property Value

 [PoolResult](DndMcpAICsharpFun.Features.Dice.PoolResult.md)?

