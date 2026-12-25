# <a id="DndMcpAICsharpFun_Features_LevelUp_FlowAction"></a> Enum FlowAction

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

What the wizard does with a planned level.

```csharp
public enum FlowAction
```

## Fields

`AutoTake = 4` 

The level asks nothing: take it and move on.



`ClassMissing = 2` 

The class is not in the books on file: nothing can be taken.



`Finished = 0` 

Nothing planned: the hero is at level 20.



`NeedsInput = 3` 

The level asks for at least one decision: show it.



`TargetReached = 1` 

The planned level is past the target the player asked for.



