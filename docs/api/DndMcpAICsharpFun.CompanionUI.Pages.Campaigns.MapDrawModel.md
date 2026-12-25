# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel"></a> Class MapDrawModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The map library's drawing: the prompt's fields, the picture that is not kept yet and the words around them. Used only
on the renderer's thread.

```csharp
public sealed class MapDrawModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapDrawModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.MapDrawModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_CostText"></a> CostText

```csharp
public const string CostText = "Making a map unloads the chat model: chat answers wait about a minute until it is done."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_CreateText"></a> CreateText

```csharp
public const string CreateText = "Create"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_DescriptionLabel"></a> DescriptionLabel

```csharp
public const string DescriptionLabel = "Describe a map"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_DiscardText"></a> DiscardText

```csharp
public const string DiscardText = "Discard"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_DrawingText"></a> DrawingText

```csharp
public const string DrawingText = "Making the map… Chat answers wait until it is done."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_KeepText"></a> KeepText

```csharp
public const string KeepText = "Keep"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_KindLabel"></a> KindLabel

```csharp
public const string KindLabel = "Type"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_LightLabel"></a> LightLabel

```csharp
public const string LightLabel = "Light"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_NameLabel"></a> NameLabel

```csharp
public const string NameLabel = "Name"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_PictureName"></a> PictureName

```csharp
public const string PictureName = "The new map"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_PlaceLabel"></a> PlaceLabel

```csharp
public const string PlaceLabel = "Place"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_ShapeLabel"></a> ShapeLabel

```csharp
public const string ShapeLabel = "Shape"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_StopText"></a> StopText

```csharp
public const string StopText = "Stop"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_TryAgainText"></a> TryAgainText

```csharp
public const string TryAgainText = "Try again"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Description"></a> Description

```csharp
public string Description { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Drawing"></a> Drawing

Drawing and keeping lock separately, and neither locks the page's other buttons.

```csharp
public UiAction Drawing { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Keeping"></a> Keeping

```csharp
public UiAction Keeping { get; }
```

#### Property Value

 [UiAction](DndMcpAICsharpFun.CompanionUI.Live.UiAction.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Kind"></a> Kind

```csharp
public MapKind Kind { get; set; }
```

#### Property Value

 [MapKind](DndMcpAICsharpFun.Features.Maps.Generation.MapKind.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Light"></a> Light

```csharp
public MapLight Light { get; set; }
```

#### Property Value

 [MapLight](DndMcpAICsharpFun.Features.Maps.Generation.MapLight.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Name"></a> Name

The name the picture gets on Keep.

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_PictureUrl"></a> PictureUrl

The picture as an address a browser can show, made once for each picture.

```csharp
public string? PictureUrl { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Place"></a> Place

```csharp
public MapPlace Place { get; set; }
```

#### Property Value

 [MapPlace](DndMcpAICsharpFun.Features.Maps.Generation.MapPlace.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Shape"></a> Shape

```csharp
public MapShape Shape { get; set; }
```

#### Property Value

 [MapShape](DndMcpAICsharpFun.Features.Maps.Generation.MapShape.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_State"></a> State

```csharp
public MapDrawState State { get; }
```

#### Property Value

 [MapDrawState](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.MapDrawState.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Stopping"></a> Stopping

Stop was pressed and the drawing has not ended yet.

```csharp
public bool Stopping { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_CreateAsync_System_Func_DndMcpAICsharpFun_Features_Maps_Generation_MapRequest_System_Threading_CancellationToken_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Maps_Generation_MapDrawing___"></a> CreateAsync\(Func<MapRequest, CancellationToken, Task<MapDrawing\>\>\)

```csharp
public Task<string?> CreateAsync(Func<MapRequest, CancellationToken, Task<MapDrawing>> draw)
```

#### Parameters

`draw` [Func](https://learn.microsoft.com/dotnet/api/system.func\-3)<[MapRequest](DndMcpAICsharpFun.Features.Maps.Generation.MapRequest.md), [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MapDrawing](DndMcpAICsharpFun.Features.Maps.Generation.MapDrawing.md)\>\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Discard"></a> Discard\(\)

```csharp
public void Discard()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Forget"></a> Forget\(\)

The page is left or may no longer write: cancels, and whatever still arrives is dropped.

```csharp
public void Forget()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_KeepAsync_System_Func_System_String_DndMcpAICsharpFun_Features_Maps_MapPicture_System_Threading_Tasks_Task_System_String___System_Func_System_Threading_Tasks_Task__"></a> KeepAsync\(Func<string, MapPicture, Task<string?\>\>, Func<Task\>\)

```csharp
public Task<string?> KeepAsync(Func<string, MapPicture, Task<string?>> keep, Func<Task> reload)
```

#### Parameters

`keep` [Func](https://learn.microsoft.com/dotnet/api/system.func\-3)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MapPicture](DndMcpAICsharpFun.Features.Maps.MapPicture.md), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>\>

`reload` [Func](https://learn.microsoft.com/dotnet/api/system.func\-1)<[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_Stop"></a> Stop\(\)

```csharp
public void Stop()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_MapDrawModel_TryAgainAsync_System_Func_DndMcpAICsharpFun_Features_Maps_Generation_MapRequest_System_Threading_CancellationToken_System_Threading_Tasks_Task_DndMcpAICsharpFun_Features_Maps_Generation_MapDrawing___"></a> TryAgainAsync\(Func<MapRequest, CancellationToken, Task<MapDrawing\>\>\)

Another picture from the choices this one was made with; the typed name stays.

```csharp
public Task<string?> TryAgainAsync(Func<MapRequest, CancellationToken, Task<MapDrawing>> draw)
```

#### Parameters

`draw` [Func](https://learn.microsoft.com/dotnet/api/system.func\-3)<[MapRequest](DndMcpAICsharpFun.Features.Maps.Generation.MapRequest.md), [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken), [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MapDrawing](DndMcpAICsharpFun.Features.Maps.Generation.MapDrawing.md)\>\>

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

