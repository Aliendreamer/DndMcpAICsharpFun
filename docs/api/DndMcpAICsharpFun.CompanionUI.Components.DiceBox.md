# <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox"></a> Class DiceBox

Namespace: [DndMcpAICsharpFun.CompanionUI.Components](DndMcpAICsharpFun.CompanionUI.Components.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public class DiceBox : ComponentBase, IComponent, IHandleEvent, IHandleAfterRender, IAsyncDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ComponentBase](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.componentbase) ← 
[DiceBox](DndMcpAICsharpFun.CompanionUI.Components.DiceBox.md)

#### Implements

[IComponent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.icomponent), 
[IHandleEvent](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleevent), 
[IHandleAfterRender](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.ihandleafterrender), 
[IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable)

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

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_BeforeRoll"></a> BeforeRoll

Shown above the Roll button.

```csharp
[Parameter]
public RenderFragment? BeforeRoll { get; set; }
```

#### Property Value

 [RenderFragment](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.renderfragment)?

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_CampaignId"></a> CampaignId

```csharp
[Parameter]
public long CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_CanRoll"></a> CanRoll

Owner, Co-DM and Player have the picker; a Viewer sees the box and the history only.

```csharp
[Parameter]
public bool CanRoll { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_Edition"></a> Edition

```csharp
[Parameter]
public DndVersion Edition { get; set; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_HeroId"></a> HeroId

Scratch mode: the one hero rolled for.

```csharp
[Parameter]
public long? HeroId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_Mode"></a> Mode

Table: the campaign's shared box. Scratch: one hero of the user's own (`HeroId`), rolls kept
only in this page, nothing saved.

```csharp
[Parameter]
public DiceBoxMode Mode { get; set; }
```

#### Property Value

 [DiceBoxMode](DndMcpAICsharpFun.CompanionUI.Live.DiceBoxMode.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_OnNewest"></a> OnNewest

The newest roll changed (also on the first read); the table page shows its total on the Dice tab.

```csharp
[Parameter]
public EventCallback<CampaignLogEntry?> OnNewest { get; set; }
```

#### Property Value

 [EventCallback](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.eventcallback\-1)<[CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)?\>

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_OnPicked"></a> OnPicked

The picked roll is another one than before.

```csharp
[Parameter]
public EventCallback<RollRequest> OnPicked { get; set; }
```

#### Property Value

 [EventCallback](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.eventcallback\-1)<[RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_Role"></a> Role

```csharp
[Parameter]
public CampaignRole? Role { get; set; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_SheetVersion"></a> SheetVersion

Scratch mode: the hero's newest saved sheet; another one is read again.

```csharp
[Parameter]
public long SheetVersion { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_Simulated"></a> Simulated

Scratch mode: the conditions and exhaustion rolled with, instead of the hero's own.

```csharp
[Parameter]
public SimulatedHero? Simulated { get; set; }
```

#### Property Value

 [SimulatedHero](DndMcpAICsharpFun.Features.Dice.SimulatedHero.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_UserId"></a> UserId

```csharp
[Parameter]
[EditorRequired]
public long UserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_UsesEncumbrance"></a> UsesEncumbrance

The campaign uses the 2014 variant Encumbrance.

```csharp
[Parameter]
public bool UsesEncumbrance { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_DisposeAsync"></a> DisposeAsync\(\)

Performs application-defined tasks associated with freeing, releasing, or
resetting unmanaged resources asynchronously.

```csharp
public ValueTask DisposeAsync()
```

#### Returns

 [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask)

A task that represents the asynchronous dispose operation.

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_OnAfterRenderAsync_System_Boolean_"></a> OnAfterRenderAsync\(bool\)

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

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_OnInitialized"></a> OnInitialized\(\)

Method invoked when the component is ready to start, having received its
initial parameters from its parent in the render tree.

```csharp
protected override void OnInitialized()
```

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_OnInitializedAsync"></a> OnInitializedAsync\(\)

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

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_OnParametersSetAsync"></a> OnParametersSetAsync\(\)

Method invoked when the component has received parameters from its parent in
the render tree, and the incoming values have been assigned to properties.

```csharp
protected override Task OnParametersSetAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` representing any asynchronous operation.

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_ReloadFightAsync"></a> ReloadFightAsync\(\)

The running fight changed: its conditions are read again. Heroes and picker stay.

```csharp
public Task ReloadFightAsync()
```

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_ReloadFromLiveAsync_System_Boolean_"></a> ReloadFromLiveAsync\(bool\)

A live change: read the rolls again as this page's user (and, for a role, hero or edition change, the heroes).
The picker is not touched.

```csharp
public Task ReloadFromLiveAsync(bool heroes)
```

#### Parameters

`heroes` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_CompanionUI_Components_DiceBox_Shown"></a> Shown\(\)

The Dice tab was opened: draw the newest roll again at the pane's real size, without motion.

```csharp
public void Shown()
```

