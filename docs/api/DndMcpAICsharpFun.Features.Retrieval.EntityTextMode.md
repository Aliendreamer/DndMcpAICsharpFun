# <a id="DndMcpAICsharpFun_Features_Retrieval_EntityTextMode"></a> Enum EntityTextMode

Namespace: [DndMcpAICsharpFun.Features.Retrieval](DndMcpAICsharpFun.Features.Retrieval.md)  
Assembly: DndMcpAICsharpFun.dll  

How much of a long entity's text a search result carries.

```csharp
public enum EntityTextMode
```

## Fields

`ModelPicks = 2` 

Pieces, plus a numbered list of the text's parts; the model fetches one with get_entity(id, part).



`Pieces = 0` 

The app picks the pieces that match the question, within a fixed budget.



`Whole = 1` 

The whole text of the named (or first) result when it fits
`EntityWholeMaxChars`; else Pieces. Raise the cap with the model's context.



