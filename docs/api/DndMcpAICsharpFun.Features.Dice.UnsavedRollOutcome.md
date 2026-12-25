# <a id="DndMcpAICsharpFun_Features_Dice_UnsavedRollOutcome"></a> Class UnsavedRollOutcome

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

A roll made off the table: kept nowhere, so it has no id.

```csharp
public sealed record UnsavedRollOutcome : IEquatable<UnsavedRollOutcome>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UnsavedRollOutcome](DndMcpAICsharpFun.Features.Dice.UnsavedRollOutcome.md)

#### Implements

[IEquatable<UnsavedRollOutcome\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_UnsavedRollOutcome__ctor_DndMcpAICsharpFun_Features_Dice_RollRefusal_DndMcpAICsharpFun_Domain_CampaignLogEntry_"></a> UnsavedRollOutcome\(RollRefusal, CampaignLogEntry?\)

A roll made off the table: kept nowhere, so it has no id.

```csharp
public UnsavedRollOutcome(RollRefusal Refusal, CampaignLogEntry? Entry)
```

#### Parameters

`Refusal` [RollRefusal](DndMcpAICsharpFun.Features.Dice.RollRefusal.md)

`Entry` [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_UnsavedRollOutcome_Entry"></a> Entry

```csharp
public CampaignLogEntry? Entry { get; init; }
```

#### Property Value

 [CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)?

### <a id="DndMcpAICsharpFun_Features_Dice_UnsavedRollOutcome_Refusal"></a> Refusal

```csharp
public RollRefusal Refusal { get; init; }
```

#### Property Value

 [RollRefusal](DndMcpAICsharpFun.Features.Dice.RollRefusal.md)

