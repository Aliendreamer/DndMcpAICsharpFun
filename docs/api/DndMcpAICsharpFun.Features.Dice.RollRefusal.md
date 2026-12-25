# <a id="DndMcpAICsharpFun_Features_Dice_RollRefusal"></a> Enum RollRefusal

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

<code>NotCounted</code>: a death save was rolled and logged, but the fight did not take it. <code>SaveLost</code>: the
fight took the turn's death save, but the roll did not come through.

```csharp
public enum RollRefusal
```

## Fields

`Invalid = 4` 

`LookOnly = 5` 

`NoDeathSave = 7` 

`NoReroll = 3` 

`None = 0` 

`NotAllowed = 1` 

`NotCounted = 8` 

`NotYourHero = 2` 

`NotYourTurn = 6` 

`SaveLost = 9` 

