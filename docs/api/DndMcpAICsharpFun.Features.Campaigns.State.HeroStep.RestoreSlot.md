# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_RestoreSlot"></a> Class HeroStep.RestoreSlot

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record HeroStep.RestoreSlot : HeroStep, IEquatable<HeroStep>, IEquatable<HeroStep.RestoreSlot>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroStep](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md) ← 
[HeroStep.RestoreSlot](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.RestoreSlot.md)

#### Implements

[IEquatable<HeroStep\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<HeroStep.RestoreSlot\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[HeroStep.WaitsForFight](DndMcpAICsharpFun.Features.Campaigns.State.HeroStep.md\#DndMcpAICsharpFun\_Features\_Campaigns\_State\_HeroStep\_WaitsForFight), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_RestoreSlot__ctor_System_Int32_"></a> RestoreSlot\(int\)

```csharp
public RestoreSlot(int SlotLevel)
```

#### Parameters

`SlotLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroStep_RestoreSlot_SlotLevel"></a> SlotLevel

```csharp
public int SlotLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

