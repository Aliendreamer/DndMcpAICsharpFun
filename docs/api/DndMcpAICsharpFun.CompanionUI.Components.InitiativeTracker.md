# <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker"></a> Class InitiativeTracker

Namespace: [DndMcpAICsharpFun.CompanionUI.Components](DndMcpAICsharpFun.CompanionUI.Components.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public class InitiativeTracker : ComponentBase, IComponent, IHandleEvent, IHandleAfterRender
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ComponentBase](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase) ← 
[InitiativeTracker](DndMcpAICsharpFun.CompanionUI.Components.InitiativeTracker.md)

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

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_CampaignId"></a> CampaignId

```csharp
[Parameter]
public long CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_Edition"></a> Edition

```csharp
[Parameter]
public DndVersion Edition { get; set; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_OnLogChanged"></a> OnLogChanged

```csharp
[Parameter]
public EventCallback OnLogChanged { get; set; }
```

#### Property Value

 [EventCallback](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.eventcallback)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_StartArea"></a> StartArea

Shown while no fight runs: the encounters to start. A fight always starts from one.

```csharp
[Parameter]
public RenderFragment? StartArea { get; set; }
```

#### Property Value

 [RenderFragment](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.renderfragment)?

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_UserId"></a> UserId

```csharp
[Parameter]
public long UserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_OnAfterRenderAsync_System_Boolean_"></a> OnAfterRenderAsync\(bool\)

Method invoked after each time the component has been rendered interactively and the UI has finished
updating (for example, after elements have been added to the browser DOM). Any `ElementReference`
fields will be populated by the time this runs.

This method is not invoked during prerendering or server-side rendering, because those processes
are not attached to any live browser DOM and are already complete before the DOM is updated.

Note that the component does not automatically re-render after the completion of any returned `Task`,
because that would cause an infinite render loop.

```csharp
protected override Task OnAfterRenderAsync(bool firstRender)
```

#### Parameters

`firstRender` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Set to <code>true</code> if this is the first time `OnAfterRender` has been invoked
on this component instance; otherwise <code>false</code>.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` representing any asynchronous operation.

#### Remarks

The `OnAfterRender` and `OnAfterRenderAsync` lifecycle methods
are useful for performing interop, or interacting with values received from <code>@ref</code>.
Use the <code class="paramref">firstRender</code> parameter to ensure that initialization work is only performed
once.

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_OnInitialized"></a> OnInitialized\(\)

Method invoked when the component is ready to start, having received its
initial parameters from its parent in the render tree.

```csharp
protected override void OnInitialized()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_OnInitializedAsync"></a> OnInitializedAsync\(\)

Method invoked when the component is ready to start, having received its
initial parameters from its parent in the render tree.

Override this method if you will perform an asynchronous operation and
want the component to refresh when that operation is completed.

```csharp
protected override Task OnInitializedAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` representing any asynchronous operation.

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_ReloadFromLiveAsync"></a> ReloadFromLiveAsync\(\)

The fight changed elsewhere: read it again now, or once whatever is open has closed.

```csharp
public Task ReloadFromLiveAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_InitiativeTracker_StartEncounterAsync_DndMcpAICsharpFun_Features_Encounters_CampaignEncounterView_System_Boolean_"></a> StartEncounterAsync\(CampaignEncounterView, bool\)

Called by the table page: a new fight with the encounter's monsters and the party, all of it or nothing. Returns
whether it started; a refusal is shown in this panel.

```csharp
public Task<bool> StartEncounterAsync(CampaignEncounterView encounter, bool hidden)
```

#### Parameters

`encounter` [CampaignEncounterView](DndMcpAICsharpFun.Features.Encounters.CampaignEncounterView.md)

`hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

