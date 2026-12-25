# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightCommand"></a> Class FightCommand

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

A request to change the running fight. Closed: a new one does not build until `FightRules` decides it.

```csharp
public abstract record FightCommand : IEquatable<FightCommand>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md)

#### Derived

[AddDeathFailure](DndMcpAICsharpFun.Features.Combat.Live.AddDeathFailure.md), 
[AdjustHp](DndMcpAICsharpFun.Features.Combat.Live.AdjustHp.md), 
[CountDeathSave](DndMcpAICsharpFun.Features.Combat.Live.CountDeathSave.md), 
[EndMyTurn](DndMcpAICsharpFun.Features.Combat.Live.EndMyTurn.md), 
[GainTempHp](DndMcpAICsharpFun.Features.Combat.Live.GainTempHp.md), 
[MoveFighter](DndMcpAICsharpFun.Features.Combat.Live.MoveFighter.md), 
[NextTurn](DndMcpAICsharpFun.Features.Combat.Live.NextTurn.md), 
[RemoveFighter](DndMcpAICsharpFun.Features.Combat.Live.RemoveFighter.md), 
[SetConcentration](DndMcpAICsharpFun.Features.Combat.Live.SetConcentration.md), 
[SetConditionRounds](DndMcpAICsharpFun.Features.Combat.Live.SetConditionRounds.md), 
[SetDeathSaves](DndMcpAICsharpFun.Features.Combat.Live.SetDeathSaves.md), 
[SetHidden](DndMcpAICsharpFun.Features.Combat.Live.SetHidden.md), 
[SetInitiative](DndMcpAICsharpFun.Features.Combat.Live.SetInitiative.md), 
[SetMaxHp](DndMcpAICsharpFun.Features.Combat.Live.SetMaxHp.md), 
[SetPlayerName](DndMcpAICsharpFun.Features.Combat.Live.SetPlayerName.md), 
[SetShowAll](DndMcpAICsharpFun.Features.Combat.Live.SetShowAll.md), 
[TakeDeathSave](DndMcpAICsharpFun.Features.Combat.Live.TakeDeathSave.md), 
[ToggleCondition](DndMcpAICsharpFun.Features.Combat.Live.ToggleCondition.md), 
[UndoHp](DndMcpAICsharpFun.Features.Combat.Live.UndoHp.md)

#### Implements

[IEquatable<FightCommand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

