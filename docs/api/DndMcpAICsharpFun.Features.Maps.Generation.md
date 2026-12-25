# <a id="DndMcpAICsharpFun_Features_Maps_Generation"></a> Namespace DndMcpAICsharpFun.Features.Maps.Generation

### Classes

 [ComfyImage](DndMcpAICsharpFun.Features.Maps.Generation.ComfyImage.md)

A picture ComfyUI holds, as its history names it.

 [ComfyUiClient](DndMcpAICsharpFun.Features.Maps.Generation.ComfyUiClient.md)

The image server's API. Its answers can hold the description, so none of them is logged or put into an exception.
Every call is bounded by its token only.

 [MapChoices](DndMcpAICsharpFun.Features.Maps.Generation.MapChoices.md)

The words for each choice, on the page and in the prompt, and the size of each shape.

 [MapGenerator](DndMcpAICsharpFun.Features.Maps.Generation.MapGenerator.md)

Draws one map at a time on the card that the chat model otherwise holds. Nothing is saved, and the description is
neither stored nor logged.

 [MapNotDrawn](DndMcpAICsharpFun.Features.Maps.Generation.MapNotDrawn.md)

 [MapPrompt](DndMcpAICsharpFun.Features.Maps.Generation.MapPrompt.md)

The text the image model gets: always a view from above, without words, labels or grid.

 [MapRequest](DndMcpAICsharpFun.Features.Maps.Generation.MapRequest.md)

What the DM asks for. The description is never stored or logged.

### Structs

 [MapDrawing](DndMcpAICsharpFun.Features.Maps.Generation.MapDrawing.md)

### Interfaces

 [IMapGenerator](DndMcpAICsharpFun.Features.Maps.Generation.IMapGenerator.md)

### Enums

 [MapKind](DndMcpAICsharpFun.Features.Maps.Generation.MapKind.md)

 [MapLight](DndMcpAICsharpFun.Features.Maps.Generation.MapLight.md)

 [MapPlace](DndMcpAICsharpFun.Features.Maps.Generation.MapPlace.md)

 [MapShape](DndMcpAICsharpFun.Features.Maps.Generation.MapShape.md)

