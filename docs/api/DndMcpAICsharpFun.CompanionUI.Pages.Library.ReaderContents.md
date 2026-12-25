# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Library_ReaderContents"></a> Class ReaderContents

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Library](DndMcpAICsharpFun.CompanionUI.Pages.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public class ReaderContents : ComponentBase, IComponent, IHandleEvent, IHandleAfterRender
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ComponentBase](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase) ← 
[ReaderContents](DndMcpAICsharpFun.CompanionUI.Pages.Library.ReaderContents.md)

#### Implements

[IComponent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.icomponent), 
[IHandleEvent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleevent), 
[IHandleAfterRender](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleafterrender)

#### Inherited Members

[ComponentBase.OnInitialized\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.oninitialized), 
[ComponentBase.OnInitializedAsync\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.oninitializedasync), 
[ComponentBase.OnParametersSet\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.onparametersset), 
[ComponentBase.OnParametersSetAsync\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.onparameterssetasync), 
[ComponentBase.StateHasChanged\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.statehaschanged), 
[ComponentBase.ShouldRender\(\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.shouldrender), 
[ComponentBase.OnAfterRender\(bool\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.onafterrender), 
[ComponentBase.OnAfterRenderAsync\(bool\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.onafterrenderasync), 
[ComponentBase.InvokeAsync\(Action\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.invokeasync\#microsoft\-aspnetcore\-components\-componentbase\-invokeasync\(system\-action\)), 
[ComponentBase.InvokeAsync\(Func<Task\>\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.invokeasync\#microsoft\-aspnetcore\-components\-componentbase\-invokeasync\(system\-func\(\(system\-threading\-tasks\-task\)\)\)), 
[ComponentBase.DispatchExceptionAsync\(Exception\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.dispatchexceptionasync), 
[ComponentBase.SetParametersAsync\(ParameterView\)](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.setparametersasync), 
[ComponentBase.RendererInfo](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.rendererinfo), 
[ComponentBase.Assets](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.assets), 
[ComponentBase.AssignedRenderMode](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase.assignedrendermode), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Library_ReaderContents_Chapters"></a> Chapters

```csharp
[Parameter]
[EditorRequired]
public IReadOnlyList<BookChapter> Chapters { get; set; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookChapter](DndMcpAICsharpFun.Features.Library.BookChapter.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Library_ReaderContents_Entries"></a> Entries

```csharp
[Parameter]
[EditorRequired]
public IReadOnlyList<BookEntry> Entries { get; set; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookEntry](DndMcpAICsharpFun.Features.Library.BookEntry.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Library_ReaderContents_OnChoose"></a> OnChoose

```csharp
[Parameter]
public EventCallback<int> OnChoose { get; set; }
```

#### Property Value

 [EventCallback](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.eventcallback\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Library_ReaderContents_OnClose"></a> OnClose

```csharp
[Parameter]
public EventCallback OnClose { get; set; }
```

#### Property Value

 [EventCallback](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.eventcallback)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Library_ReaderContents_OnParametersSet"></a> OnParametersSet\(\)

Method invoked when the component has received parameters from its parent in
the render tree, and the incoming values have been assigned to properties.

```csharp
protected override void OnParametersSet()
```

