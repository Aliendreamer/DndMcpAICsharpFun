# <a id="DndMcpAICsharpFun_Features_Dice_RollOutcome"></a> Class RollOutcome

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record RollOutcome : IEquatable<RollOutcome>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollOutcome](DndMcpAICsharpFun.Features.Dice.RollOutcome.md)

#### Implements

[IEquatable<RollOutcome\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_RollOutcome__ctor_DndMcpAICsharpFun_Features_Dice_RollRefusal_System_Nullable_System_Int64__"></a> RollOutcome\(RollRefusal, long?\)

```csharp
public RollOutcome(RollRefusal Refusal, long? EntryId)
```

#### Parameters

`Refusal` [RollRefusal](DndMcpAICsharpFun.Features.Dice.RollRefusal.md)

`EntryId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_RollOutcome_EntryId"></a> EntryId

```csharp
public long? EntryId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Dice_RollOutcome_Refusal"></a> Refusal

```csharp
public RollRefusal Refusal { get; init; }
```

#### Property Value

 [RollRefusal](DndMcpAICsharpFun.Features.Dice.RollRefusal.md)

