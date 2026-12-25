# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardGiveResult"></a> Class RewardGiveResult

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record RewardGiveResult : IEquatable<RewardGiveResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RewardGiveResult](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardGiveResult.md)

#### Implements

[IEquatable<RewardGiveResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardGiveResult__ctor_DndMcpAICsharpFun_Features_Encounters_Treasure_RewardRefusal_System_String_"></a> RewardGiveResult\(RewardRefusal, string?\)

```csharp
public RewardGiveResult(RewardRefusal Refusal, string? Hero = null)
```

#### Parameters

`Refusal` [RewardRefusal](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardRefusal.md)

`Hero` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The hero the refusal is about, when it is about one the caller can read.

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardGiveResult_Hero"></a> Hero

The hero the refusal is about, when it is about one the caller can read.

```csharp
public string? Hero { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_RewardGiveResult_Refusal"></a> Refusal

```csharp
public RewardRefusal Refusal { get; init; }
```

#### Property Value

 [RewardRefusal](DndMcpAICsharpFun.Features.Encounters.Treasure.RewardRefusal.md)

